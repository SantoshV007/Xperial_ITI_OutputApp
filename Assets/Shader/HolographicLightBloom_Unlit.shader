Shader "Custom/HolographicLightBloom_Unlit"
{
    Properties
    {
        // Colors
        _EmptyColor       ("Empty Space Color", Color) = (0.03, 0.04, 0.07, 1)
        [HDR]_EffectColor ("Effect (Glow) Color (HDR)", Color) = (0.20, 0.95, 1.0, 1)

        // Box half extents (object units)
        _HalfExtents      ("Half Extents (Object Units)", Vector) = (0.5,0.5,0.5,0)

        // Layer A (large soft blobs)
        _A_Scale          ("LayerA Scale", Range(0.2, 8.0)) = 1.2
        _A_Speed          ("LayerA Speed", Range(-2.0, 2.0)) = 0.03
        _A_Threshold      ("LayerA Threshold", Range(0.0,1.0)) = 0.6
        _A_Feather        ("LayerA Feather", Range(0.0,0.5)) = 0.12
        _A_Amount         ("LayerA Amount", Range(0,2)) = 1.0

        // Layer B (medium)
        _B_Scale          ("LayerB Scale", Range(0.5, 16.0)) = 3.6
        _B_Speed          ("LayerB Speed", Range(-4.0, 4.0)) = -0.08
        _B_Threshold      ("LayerB Threshold", Range(0.0,1.0)) = 0.65
        _B_Feather        ("LayerB Feather", Range(0.0,0.5)) = 0.08
        _B_Amount         ("LayerB Amount", Range(0,2)) = 0.9

        // Layer C (fine)
        _C_Scale          ("LayerC Scale", Range(1.0, 64.0)) = 12.0
        _C_Speed          ("LayerC Speed", Range(-8.0, 8.0)) = 0.22
        _C_Threshold      ("LayerC Threshold", Range(0.0,1.0)) = 0.72
        _C_Feather        ("LayerC Feather", Range(0.0,0.25)) = 0.04
        _C_Amount         ("LayerC Amount", Range(0,1)) = 0.45

        // Global
        _GlobalIntensity  ("Global Intensity", Range(0,4)) = 1.0
        _BloomBoost       ("Bloom Boost (HDR gain)", Range(0,4)) = 1.6
        _Saturation       ("Saturation", Range(0,2)) = 1.0

        // Focal / clean area (object space)
        _FocalObj         ("Focal Position (object)", Vector) = (0,0,0,0)
        _FocalRadius      ("Focal Radius", Range(0,2)) = 0.28
        _FocalFeather     ("Focal Feather", Range(0.001,1.0)) = 0.18

        // Readability & layout
        _PanelMargin      ("Panel Margin", Range(0,0.45)) = 0.06
        _FaceDim          ("Far-Face Dim (0..1)", Range(0,1)) = 0.28
        _BlendSharpness   ("Triplanar Blend Sharpness", Range(0.5,8.0)) = 2.6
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
                float4 _EffectColor;
                float4 _HalfExtents;

                float _A_Scale; float _A_Speed; float _A_Threshold; float _A_Feather; float _A_Amount;
                float _B_Scale; float _B_Speed; float _B_Threshold; float _B_Feather; float _B_Amount;
                float _C_Scale; float _C_Speed; float _C_Threshold; float _C_Feather; float _C_Amount;

                float _GlobalIntensity; float _BloomBoost; float _Saturation;

                float4 _FocalObj; float _FocalRadius; float _FocalFeather;

                float _PanelMargin; float _FaceDim; float _BlendSharpness;
            CBUFFER_END

            // simple hash for variety
            inline float hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            // cheap smooth noise via sum of sines (0..1)
            inline float noise2(float2 p)
            {
                float n = 0.0;
                n += 0.5000 * sin(dot(p, float2(12.9898,78.233)));
                n += 0.2500 * sin(dot(p, float2(39.3468,11.135)));
                n += 0.1250 * sin(dot(p, float2(73.1561,52.982)));
                n += 0.0625 * sin(dot(p, float2(141.236,95.23)));
                return 0.5 + 0.5 * (n / (0.5 + 0.25 + 0.125 + 0.0625));
            }

            // small FBM-like stack for smooth fields
            inline float fbm2(float2 p)
            {
                float sum = 0.0;
                sum += 0.5 * noise2(p * 1.0);
                sum += 0.25 * noise2(p * 2.0);
                sum += 0.125 * noise2(p * 4.0);
                sum += 0.0625 * noise2(p * 8.0);
                return saturate(sum);
            }

            // Make a soft blob mask from fbm sample using threshold+feather
            inline float SoftBlob(float sample, float threshold, float feather)
            {
                float low = threshold - feather;
                return saturate(smoothstep(low, threshold, sample));
            }

            // apply color saturation
            inline float3 ApplySaturation(float3 col, float s)
            {
                float lum = dot(col, float3(0.2126, 0.7152, 0.0722));
                return lerp(float3(lum,lum,lum), col, s);
            }

            // Helper moved out of frag: sample layer per-face
            inline float SampleLayerFace(float2 uvC, float scale, float speed, float threshold, float feather, float time)
            {
                // rotate slightly by hash to decorrelate faces
                float h = hash12(uvC * 12.9898);
                float ang = h * 6.2831853;
                float c = cos(ang), s = sin(ang);
                float2 ruv = float2(uvC.x * c - uvC.y * s, uvC.x * s + uvC.y * c);

                // scale and animate
                float2 p = ruv * scale + float2(time * speed * 0.6, -time * speed * 0.43);

                // fbm -> smooth field
                float f = fbm2(p);

                // make blobs via threshold+feather
                float blob = SoftBlob(f, threshold, feather);

                return blob;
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
                // base empty color stays separate
                float3 bgColor = _EmptyColor.rgb;
                float3 effectColor = _EffectColor.rgb;

                // triplanar face weights (from world normal)
                float3 n = normalize(IN.normalWS);
                float3 w = pow(abs(n), _BlendSharpness);
                w /= max(1e-5, (w.x + w.y + w.z));

                // face-local UVs centered -1..1 with panel margin
                float3 H = _HalfExtents.xyz;
                float2 uvX = (IN.positionOS.zy + H.zy) / (2.0 * H.zy);
                float2 uvY = (IN.positionOS.xz + H.xz) / (2.0 * H.xz);
                float2 uvZ = (IN.positionOS.xy + H.xy) / (2.0 * H.xy);
                uvX = saturate(uvX) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvY = saturate(uvY) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvZ = saturate(uvZ) * (1.0 - _PanelMargin) * 2.0 - 1.0;

                float time = _Time.y;

                // Compute blobs per face for three layers using the helper
                float aX = SampleLayerFace(uvX, _A_Scale, _A_Speed, _A_Threshold, _A_Feather, time) * _A_Amount;
                float bX = SampleLayerFace(uvX, _B_Scale, _B_Speed, _B_Threshold, _B_Feather, time) * _B_Amount;
                float cX = SampleLayerFace(uvX, _C_Scale, _C_Speed, _C_Threshold, _C_Feather, time) * _C_Amount;
                float sampleX = saturate(aX + bX + cX);

                float aY = SampleLayerFace(uvY, _A_Scale, _A_Speed, _A_Threshold, _A_Feather, time) * _A_Amount;
                float bY = SampleLayerFace(uvY, _B_Scale, _B_Speed, _B_Threshold, _B_Feather, time) * _B_Amount;
                float cY = SampleLayerFace(uvY, _C_Scale, _C_Speed, _C_Threshold, _C_Feather, time) * _C_Amount;
                float sampleY = saturate(aY + bY + cY);

                float aZ = SampleLayerFace(uvZ, _A_Scale, _A_Speed, _A_Threshold, _A_Feather, time) * _A_Amount;
                float bZ = SampleLayerFace(uvZ, _B_Scale, _B_Speed, _B_Threshold, _B_Feather, time) * _B_Amount;
                float cZ = SampleLayerFace(uvZ, _C_Scale, _C_Speed, _C_Threshold, _C_Feather, time) * _C_Amount;
                float sampleZ = saturate(aZ + bZ + cZ);

                // Blend face samples by triplanar weights
                float effectSample = sampleX * w.x + sampleY * w.y + sampleZ * w.z;
                effectSample = saturate(effectSample);

                // Focal mask (object-space focal)
                float3 focalObj = _FocalObj.xyz;
                float objDist = distance(IN.positionOS, focalObj);
                float focalMask = saturate((objDist - _FocalRadius) / max(1e-5, _FocalFeather)); // 0 at center, 1 outside

                // Face dimming by view to keep the hero object readable
                float3 V = normalize(_WorldSpaceCameraPos.xyz - IN.positionWS);
                float faceW = saturate(dot(n, V));
                float faceDimMask = lerp(_FaceDim, 1.0, faceW);
                effectSample *= faceDimMask;

                // Corner vignette via distance to corner (soft)
                float3 Q = H - abs(IN.positionOS);
                float dCorner = length(Q);
                float cornerMask = smoothstep(0.0, (H.x + H.y + H.z) * 0.33, dCorner);
                // Apply corner mask lightly to background to keep center brighter
                float3 background = bgColor * lerp(0.9, 1.0, cornerMask);

                // Depth fade: slightly reduce effect near far planes (object-space distance proxy)
                float depthFade = saturate(1.0 - saturate((objDist - 0.0) / (max(0.0001, H.z * 3.0))));

                // Final effect mask
                float finalMask = effectSample * focalMask * depthFade * _GlobalIntensity;

                // Apply HDR bloom boost by scaling the effect color before adding
                float3 effectHDR = ApplySaturation(effectColor, _Saturation) * (_BloomBoost);

                // Compose: keep empty/background color strictly separate, then add effect color on top
                float3 finalRGB = background + effectHDR * finalMask;

                return float4(finalRGB, 1.0);
            }

            ENDHLSL
        }
    }

    FallBack Off
}
