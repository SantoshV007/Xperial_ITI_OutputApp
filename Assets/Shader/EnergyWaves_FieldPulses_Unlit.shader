Shader "Custom/EnergyWaves_FieldPulses_Unlit"
{
    Properties
    {
        // Colors
        _EmptyColor     ("Empty Space Color", Color) = (0.03, 0.04, 0.06, 1)
        [HDR]_PulseColor("Pulse Color (HDR)", Color) = (0.18, 0.95, 1.0, 1)

        // Box size (object space half-extents)
        _HalfExtents    ("Half Extents (Object Units)", Vector) = (0.5, 0.5, 0.5, 0)

        // Radial wave
        _RadialFreq     ("Radial Frequency", Range(0.5, 40.0)) = 6.0
        _RadialWidth    ("Radial Width", Range(0.001, 1.0)) = 0.12
        _RadialSpeed    ("Radial Speed", Range(-6.0, 6.0)) = 0.9
        _RadialNoise    ("Radial Noise Amount", Range(0.0, 1.5)) = 0.25

        // Directional sweep
        _SweepDir       ("Sweep Direction (Object)", Vector) = (0, 0, 1, 0)
        _SweepFreq      ("Sweep Frequency", Range(0.1, 30.0)) = 3.0
        _SweepWidth     ("Sweep Width", Range(0.001, 1.0)) = 0.14
        _SweepSpeed     ("Sweep Speed", Range(-6.0, 6.0)) = 0.6
        _SweepNoise     ("Sweep Noise Amount", Range(0.0, 1.5)) = 0.18

        // Misc
        _GlobalIntensity("Global Intensity", Range(0, 4)) = 1.0
        _Feather        ("Edge Feather", Range(0.0, 0.5)) = 0.04
        _PanelMargin    ("Panel Margin", Range(0,0.45)) = 0.06

        // Focal clean area (object-space)
        _FocalObj       ("Focal Position (object)", Vector) = (0,0,0,0)
        _FocalRadius    ("Focal Radius", Range(0,2)) = 0.30
        _FocalFeather   ("Focal Feather", Range(0.001, 1.0)) = 0.18

        // Readability
        _FaceDim        ("Face Dim (0..1)", Range(0,1)) = 0.35
        _CornerVignette ("Corner Vignette (0..1)", Range(0,1)) = 0.22

        _BlendSharpness ("Triplanar Blend Sharpness", Range(0.5, 8.0)) = 2.6
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            Name "Unlit"
            Tags { "LightMode" = "UniversalForward" }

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
                float4 _PulseColor;
                float4 _HalfExtents;

                float _RadialFreq; float _RadialWidth; float _RadialSpeed; float _RadialNoise;
                float _SweepDir_x; float _SweepDir_y; float _SweepDir_z; float _SweepFreq;
                float _SweepWidth; float _SweepSpeed; float _SweepNoise;

                float _GlobalIntensity; float _Feather; float _PanelMargin;

                float4 _FocalObj; float _FocalRadius; float _FocalFeather;

                float _FaceDim; float _CornerVignette; float _BlendSharpness;
            CBUFFER_END

            // tiny hash for variation
            inline float hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
            }

            // cheap smooth noise using sines (0..1)
            inline float noise2(float2 p)
            {
                float n = 0.0;
                n += 0.5000 * sin(dot(p, float2(12.9898,78.233)));
                n += 0.2500 * sin(dot(p, float2(39.3468,11.135)));
                n += 0.1250 * sin(dot(p, float2(73.1561,52.982)));
                n += 0.0625 * sin(dot(p, float2(141.236,95.23)));
                return 0.5 + 0.5 * (n / (0.5 + 0.25 + 0.125 + 0.0625));
            }

            // smooth band generator (0..1) centered on phase=0 with width and feather
            inline float softBand(float phase, float width, float feather)
            {
                // phase is periodic (any float) -> convert to fractional distance to center
                float f = frac(phase);
                float dc = abs(f - 0.5) * 2.0; // 0 center, 1 edges
                float inner = 1.0 - width;
                float soft = smoothstep(inner - feather, inner, dc) * (1.0 - smoothstep(1.0, 1.0 + feather, dc));
                // clamp to 0..1
                return saturate(soft);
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
                float3 pulseCol = _PulseColor.rgb;

                // triplanar blend weights from world normal
                float3 n = normalize(IN.normalWS);
                float3 w = pow(abs(n), _BlendSharpness);
                w /= max(1e-5, (w.x + w.y + w.z));

                // Build per-face centered UVs [-1..1] with panel margin
                float3 H = _HalfExtents.xyz;
                float2 uvX = (IN.positionOS.zy + H.zy) / (2.0 * H.zy);
                float2 uvY = (IN.positionOS.xz + H.xz) / (2.0 * H.xz);
                float2 uvZ = (IN.positionOS.xy + H.xy) / (2.0 * H.xy);
                uvX = saturate(uvX) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvY = saturate(uvY) * (1.0 - _PanelMargin) * 2.0 - 1.0;
                uvZ = saturate(uvZ) * (1.0 - _PanelMargin) * 2.0 - 1.0;

                float time = _Time.y;

                // RADIAL wave (object-space distance to focal)
                float3 focalObj = _FocalObj.xyz;
                float objDist = distance(IN.positionOS, focalObj);
                float radialPhase = objDist * _RadialFreq - time * _RadialSpeed;

                // Add noise to radial phase per-fragment (using position projected)
                float2 rp = IN.positionOS.xz * (0.5 + hash12(IN.positionOS.xy) * 0.5);
                float rNoise = (noise2(rp * (_RadialFreq * 0.3 + 1.0)) - 0.5) * _RadialNoise;
                float radialBand = softBand(radialPhase + rNoise, _RadialWidth, _Feather);

                // SWEEP directional wave (project position onto sweep dir)
                float3 sweepDir = normalize(float3(_SweepDir_x, _SweepDir_y, _SweepDir_z));
                // fallback to Z-forward if zero
                if (all(sweepDir == 0.0)) sweepDir = float3(0,0,1);
                float sweepProjection = dot(IN.positionOS, sweepDir); // scalar position along sweep
                float sweepPhase = sweepProjection * _SweepFreq - time * _SweepSpeed;
                // noise
                float2 sp = IN.positionOS.xy * (0.5 + hash12(IN.positionOS.yz) * 0.5);
                float sNoise = (noise2(sp * (_SweepFreq * 0.25 + 1.0)) - 0.5) * _SweepNoise;
                float sweepBand = softBand(sweepPhase + sNoise, _SweepWidth, _Feather);

                // Combine wave families (max so they don't desaturate each other)
                float combined = saturate(max(radialBand, sweepBand));

                // Per-face variations: sample layers per face for slight visual difference
                float sampleX = 0.0;
                {
                    float2 uv = uvX * 0.5; // smaller scale for face-specific noise
                    float h = hash12(uv * 12.345);
                    float faceNoise = noise2(uv * (1.0 + h*2.0) + float2(time*0.02, -time*0.01));
                    sampleX = combined * faceNoise;
                }
                float sampleY = 0.0;
                {
                    float2 uv = uvY * 0.5;
                    float h = hash12(uv * 11.113);
                    float faceNoise = noise2(uv * (1.0 + h*2.2) + float2(-time*0.015, time*0.03));
                    sampleY = combined * faceNoise;
                }
                float sampleZ = 0.0;
                {
                    float2 uv = uvZ * 0.5;
                    float h = hash12(uv * 9.187);
                    float faceNoise = noise2(uv * (1.0 + h*1.7) + float2(time*0.018, time*0.012));
                    sampleZ = combined * faceNoise;
                }

                // Blend face samples by orientation weights
                float waveSample = sampleX * w.x + sampleY * w.y + sampleZ * w.z;

                // Focal mask (keep center clean)
                float focalMask = saturate((objDist - _FocalRadius) / max(1e-5, _FocalFeather)); // 0 near center, 1 outside
                // Depth fade (object-space distance as proxy)
                float depthFade = saturate(1.0 - saturate((objDist - 0.5) / 2.0)); // soft falloff with distance (tweak if needed)

                // Face dimming based on view direction
                float3 V = normalize(_WorldSpaceCameraPos.xyz - IN.positionWS);
                float faceW = saturate(dot(n, V));
                float faceDimMask = lerp(_FaceDim, 1.0, faceW);

                // Corner vignette (subtle)
                float3 Q = H - abs(IN.positionOS);
                float dCorner = length(Q);
                float vign = smoothstep(0.0, (H.x + H.y + H.z) * 0.33 * 0.5, dCorner);
                float cornerMask = lerp(1.0 - 0.25 * _CornerVignette, 1.0, saturate(vign));

                // Compose colors: keep empty/background separate and add pulse emission
                float3 bg = baseCol * cornerMask;
                float pulse = waveSample * focalMask * depthFade * faceDimMask * _GlobalIntensity;

                // tone clamp / softness for emission
                pulse = smoothstep(0.0, 1.0, pulse);

                float3 finalRGB = bg + pulseCol * pulse;

                return float4(finalRGB, 1.0);
            }

            ENDHLSL
        }
    }

    FallBack Off
}
