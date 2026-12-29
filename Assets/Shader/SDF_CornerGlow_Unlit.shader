Shader "Custom/SDF_CornerGlow_Unlit"
{
    Properties
    {
        _BaseColor     ("Base Color", Color) = (0.043, 0.047, 0.063, 1) // #0B0C10
        [HDR]_GlowColor("Glow Color (HDR)", Color) = (0.173, 0.909, 1, 1) // #2CE8FF
        _HalfExtents   ("Half Extents (Object Units)", Vector) = (0.5, 0.5, 0.5, 0)

        _Radius        ("Corner Radius", Range(0, 2)) = 0.35
        _Softness      ("Edge Softness", Range(0, 1)) = 0.15
        _Intensity     ("Glow Intensity", Range(0, 5)) = 1.0
        _Power         ("Corner Concentration (Pow)", Range(0.1, 4)) = 1.25

        _FaceVignette  ("Face Vignette (0..1)", Range(0, 1)) = 0.25

        _Animate       ("Animate Pulse (0/1)", Range(0, 1)) = 0
        _PulseSpeed    ("Pulse Speed", Range(0, 5)) = 0.7
        _PulseDepth    ("Pulse Depth", Range(0, 0.5)) = 0.15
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

            Cull Front            // Render cube interior for outward-wound meshes
            ZWrite On
            ZTest LEqual
            Blend One Zero        // Opaque; bloom will still catch HDR values

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma target 3.0

            // URP core includes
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
                float3 positionOS : TEXCOORD0; // pass object-space position to fragment
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _GlowColor;
                float4 _HalfExtents; // xyz used

                float   _Radius;
                float   _Softness;
                float   _Intensity;
                float   _Power;

                float   _FaceVignette;

                float   _Animate;
                float   _PulseSpeed;
                float   _PulseDepth;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_TRANSFER_INSTANCE_ID(IN, OUT);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.positionOS = IN.positionOS.xyz;     // keep in object space for SDF
                return OUT;
            }

            // Smoothstep helper
            inline float smoothband(float d, float inner, float outer)
            {
                // 1 inside inner radius, 0 past outer radius
                float t = saturate((d - inner) / max(1e-5, (outer - inner)));
                return 1.0 - t;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                // --- Core SDF (object space) ---
                float3 p  = IN.positionOS;               // object-space position
                float3 H  = _HalfExtents.xyz;            // half extents of the box
                float3 A  = abs(p);
                float3 Q  = H - A;                        // distances to planes along each axis (inside: positive)

                // Distance to nearest CORNER (inside box)
                float  dCorner = length(Q);

                // Corner glow mask using radius + softness
                float inner = _Radius;
                float outer = _Radius + _Softness;
                float cornerGlow = smoothband(dCorner, inner, outer);

                // Concentrate toward corners
                cornerGlow = pow(saturate(cornerGlow), _Power);

                // Optional pulse animation
                #if defined(SHADER_API_DESKTOP) || defined(SHADER_API_MOBILE)
                float pulse = 1.0;
                if (_Animate > 0.0)
                {
                    float t = _Time.y * _PulseSpeed;
                    pulse = 1.0 + sin(t) * _PulseDepth;
                    cornerGlow *= lerp(1.0, pulse, saturate(_Animate));
                }
                #endif

                // --- Face-center vignette (keeps face centers a bit darker / less glow) ---
                // dPlane is large in face centers, small near edges/corners
                float dPlane = max(Q.x, max(Q.y, Q.z));
                // Map to 0..1 mask; tweak the ranges to taste
                float v = smoothstep(_Radius * 1.2, _Radius * 2.5, dPlane);
                float faceMask = lerp(1.0, 1.0 - 0.35 * v, saturate(_FaceVignette));

                // Colors
                float3 baseCol = _BaseColor.rgb;
                float3 glowCol = _GlowColor.rgb * cornerGlow * _Intensity;

                float3 finalRGB = (baseCol * faceMask) + glowCol;

                return float4(finalRGB, 1.0);
            }
            ENDHLSL
        }
    }

    FallBack Off
}
