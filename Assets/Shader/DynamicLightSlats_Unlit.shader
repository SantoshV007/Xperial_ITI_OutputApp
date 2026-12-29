Shader "Custom/DynamicLightSlats_Unlit"
{
    Properties
    {
        _BaseColor      ("Base Color", Color) = (0.06, 0.07, 0.10, 1)
        [HDR]_SlatColor ("Slat Color (HDR)", Color) = (0.20, 0.90, 1.0, 1.0)

        _HalfExtents    ("Half Extents (Object Units)", Vector) = (0.5, 0.5, 0.5, 0)

        // Primary slats
        _AngleDeg       ("Slat Angle (deg)", Range(-90, 90))   = 0
        _Density        ("Slat Density (lines/unit)", Range(0.1, 50)) = 10
        _Width          ("Slat Width", Range(0.001, 0.5))       = 0.12
        _Feather        ("Slat Feather", Range(0.0, 0.25))      = 0.05
        _Speed          ("Slat Speed", Range(-5, 5))            = 0.5

        // Optional cross slats (second family)
        _CrossAmount    ("Cross Mix (0..1)", Range(0, 1))       = 0.0
        _CrossAngleDeg  ("Cross Angle (deg)", Range(-90, 90))   = 90
        _CrossDensity   ("Cross Density", Range(0.1, 50))       = 10
        _CrossWidth     ("Cross Width", Range(0.001, 0.5))      = 0.12
        _CrossFeather   ("Cross Feather", Range(0.0, 0.25))     = 0.05
        _CrossSpeed     ("Cross Speed", Range(-5, 5))           = -0.3

        // Look controls
        _Intensity      ("Slat Intensity", Range(0, 5))         = 1.2
        _FaceDim        ("Far-Face Dim (0..1)", Range(0, 1))    = 0.35
        _CornerVignette ("Corner Vignette (0..1)", Range(0, 1)) = 0.25
        _PanelMargin    ("Panel Margin (0..0.45)", Range(0, 0.45)) = 0.10

        // Triplanar-ish blend (by face orientation)
        _BlendSharpness ("Face Blend Sharpness", Range(0.5, 8)) = 2.5
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            Name "Unlit"
            Tags { "LightMode"="UniversalForward" }

            Cull Front       // Render cube interior for default outward normals
            ZWrite On
            ZTest LEqual
            Blend One Zero   // Opaque (HDR emission still blooms)

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS   : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _SlatColor;
                float4 _HalfExtents;

                float _AngleDeg, _Density, _Width, _Feather, _Speed;
                float _CrossAmount, _CrossAngleDeg, _CrossDensity, _CrossWidth, _CrossFeather, _CrossSpeed;

                float _Intensity, _FaceDim, _CornerVignette, _PanelMargin;
                float _BlendSharpness;
            CBUFFER_END

            // Signed distance to rectangle border in UV space centered at 0 with half-size 'b'
            inline float sdBox(float2 p, float2 b)
            {
                float2 d = abs(p) - b;
                return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
            }

            // Panel mask: 1 inside softened border, 0 outside
            inline float rectMask(float sd, float feather)
            {
                return 1.0 - smoothstep(0.0, max(feather, 1e-5), sd);
            }

            // Make animated slat band pattern in local face UV (centered -1..1)
            inline float SlatPattern(float2 uvC, float angleDeg, float density, float width, float feather, float speed, float time)
            {
                // Rotate UV by angle
                float a = radians(angleDeg);
                float s = sin(a), c = cos(a);
                float2 ruv = float2(uvC.x * c - uvC.y * s, uvC.x * s + uvC.y * c);

                // Move along V axis (ruv.y) with density and time
                float phase = ruv.y * density + time * speed;

                // Periodic 0..1
                float f = frac(phase);

                // Build a soft rectangular pulse centered at each integer
                // Distance to center of band:
                float dc = abs(f - 0.5) * 2.0; // 0 center, 1 edges
                // Convert to band (1 inside width, soft feather)
                float startA = saturate((1.0 - width - feather - dc) / max(feather, 1e-5));
                float endB   = saturate((1.0 - dc) / max(feather, 1e-5));
                float band   = saturate(endB - startA);

                return band;
            }

            // Build per-face UVs in [-1,1] for each primary axis plane, with a panel margin
            inline float2 FaceUV_Centered(int axis, float3 pOS, float3 halfE, float panelMargin)
            {
                float2 uv01;
                if (axis == 0) { uv01 = (pOS.zy + halfE.zy) / (2.0 * halfE.zy); } // X faces (use yz)
                else if (axis == 1) { uv01 = (pOS.xz + halfE.xz) / (2.0 * halfE.xz); } // Y faces (use xz)
                else { uv01 = (pOS.xy + halfE.xy) / (2.0 * halfE.xy); } // Z faces (use xy)

                uv01 = saturate(uv01);
                float2 uvC = uv01 * 2.0 - 1.0;

                // Optional: keep a clean border margin (panel look)
                float2 bOuter = float2(1.0 - panelMargin, 1.0 - panelMargin);
                float sdOuter = sdBox(uvC, bOuter);
                float mOuter  = rectMask(sdOuter, panelMargin * 0.5);
                // Slightly contract UVs so slats respect the border visually
                uvC *= bOuter;

                // Multiply the final slat contribution with mOuter outside
                return uvC * max(mOuter, 0.0001);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.positionOS = IN.positionOS.xyz;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.normalWS   = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                float3 baseCol = _BaseColor.rgb;
                float3 slatCol = _SlatColor.rgb;

                // Triplanar-like face weights from normal
                float3 n = normalize(IN.normalWS);
                float3 w = pow(abs(n), _BlendSharpness);
                w /= max(1e-5, (w.x + w.y + w.z));

                float time = _Time.y;

                // --- Per-axis slats ---
                float sX = 0, sY = 0, sZ = 0;

                // X faces
                {
                    float2 uvC = FaceUV_Centered(0, IN.positionOS, _HalfExtents.xyz, _PanelMargin);
                    float primary = SlatPattern(uvC, _AngleDeg, _Density, _Width, _Feather, _Speed, time);
                    float cross   = SlatPattern(uvC, _CrossAngleDeg, _CrossDensity, _CrossWidth, _CrossFeather, _CrossSpeed, time);
                    sX = lerp(primary, saturate(primary + cross), _CrossAmount);
                }
                // Y faces
                {
                    float2 uvC = FaceUV_Centered(1, IN.positionOS, _HalfExtents.xyz, _PanelMargin);
                    float primary = SlatPattern(uvC, _AngleDeg, _Density, _Width, _Feather, _Speed, time);
                    float cross   = SlatPattern(uvC, _CrossAngleDeg, _CrossDensity, _CrossWidth, _CrossFeather, _CrossSpeed, time);
                    sY = lerp(primary, saturate(primary + cross), _CrossAmount);
                }
                // Z faces
                {
                    float2 uvC = FaceUV_Centered(2, IN.positionOS, _HalfExtents.xyz, _PanelMargin);
                    float primary = SlatPattern(uvC, _AngleDeg, _Density, _Width, _Feather, _Speed, time);
                    float cross   = SlatPattern(uvC, _CrossAngleDeg, _CrossDensity, _CrossWidth, _CrossFeather, _CrossSpeed, time);
                    sZ = lerp(primary, saturate(primary + cross), _CrossAmount);
                }

                // Blend contributions by face orientation
                float slats = sX * w.x + sY * w.y + sZ * w.z;

                // Far-face dim (dim faces turned away to keep hero object readable)
                // Use view vector vs face normal
                float3 V = normalize(_WorldSpaceCameraPos.xyz - IN.positionWS);
                float faceW = saturate(dot(n, V));                 // 1 when facing camera
                float dimMask = lerp(_FaceDim, 1.0, faceW);        // reduce intensity on oblique/far faces
                slats *= dimMask;

                // Corner vignette: 0 near corners, 1 near face centers
                float3 H = _HalfExtents.xyz;
                float3 Q = H - abs(IN.positionOS);
                float  dCorner = length(Q);
                float  vign = smoothstep(0.0, 0.5 * (H.x + H.y + H.z) * 0.33, dCorner);
                float  vignette = lerp(1.0 - 0.25, 1.0, saturate(vign));  // subtle dark in corners
                // Apply vignette to base (keep slats crisp)
                float3 rgb = baseCol * vignette;

                // Add slats as emissive light streaks
                rgb += slatCol * slats * _Intensity;

                return float4(rgb, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
