Shader "Custom/TriAxisVectorFlow_Unlit"
{
    Properties
    {
        // Separate colors (do not mix)
        _EmptyColor     ("Empty Space Color", Color) = (0.06, 0.07, 0.10, 1)
        [HDR]_EffectColor("Effect (Line) Color (HDR)", Color) = (0.20, 0.90, 1.0, 1.0)

        _HalfExtents    ("Half Extents (Object Units)", Vector) = (0.5, 0.5, 0.5, 0)

        // Vector field controls
        _FieldScale     ("Field Scale (spatial)", Range(0.1, 10.0)) = 2.0
        _FieldJitter    ("Field Jitter", Range(0.0, 2.0)) = 0.35
        _FlowSpeed      ("Flow Speed", Range(-5.0, 5.0)) = 0.6

        // Line pattern
        _LineDensity    ("Line Density", Range(0.5, 40.0)) = 12.0
        _LineWidth      ("Line Width", Range(0.001, 0.5)) = 0.10
        _Feather        ("Anti-Alias Feather", Range(0.0, 0.25)) = 0.05
        _Intensity      ("Effect Intensity", Range(0.0, 5.0)) = 1.2

        // Optional cross-harmonic (richer patterns)
        _CrossAmount    ("Cross Mix (0..1)", Range(0, 1)) = 0.35
        _HarmonicShift  ("Cross Phase Shift", Range(0.0, 6.28318)) = 1.57

        // Readability helpers
        _FaceDim        ("Far-Face Dim (0..1)", Range(0, 1)) = 0.35
        _CornerVignette ("Corner Vignette (0..1)", Range(0, 1)) = 0.25
        _PanelMargin    ("Panel Margin (0..0.45)", Range(0, 0.45)) = 0.10

        // Triplanar-like face blending
        _BlendSharpness ("Face Blend Sharpness", Range(0.5, 8.0)) = 2.5
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            Name "Unlit"
            Tags { "LightMode"="UniversalForward" }

            Cull Front        // render cube interior if using default outward normals
            ZWrite On
            ZTest LEqual
            Blend One Zero    // opaque (emissive lines will still bloom via HDR)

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
                float4 _EmptyColor;
                float4 _EffectColor;
                float4 _HalfExtents;

                float _FieldScale, _FieldJitter, _FlowSpeed;

                float _LineDensity, _LineWidth, _Feather, _Intensity;
                float _CrossAmount, _HarmonicShift;

                float _FaceDim, _CornerVignette, _PanelMargin;
                float _BlendSharpness;
            CBUFFER_END

            // Signed distance to axis-aligned rectangle border (UV in [-1,1], half-size b)
            inline float sdBox(float2 p, float2 b)
            {
                float2 d = abs(p) - b;
                return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
            }
            // Soft inside-rect mask (1 inside, 0 outside)
            inline float rectMask(float sd, float feather)
            {
                return 1.0 - smoothstep(0.0, max(feather, 1e-5), sd);
            }

            // Face UVs in [-1,1], with a margin panel mask (returns uv, mask multiplied into effect later)
            inline float2 FaceUV_Centered(int axis, float3 pOS, float3 halfE, float panelMargin, out float mask)
            {
                float2 uv01;
                if (axis == 0) { uv01 = (pOS.zy + halfE.zy) / (2.0 * halfE.zy); }   // X faces: use yz
                else if (axis == 1) { uv01 = (pOS.xz + halfE.xz) / (2.0 * halfE.xz);} // Y faces: use xz
                else { uv01 = (pOS.xy + halfE.xy) / (2.0 * halfE.xy); }              // Z faces: use xy

                uv01 = saturate(uv01);
                float2 uvC = uv01 * 2.0 - 1.0;

                // Outer panel bounds
                float2 bOuter = float2(1.0 - panelMargin, 1.0 - panelMargin);
                float sdOuter = sdBox(uvC, bOuter);
                float mOuter  = rectMask(sdOuter, panelMargin * 0.5);
                // Contract UVs to respect border visually
                uvC *= bOuter;
                mask = mOuter;
                return uvC;
            }

            // Simple procedural 3D vector field (normalized)
            inline float3 VectorField(float3 pOS, float time, float scale, float jitter)
            {
                float3 pp = pOS * scale;
                // Offset each axis with different time multipliers for richer motion
                float3 v;
                v.x = sin(pp.y + time * (1.0 + 0.73*jitter)) + jitter * sin(pp.z * 1.7 - time * 1.13);
                v.y = sin(pp.z + time * (1.0 + 0.91*jitter)) + jitter * sin(pp.x * 1.9 + time * 0.89);
                v.z = sin(pp.x + time * (1.0 + 0.66*jitter)) + jitter * sin(pp.y * 1.5 - time * 1.27);
                return normalize(v);
            }

            // Build a “streamline-like” line density by projecting the local vector field onto face UVs
            inline float FlowLines(float2 uvC, float2 v2, float density, float width, float feather, float phase)
            {
                // Use projection along the flow direction across the face plane
                float2 dir = normalize(v2 + 1e-5);
                float s = dot(dir, uvC) * density + phase;

                // Periodic 0..1
                float f = frac(s);
                float dc = abs(f - 0.5) * 2.0; // 0 at band center, 1 at edges

                // Soft rectangular band
                float startA = saturate((1.0 - width - feather - dc) / max(feather, 1e-5));
                float endB   = saturate((1.0 - dc) / max(feather, 1e-5));
                return saturate(endB - startA);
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
                // Background (empty space) — kept separate
                float3 rgb = _EmptyColor.rgb;

                // Face weights (triplanar-like) for seam-free blending
                float3 n = normalize(IN.normalWS);
                float3 w = pow(abs(n), _BlendSharpness);
                w /= max(1e-5, (w.x + w.y + w.z));

                float3 H = _HalfExtents.xyz;
                float time = _Time.y;

                // 3D vector field at this point (object space)
                float3 vf = VectorField(IN.positionOS, time * _FlowSpeed, _FieldScale, _FieldJitter);

                // Per-face UVs & masks
                float maskX, maskY, maskZ;
                float2 uvX = FaceUV_Centered(0, IN.positionOS, H, _PanelMargin, maskX);
                float2 uvY = FaceUV_Centered(1, IN.positionOS, H, _PanelMargin, maskY);
                float2 uvZ = FaceUV_Centered(2, IN.positionOS, H, _PanelMargin, maskZ);

                // Project field to each face plane (drop axis normal)
                float2 vfX = normalize(float2(vf.z, vf.y)); // X face uses yz
                float2 vfY = normalize(float2(vf.x, vf.z)); // Y face uses xz
                float2 vfZ = normalize(float2(vf.x, vf.y)); // Z face uses xy

                // Base phase for smooth flow
                float phase = time * _FlowSpeed;

                // Primary lines
                float sX = FlowLines(uvX, vfX, _LineDensity, _LineWidth, _Feather, phase) * maskX;
                float sY = FlowLines(uvY, vfY, _LineDensity, _LineWidth, _Feather, phase) * maskY;
                float sZ = FlowLines(uvZ, vfZ, _LineDensity, _LineWidth, _Feather, phase) * maskZ;

                // Cross harmonic for richer look (offset phase & rotate field slightly with a perpendicular)
                float crossX = 0, crossY = 0, crossZ = 0;
                if (_CrossAmount > 0.0001)
                {
                    float2 perpX = float2(-vfX.y, vfX.x);
                    float2 perpY = float2(-vfY.y, vfY.x);
                    float2 perpZ = float2(-vfZ.y, vfZ.x);

                    float phase2 = phase + _HarmonicShift;

                    crossX = FlowLines(uvX, perpX, _LineDensity * 0.85, _LineWidth * 0.8, _Feather, phase2) * maskX;
                    crossY = FlowLines(uvY, perpY, _LineDensity * 0.85, _LineWidth * 0.8, _Feather, phase2) * maskY;
                    crossZ = FlowLines(uvZ, perpZ, _LineDensity * 0.85, _LineWidth * 0.8, _Feather, phase2) * maskZ;
                }

                // Combine primary + cross on each axis
                float cX = lerp(sX, saturate(sX + crossX), _CrossAmount);
                float cY = lerp(sY, saturate(sY + crossY), _CrossAmount);
                float cZ = lerp(sZ, saturate(sZ + crossZ), _CrossAmount);

                // Blend by face orientation weights
                float lines = cX * w.x + cY * w.y + cZ * w.z;

                // Dim faces turned away from the camera so the hero object reads
                float3 V = normalize(_WorldSpaceCameraPos.xyz - IN.positionWS);
                float faceW = saturate(dot(n, V));                   // 1 when face looks at camera
                float dimMask = lerp(_FaceDim, 1.0, faceW);
                lines *= dimMask;

                // Corner vignette (keep extremes calmer)
                float3 Q = H - abs(IN.positionOS);                   // distances to planes
                float  dCorner = length(Q);
                float  vign = smoothstep(0.0, 0.5 * (H.x + H.y + H.z) * 0.33, dCorner);
                float  cornerMask = lerp(1.0 - 0.25, 1.0, saturate(vign));
                // Apply vignette only to background (keeps effect color separate)
                rgb *= cornerMask;

                // Add the effect (no mixing/tinting of empty space)
                rgb += _EffectColor.rgb * lines * _Intensity;

                return float4(rgb, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
