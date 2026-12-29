Shader "Custom/PanelInPanel_Walls_Unlit"
{
    Properties
    {
        _BaseColor       ("Base Color", Color) = (0.06, 0.07, 0.10, 1)   // wall base
        [HDR]_AccentColor("Accent/Frame (HDR)", Color) = (0.10, 0.85, 1.0, 1)

        _HalfExtents     ("Half Extents (Object Units)", Vector) = (0.5, 0.5, 0.5, 0)

        // Panel shape (in panel UV space, -1..1)
        _Margin          ("Outer Panel Margin", Range(0.0, 0.45)) = 0.20
        _Inset           ("Inner Panel Inset", Range(0.0, 0.35))  = 0.12
        _BevelWidth      ("Bevel Width", Range(0.001, 0.30))      = 0.08
        _Feather         ("Edge Feather", Range(0.0, 0.15))       = 0.03

        // Look controls
        _BevelBoost      ("Bevel Brightness Boost", Range(0.0, 2.0)) = 0.35
        _CoreDarken      ("Core Darken", Range(0.0, 1.0))            = 0.15
        _FrameWidth      ("Thin Frame Width", Range(0.0, 0.15))      = 0.03
        _FrameGain       ("Frame Gain", Range(0.0, 3.0))             = 1.2

        _Parallax        ("View Parallax (Fake)", Range(-0.2, 0.2))  = 0.03
        _CornerVignette  ("Corner Vignette", Range(0.0, 1.0))        = 0.25

        // Triplanar
        _BlendSharpness  ("Triplanar Blend Sharpness", Range(0.5, 8.0)) = 2.5
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline"="UniversalRenderPipeline"
            "Queue"="Geometry"
            "RenderType"="Opaque"
        }
        LOD 100

        Pass
        {
            Name "Unlit"
            Tags { "LightMode"="UniversalForward" }

            Cull Front            // render cube interior with default outward normals
            ZWrite On
            ZTest LEqual
            Blend One Zero        // opaque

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
                float3 positionOS : TEXCOORD0; // object space position for stable box UVs
                float3 normalWS   : TEXCOORD1;
                float3 positionWS : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _AccentColor;
                float4 _HalfExtents;

                float  _Margin;
                float  _Inset;
                float  _BevelWidth;
                float  _Feather;

                float  _BevelBoost;
                float  _CoreDarken;
                float  _FrameWidth;
                float  _FrameGain;

                float  _Parallax;
                float  _CornerVignette;

                float  _BlendSharpness;
            CBUFFER_END

            // Signed distance to rectangle border in UV space centered at 0 with half-size 'b'
            // sdBox: negative inside, 0 at border, positive outside
            inline float sdBox(float2 p, float2 b)
            {
                float2 d = abs(p) - b;
                return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
            }

            // Soft "in-rect" mask using signed distance (1 inside, 0 outside, soft around edge)
            inline float rectMask(float sd, float feather)
            {
                // inside when sd <= 0
                return 1.0 - smoothstep(0.0, max(feather, 1e-5), sd);
            }

            // Thin band around the border, width ~ w (in UV units)
            inline float rectBorder(float sd, float w, float feather)
            {
                // Band in [-w, +w]
                float a = smoothstep(-w - feather, -w, sd);
                float b = 1.0 - smoothstep(w, w + feather, sd);
                return saturate(a * b);
            }

            // Build one face panel shading from object position projected to that face.
            // axis = 0:X faces (use yz), 1:Y faces (use xz), 2:Z faces (use xy).
            // Returns brightness contribution and a thin frame emissive.
            void PanelForAxis(
                int axis,
                float3 pOS, float3 halfE,
                float viewDot,             // per-face parallax scalar
                out float faceShade, 
                out float frameLine)
            {
                // Map object position to face UV in [0,1] then to [-1,1]
                float2 uv;
                if (axis == 0) { uv = (pOS.zy + halfE.zy) / (2.0 * halfE.zy); }
                else if (axis == 1) { uv = (pOS.xz + halfE.xz) / (2.0 * halfE.xz); }
                else { uv = (pOS.xy + halfE.xy) / (2.0 * halfE.xy); }

                uv = saturate(uv);
                float2 uvC = uv * 2.0 - 1.0;      // centered

                // Small fake parallax: offset UV based on view-to-face alignment
                uvC += viewDot * _Parallax;

                // Outer and inner half-sizes (box extents in UV space)
                float2 bOuter = float2(1.0 - _Margin, 1.0 - _Margin);
                float2 bInner = float2(max(0.001, bOuter.x - _Inset), max(0.001, bOuter.y - _Inset));

                // Signed distances
                float sdOuter = sdBox(uvC, bOuter);
                float sdInner = sdBox(uvC, bInner);

                // Masks
                float mOuter = rectMask(sdOuter, _Feather); // inside outer panel
                float mInner = rectMask(sdInner, _Feather); // inside inner (recessed) panel

                // Bevel mask: gradient between outer edge and inner panel
                // Use outer sd (0 at outer border, negative inside) to create a rim that fades toward center
                float bevel = 1.0 - smoothstep(-_BevelWidth, 0.0, sdOuter);
                bevel *= mOuter;               // only within the outer panel

                // Thin frame line exactly near the outer edge
                frameLine = rectBorder(sdOuter, _FrameWidth, _Feather) * mOuter;

                // Base brightness: start from 1 inside outer, darken inside inner core
                float shade = 1.0;
                shade *= lerp(1.0, 1.0 - _CoreDarken, mInner);   // darker inner “recess”
                shade += _BevelBoost * bevel;                    // boost around border (bevel highlight)

                // Cut outside outer panel back to base (so faces have panel and frame only)
                shade = lerp(1.0, shade, mOuter);

                faceShade = shade;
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
                float3 accCol  = _AccentColor.rgb;

                // Triplanar blend weights from world normal (abs ^ sharpness, normalized)
                float3 n = normalize(IN.normalWS);
                float3 w = pow(abs(n), _BlendSharpness);
                w /= max(1e-5, (w.x + w.y + w.z));

                // For simple view-based parallax per axis, use view dir dot face axis
                float3 V = normalize(_WorldSpaceCameraPos.xyz - IN.positionWS);
                float vDotX = dot(V, float3(sign(n.x), 0, 0));
                float vDotY = dot(V, float3(0, sign(n.y), 0));
                float vDotZ = dot(V, float3(0, 0, sign(n.z)));

                float shadeX, shadeY, shadeZ;
                float frameX, frameY, frameZ;

                PanelForAxis(0, IN.positionOS, _HalfExtents.xyz, vDotX, shadeX, frameX);
                PanelForAxis(1, IN.positionOS, _HalfExtents.xyz, vDotY, shadeY, frameY);
                PanelForAxis(2, IN.positionOS, _HalfExtents.xyz, vDotZ, shadeZ, frameZ);

                // Blend faces by triplanar weights
                float shade = shadeX * w.x + shadeY * w.y + shadeZ * w.z;
                float frame = frameX * w.x + frameY * w.y + frameZ * w.z;

                // Subtle corner vignette using distance to nearest corner in object space
                float3 H = _HalfExtents.xyz;
                float3 Q = H - abs(IN.positionOS);
                float  dCorner = length(Q);
                float  vign = smoothstep(0.0, 0.5 * (H.x + H.y + H.z) * 0.33, dCorner); // 0 near corners, 1 at centers
                shade = lerp(shade * (1.0 - 0.25 * _CornerVignette), shade, vign);

                // Compose
                float3 rgb = baseCol * shade;

                // Add a thin frame emissive accent (caught by Bloom if HDR)
                rgb += accCol * frame * _FrameGain;

                return float4(rgb, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
