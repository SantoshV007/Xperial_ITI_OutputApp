Shader "Custom/UnderwaterCaustics_Unlit"
{
    Properties
    {
        _EmptyColor     ("Empty Space Color", Color) = (0.03, 0.05, 0.08, 1)
        [HDR]_CausticColor("Caustic Color (HDR)", Color) = (0.25, 0.95, 1.0, 1)

        _HalfExtents    ("Half Extents (Object Units)", Vector) = (0.5,0.5,0.5,0)

        // Caustic layers
        _ScaleA         ("Layer A Scale", Range(0.3, 8.0)) = 1.2
        _SpeedA         ("Layer A Speed", Range(-3.0, 3.0)) = 0.12
        _AmountA        ("Layer A Amount", Range(0,2)) = 1.0

        _ScaleB         ("Layer B Scale", Range(0.5, 16.0)) = 4.0
        _SpeedB         ("Layer B Speed", Range(-6.0, 6.0)) = -0.28
        _AmountB        ("Layer B Amount", Range(0,2)) = 0.6

        _ScaleC         ("Layer C Scale", Range(1.0, 64.0)) = 12.0
        _SpeedC         ("Layer C Speed", Range(-12.0, 12.0)) = 0.5
        _AmountC        ("Layer C Amount", Range(0,1)) = 0.28

        _Intensity      ("Global Intensity", Range(0,4)) = 1.0
        _Contrast       ("Contrast", Range(0.2, 3.0)) = 1.05
        _Feather        ("Edge Feather", Range(0.0, 0.5)) = 0.06

        // Focal clean area (object-space)
        _FocalObj       ("Focal Position (object)", Vector) = (0,0,0,0)
        _FocalRadius    ("Focal Radius", Range(0,2)) = 0.28
        _FocalFeather   ("Focal Feather", Range(0.001, 1.0)) = 0.18

        // Readability / layout
        _PanelMargin    ("Panel Margin", Range(0,0.45)) = 0.06
        _FaceDim        ("Far-Face Dim (0..1)", Range(0,1)) = 0.32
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
                float4 _CausticColor;
                float4 _HalfExtents;

                float _ScaleA; float _SpeedA; float _AmountA;
                float _ScaleB; float _SpeedB; float _AmountB;
                float _ScaleC; float _SpeedC; float _AmountC;

                float _Intensity; float _Contrast; float _Feather;

                float4 _FocalObj; float _FocalRadius; float _FocalFeather;

                float _PanelMargin; float _FaceDim; float _BlendSharpness;
            CBUFFER_END

            // small hash for per-face decorrelation
            inline float hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            // cheap band-limited noise via summed sines (0..1)
            inline float noise2(float2 p)
            {
                float n = 0.0;
                n += 0.5000 * sin(dot(p, float2(12.9898,78.233)));
                n += 0.2500 * sin(dot(p, float2(39.3468,11.135)));
                n += 0.1250 * sin(dot(p, float2(73.1561,52.982)));
                n += 0.0625 * sin(dot(p, float2(141.236,95.23)));
                return 0.5 + 0.5 * (n / (0.5 + 0.25 + 0.125 + 0.0625));
            }

            // FBM-like (cheap)
            inline float fbm2(float2 p)
            {
                float s = 0.0;
                s += 0.5000 * noise2(p * 1.0);
                s += 0.2500 * noise2(p * 2.0);
                s += 0.1250 * noise2(p * 4.0);
                s += 0.0625 * noise2(p * 8.0);
                return saturate(s);
            }

            // Caustic ridge function: create bright ridges simulating light caustics
            // returns 0..1 per sample
            inline float CausticRidge(float sample, float contrast)
            {
                // push into thin, bright ridges by sharpening and thresholding
                float v = pow(saturate(sample), contrast * 1.2);
                // emphasize high-frequency peaks
                v = smoothstep(0.7, 1.0, v) * (v * 1.05);
                return saturate(v);
            }

            // Per-face layer sampling helper
            inline float SampleCausticLayer(float2 uvC, float scale, float speed, float amount, float time)
            {
                // decorrelate faces by rotation
                float h = hash12(uvC * 12.3456);
                float ang = h * 6.2831853;
                float c = cos(ang), s = sin(ang);
                float2 ruv = float2(uvC.x * c - uvC.y * s, uvC.x * s + uvC.y * c);

                // move and scale
                float2 p = ruv * scale + float2(time * speed * 0.5, -time * speed * 0.31);

                // warp slightly with low frequency noise to simulate water surface variability
                float warp = 0.2 * noise2(p * 0.17 + float2(0.13, 0.31));
                p += warp;

                // get fbm field
                float f = fbm2(p);

                // create caustic ridges from the fbm
                float ridge = CausticRidge(f, 1.0 + (1.0 - saturate(amount)) * 0.8);

                // modulate intensity by amount and return
                return ridge * amount;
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
                // Background (empty space) - kept strictly separate
                float3 bg = _EmptyColor.rgb;
                float3 causticCol = _CausticColor.rgb;

                // triplanar blend weights from world normal
                float3 n = normalize(IN.normalWS);
                float3 w = pow(abs(n), _BlendSharpness);
                w /= max(1e-5, (w.x + w.y + w.z));

                // face-local UVs in [0,1] then map to [-1,1], with panel margin
                float3 H = _HalfExtents.xyz;
                float2 uvX = (IN.positionOS.zy + H.zy) / (2.0 * H.zy);
                float2 uvY = (IN.positionOS.xz + H.xz) / (2.0 * H.xz);
                float2 uvZ = (IN.positionOS.xy + H.xy) / (2.0 * H.xy);
                uvX = saturate(uvX) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvY = saturate(uvY) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvZ = saturate(uvZ) * (1.0 - _PanelMargin) * 2.0 - 1.0;

                float time = _Time.y;

                // sample layers on each face using helper
                float aX = SampleCausticLayer(uvX, _ScaleA, _SpeedA, _AmountA, time);
                float bX = SampleCausticLayer(uvX, _ScaleB, _SpeedB, _AmountB, time);
                float cX = SampleCausticLayer(uvX, _ScaleC, _SpeedC, _AmountC, time);
                float sampleX = saturate(aX + bX + cX);

                float aY = SampleCausticLayer(uvY, _ScaleA, _SpeedA, _AmountA, time);
                float bY = SampleCausticLayer(uvY, _ScaleB, _SpeedB, _AmountB, time);
                float cY = SampleCausticLayer(uvY, _ScaleC, _SpeedC, _AmountC, time);
                float sampleY = saturate(aY + bY + cY);

                float aZ = SampleCausticLayer(uvZ, _ScaleA, _SpeedA, _AmountA, time);
                float bZ = SampleCausticLayer(uvZ, _ScaleB, _SpeedB, _AmountB, time);
                float cZ = SampleCausticLayer(uvZ, _ScaleC, _SpeedC, _AmountC, time);
                float sampleZ = saturate(aZ + bZ + cZ);

                // blend by face orientation
                float sample = sampleX * w.x + sampleY * w.y + sampleZ * w.z;
                sample = pow(saturate(sample), _Contrast) * _Intensity;

                // focal clean mask (object-space)
                float3 focalObj = _FocalObj.xyz;
                float objDist = distance(IN.positionOS, focalObj);
                float focalMask = saturate((objDist - _FocalRadius) / max(1e-5, _FocalFeather)); // 0 near center, 1 outside

                // face dimming by view
                float3 V = normalize(_WorldSpaceCameraPos.xyz - IN.positionWS);
                float faceW = saturate(dot(n, V));
                float faceDimMask = lerp(_FaceDim, 1.0, faceW);

                // corner vignette (soft)
                float3 Q = H - abs(IN.positionOS);
                float dCorner = length(Q);
                float cornerMask = smoothstep(0.0, (H.x + H.y + H.z) * 0.33, dCorner);

                // depth fade (soften effect on distant fragments - use objDist as proxy)
                float depthFade = saturate(1.0 - saturate((objDist - 0.0) / (max(1e-5, H.z * 3.0))));

                // final effect mask
                float finalMask = sample * focalMask * faceDimMask * depthFade;

                // soft feathering near panel edges (use uv magnitude approx)
                float edgeMask = 1.0;
                {
                    float2 uvFace = uvX; // using uvX as representative; triplanar blends will make it seam-free
                    float edge = saturate(1.0 - max(abs(uvFace.x), abs(uvFace.y)));
                    edgeMask = pow(edge, 0.6);
                }
                finalMask *= edgeMask;

                // Keep empty-space color strictly separate; add caustic effect on top
                float3 finalRGB = bg * cornerMask + causticCol * finalMask;

                return float4(finalRGB, 1.0);
            }

            ENDHLSL
        }
    }

    FallBack Off
}
