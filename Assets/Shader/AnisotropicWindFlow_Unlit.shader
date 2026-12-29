Shader "Custom/AnisotropicWindFlow_Unlit"
{
    Properties
    {
        // Colors
        _EmptyColor     ("Empty Space Color", Color) = (0.04, 0.05, 0.07, 1)
        [HDR]_FlowColor ("Flow Effect Color (HDR)", Color) = (0.16, 0.9, 1.0, 1)

        _HalfExtents    ("Half Extents (Object Units)", Vector) = (0.5,0.5,0.5,0)

        // Global flow controls
        _MainDirection  ("Main Flow Direction (Object)", Vector) = (0, 0, 1, 0)
        _AnisoStrength  ("Anisotropy Strength", Range(0, 2)) = 0.9
        _GlobalScale    ("Global Scale", Range(0.2, 8.0)) = 2.4
        _GlobalSpeed    ("Global Speed", Range(-4.0, 4.0)) = 0.08

        // Layering (coarse / medium / fine)
        _L1_Scale       ("L1 Scale", Range(0.2, 8.0)) = 1.0
        _L1_Speed       ("L1 Speed", Range(-2, 2)) = 0.03
        _L1_Amount      ("L1 Amount", Range(0,2)) = 1.0

        _L2_Scale       ("L2 Scale", Range(0.5, 16.0)) = 4.0
        _L2_Speed       ("L2 Speed", Range(-4, 4)) = -0.06
        _L2_Amount      ("L2 Amount", Range(0,2)) = 0.6

        _L3_Scale       ("L3 Scale", Range(1.0, 64.0)) = 12.0
        _L3_Speed       ("L3 Speed", Range(-8, 8)) = 0.22
        _L3_Amount      ("L3 Amount", Range(0,1)) = 0.28

        // Intensity & look
        _Intensity      ("Effect Intensity", Range(0,4)) = 1.0
        _Contrast       ("Contrast", Range(0.2, 4.0)) = 1.1
        _Feather        ("Edge Feather", Range(0.0, 0.5)) = 0.06

        // Focal / center mask (object-space)
        _FocalObj       ("Focal Position (object)", Vector) = (0,0,0,0)
        _FocalRadius    ("Focal Radius", Range(0,2)) = 0.28
        _FocalFeather   ("Focal Feather", Range(0.001, 1.0)) = 0.18

        // Readability / blending
        _FaceDim        ("Face Dim (0..1)", Range(0,1)) = 0.28
        _PanelMargin    ("Panel Margin", Range(0,0.45)) = 0.06
        _BlendSharpness ("Triplanar Blend Sharpness", Range(0.5,8.0)) = 2.6
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            Name "Unlit"
            Tags { "LightMode"="UniversalForward" }

            Cull Front
            ZWrite On
            ZTest LEqual
            Blend One Zero

            HLSLPROGRAM
            #pragma vertex vert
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
                float4 _FlowColor;
                float4 _HalfExtents;

                float4 _MainDirection;
                float _AnisoStrength;
                float _GlobalScale;
                float _GlobalSpeed;

                float _L1_Scale; float _L1_Speed; float _L1_Amount;
                float _L2_Scale; float _L2_Speed; float _L2_Amount;
                float _L3_Scale; float _L3_Speed; float _L3_Amount;

                float _Intensity; float _Contrast; float _Feather;

                float4 _FocalObj; float _FocalRadius; float _FocalFeather;

                float _FaceDim; float _PanelMargin; float _BlendSharpness;
            CBUFFER_END

            // small hash
            inline float hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            // cheap smooth noise using sums of sin; returns 0..1
            inline float noise2(float2 p)
            {
                float n = 0.0;
                n += 0.5000 * sin(dot(p, float2(12.9898,78.233)));
                n += 0.2500 * sin(dot(p, float2(39.3468,11.135)));
                n += 0.1250 * sin(dot(p, float2(73.1561,52.982)));
                n += 0.0625 * sin(dot(p, float2(141.236,95.23)));
                return 0.5 + 0.5 * (n / (0.5 + 0.25 + 0.125 + 0.0625));
            }

            // 2D FBM-ish (cheap)
            inline float fbm2(float2 p)
            {
                float s = 0.0;
                s += 0.5000 * noise2(p * 1.0);
                s += 0.2500 * noise2(p * 2.0);
                s += 0.1250 * noise2(p * 4.0);
                s += 0.0625 * noise2(p * 8.0);
                return saturate(s);
            }

            // Remap helper
            inline float remap(float v, float a, float b, float c, float d)
            {
                return lerp(c, d, saturate((v - a) / max(1e-5, (b - a))));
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
                float3 baseCol = _EmptyColor.rgb;
                float3 flowCol = _FlowColor.rgb;

                // triplanar-like blend weights using world normal
                float3 n = normalize(IN.normalWS);
                float3 w = pow(abs(n), _BlendSharpness);
                w /= max(1e-5, (w.x + w.y + w.z));

                // face UVs centered -1..1, with panel margin
                float3 H = _HalfExtents.xyz;
                float2 uvX = (IN.positionOS.zy + H.zy) / (2.0 * H.zy);
                float2 uvY = (IN.positionOS.xz + H.xz) / (2.0 * H.xz);
                float2 uvZ = (IN.positionOS.xy + H.xy) / (2.0 * H.xy);
                uvX = saturate(uvX) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvY = saturate(uvY) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvZ = saturate(uvZ) * (1.0 - _PanelMargin) * 2.0 - 1.0;

                float time = _Time.y;

                // main flow direction (object space)
                float3 mainDir = normalize(_MainDirection.xyz);
                if (all(mainDir == 0.0)) mainDir = float3(0,0,1);

                // Build anisotropic coordinate for flow:
                // Project the local point onto plane perpendicular to mainDir to get 2D coords
                float3 p = IN.positionOS * _GlobalScale;

                // pick two orthogonal axes u,v in plane perpendicular to mainDir
                float3 up = abs(mainDir.y) < 0.99 ? float3(0,1,0) : float3(1,0,0);
                float3 u = normalize(cross(up, mainDir));
                float3 v = normalize(cross(mainDir, u));

                // compute anisotropic sample coords (u and v scaled differently)
                float2 anisoUV = float2(dot(p, u), dot(p, v));
                // apply anisotropy strength: stretch along u or v
                anisoUV.x *= (1.0 + _AnisoStrength * 0.8);
                anisoUV.y *= (1.0 + _AnisoStrength * 0.2);

                // Layer sampling helpers (no lambdas)
                // Layer 1
                float2 pL1 = anisoUV * _L1_Scale + float2(time * (_L1_Speed + _GlobalSpeed), -time * (_L1_Speed * 0.33));
                float s1 = fbm2(pL1) * _L1_Amount;

                // Layer 2
                float2 pL2 = anisoUV * _L2_Scale + float2(time * (_L2_Speed + _GlobalSpeed*0.8), time * (_L2_Speed * 0.15));
                float s2 = fbm2(pL2) * _L2_Amount;

                // Layer 3
                float2 pL3 = anisoUV * _L3_Scale + float2(-time * (_L3_Speed + _GlobalSpeed*1.2), time * (_L3_Speed * 0.22));
                float s3 = fbm2(pL3) * _L3_Amount;

                // Combine and apply contrast
                float flowSample = saturate(pow(s1 + s2 + s3, _Contrast)) * _Intensity;

                // Directional modulation: stronger when dot(mainDir, face normal) aligns
                float faceAlign = saturate(abs(dot(mainDir, normalize(IN.normalWS))));
                // amplify flow on faces aligned with main direction (subtle)
                flowSample *= lerp(0.85, 1.0 + 0.35 * faceAlign, faceAlign);

                // Per-face slight variation via face-specific noise to avoid repetition
                float hx = hash12(uvX * 12.34);
                float hy = hash12(uvY * 11.11);
                float hz = hash12(uvZ * 9.17);
                float sampleX = flowSample * (0.9 + hx * 0.2);
                float sampleY = flowSample * (0.9 + hy * 0.2);
                float sampleZ = flowSample * (0.9 + hz * 0.2);

                // Blend by triplanar weights
                float finalSample = sampleX * w.x + sampleY * w.y + sampleZ * w.z;

                // Focal mask to keep center clean (object-space focal)
                float3 focalObj = _FocalObj.xyz;
                float objDist = distance(IN.positionOS, focalObj);
                float focalMask = saturate((objDist - _FocalRadius) / max(1e-5, _FocalFeather)); // 0 near center, 1 far

                // Depth fade (soft fade with distance from focal)
                float depthFade = 1.0 - saturate(remap(objDist, 0.0, _HalfExtents.z * 2.0, 0.0, 1.0));

                // Face dimming by view
                float3 V = normalize(_WorldSpaceCameraPos.xyz - IN.positionWS);
                float viewDot = saturate(dot(normalize(IN.normalWS), V));
                float faceMask = lerp(_FaceDim, 1.0, viewDot);

                // Corner vignette (subtle)
                float3 Q = H - abs(IN.positionOS);
                float dCorner = length(Q);
                float cornerMask = remap(dCorner, 0.0, (H.x + H.y + H.z) * 0.33, 0.5, 1.0);

                // Compose colors: keep empty/background separate and add flow emission
                float3 bg = baseCol * cornerMask;
                float flow = finalSample * focalMask * depthFade * faceMask;

                // Soften edges & feather
                flow = smoothstep(0.0, 1.0, flow);
                // Apply feathering near panel edges to avoid hard seams
                // Panel edge mask using distance from face center via uv magnitude
                float edgeMask = 1.0;
                {
                    float2 uvFace = uvX; // pick uvX for mask calc — we blend by face weights anyway
                    float edge = saturate(1.0 - max(abs(uvFace.x), abs(uvFace.y)));
                    edgeMask = pow(edge, 0.5);
                }
                flow *= edgeMask;

                float3 finalRGB = bg + flowCol * flow;

                return float4(finalRGB, 1.0);
            }

            ENDHLSL
        }
    }

    FallBack Off
}
