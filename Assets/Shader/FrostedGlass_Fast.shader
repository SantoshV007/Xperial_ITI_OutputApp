Shader "Custom/FrostedGlass_Fast"
{
    Properties
    {
        _Opacity ("Glass Opacity", Range(0,1)) = 0.7
        _Distortion ("Distortion Strength", Range(0,0.05)) = 0.02
        _LayerSpread ("Layer Spread", Range(0.5,3)) = 1.5
        _LayerCount ("Blur Layers (1–8)", Range(1,8)) = 4
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderPipeline"="UniversalPipeline"
            "RenderType"="Transparent"
        }

        Pass
        {
            Name "FrostedGlass"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 screenPos   : TEXCOORD0;
                float2 uv          : TEXCOORD1;
            };

            TEXTURE2D(_CameraOpaqueTexture);
            SAMPLER(sampler_CameraOpaqueTexture);

            CBUFFER_START(UnityPerMaterial)
                float _Opacity;
                float _Distortion;
                float _LayerSpread;
                float _LayerCount;
            CBUFFER_END

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.screenPos   = ComputeScreenPos(o.positionHCS);
                o.uv          = v.uv;
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float2 screenUV = i.screenPos.xy / i.screenPos.w;

                // --- DEPTH FETCH ---
                int2 pixelCoord = int2(screenUV * _ScreenParams.xy);

                float sceneDepth = LinearEyeDepth(
                    LoadSceneDepth(pixelCoord),
                    _ZBufferParams
                );

                float glassDepth = LinearEyeDepth(
                    i.screenPos.z / i.screenPos.w,
                    _ZBufferParams
                );

                // --- FOREGROUND → NO BLUR ---
                if (sceneDepth <= glassDepth + 0.0005)
                {
                    half4 sharp = SAMPLE_TEXTURE2D(
                        _CameraOpaqueTexture,
                        sampler_CameraOpaqueTexture,
                        screenUV
                    );
                    return half4(sharp.rgb, _Opacity);
                }

                // --- STABLE PER-PIXEL RANDOM ---
                float rand = frac(
                    sin(dot(i.uv, float2(12.9898,78.233))) * 43758.5453
                );

                // --- CIRCULAR MULTI-LAYER BLUR ---
                half3 color = 0;
                float weight = 0;

                [unroll]
                for (int l = 0; l < 8; l++)
                {
                    if (l >= _LayerCount) break;

                    float t = (l + rand) / _LayerCount;
                    float angle = t * 6.2831853; // 2π
                    float radius = _Distortion * t * _LayerSpread;

                    float2 offset = float2(
                        cos(angle),
                        sin(angle)
                    ) * radius;

                    color += SAMPLE_TEXTURE2D(
                        _CameraOpaqueTexture,
                        sampler_CameraOpaqueTexture,
                        screenUV + offset
                    ).rgb;

                    weight += 1;
                }

                color /= weight;

                return half4(color, _Opacity);
            }
            ENDHLSL
        }
    }
}





// {
//     Properties
//     {
//         _Distortion ("Distortion Strength", Range(0,0.05)) = 0.02
//         _LayerSpread ("Layer Spread", Range(0.5,3)) = 1.5
//         _LayerCount ("Blur Layers (1–8)", Range(1,8)) = 4
//         _NoiseTex ("Noise Texture", 2D) = "white" {}
//         _Opacity ("Opacity", Range(0,1)) = 0.7
//     }

//     SubShader
//     {
//         Tags
//         {
//             "Queue"="Transparent"
//             "RenderPipeline"="UniversalPipeline"
//             "RenderType"="Transparent"
//         }

//         Pass
//         {
//             Blend SrcAlpha OneMinusSrcAlpha
//             ZWrite Off
//             Cull Back

//             HLSLPROGRAM
//             #pragma vertex vert
//             #pragma fragment frag

//             #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
//             #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

//             struct Attributes
//             {
//                 float4 positionOS : POSITION;
//                 float2 uv : TEXCOORD0;
//             };

//             struct Varyings
//             {
//                 float4 positionHCS : SV_POSITION;
//                 float4 screenPos : TEXCOORD0;
//                 float2 uv : TEXCOORD1;
//             };

//             TEXTURE2D(_CameraOpaqueTexture);
//             SAMPLER(sampler_CameraOpaqueTexture);

//             TEXTURE2D(_NoiseTex);
//             SAMPLER(sampler_NoiseTex);

//             CBUFFER_START(UnityPerMaterial)
//                 float _Distortion;
//                 float _LayerSpread;
//                 float _LayerCount;
//                 float _Opacity;
//             CBUFFER_END

//             Varyings vert (Attributes v)
//             {
//                 Varyings o;
//                 o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
//                 o.screenPos = ComputeScreenPos(o.positionHCS);
//                 o.uv = v.uv;
//                 return o;
//             }

//             half4 frag (Varyings i) : SV_Target
//             {
//                 float2 screenUV = i.screenPos.xy / i.screenPos.w;

//                 // --- Depth check ---
//                 int2 pixelCoord = int2(screenUV * _ScreenParams.xy);
//                 float sceneDepth = LinearEyeDepth(
//                     LoadSceneDepth(pixelCoord),
//                     _ZBufferParams
//                 );

//                 float glassDepth = LinearEyeDepth(
//                     i.screenPos.z / i.screenPos.w,
//                     _ZBufferParams
//                 );

//                 // Foreground → sharp
//                 if (sceneDepth < glassDepth)
//                 {
//                     half4 sharp = SAMPLE_TEXTURE2D(
//                         _CameraOpaqueTexture,
//                         sampler_CameraOpaqueTexture,
//                         screenUV
//                     );
//                     return half4(sharp.rgb, _Opacity);
//                 }

//                 // --- Multi-layer circular blur ---
//                 half3 color = 0;
//                 float weight = 0;
//                 // Stable per-pixel random (from UV)
//                 float rand = frac(sin(dot(i.uv, float2(12.9898,78.233))) * 43758.5453);
//                 [unroll]
//                 for (int l = 0; l < 8; l++)
//                 {
//                     if (l >= _LayerCount) break;
//                     float t = (l + rand) / _LayerCount;
//                     // Circular angle
//                     float angle = t * 6.2831853; // 2π
//                     // Radial spread
//                     float radius = _Distortion * t * _LayerSpread;
//                     float2 offset = float2(cos(angle), sin(angle)) * radius;
//                     half3 sampleCol = SAMPLE_TEXTURE2D(
//                         _CameraOpaqueTexture,
//                         sampler_CameraOpaqueTexture,
//                         screenUV + offset
//                     ).rgb;
//                     color += sampleCol;
//                     weight += 1;
//                 }
//                 color /= weight;


//                 return half4(color, _Opacity);
//             }
//             ENDHLSL
//         }
//     }
// }