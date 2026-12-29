Shader "URP/Procedural Silhouette Lines"
{
    Properties
    {
        _LineColor   ("Line Color", Color) = (1,1,0,1)
        _ThicknessPx ("Thickness (px)", Float) = 2.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" }
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off

        Pass
        {
            Name "ProceduralLines"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            StructuredBuffer<float3> _Points;   // world-space endpoints A,B,A,B,...
            int   _SegmentCount;
            float _ThicknessPx;
            float4 _LineColor;

            struct v2f { float4 posCS : SV_POSITION; half4 col : COLOR0; };

            float2 PixelToClipOffset(float2 pixelOffset, float w)
            {
                float2 ndc = pixelOffset * 2.0 / _ScreenParams.xy; // pixels->NDC
                return ndc * w;                                     // NDC->clip
            }

            v2f vert(uint vid : SV_VertexID)
            {
                // 6 verts per line segment (two triangles forming a quad)
                // 0: A +n, 1: A -n, 2: B +n, 3: B +n, 4: A -n, 5: B -n
                uint segIndex = vid / 6;
                uint corner   = vid % 6;

                uint pA = segIndex * 2;
                uint pB = pA + 1;

                float3 wA = _Points[pA];
                float3 wB = _Points[pB];

                float4 cA = TransformWorldToHClip(float4(wA, 1.0));
                float4 cB = TransformWorldToHClip(float4(wB, 1.0));

                float2 aNDC = cA.xy / max(cA.w, 1e-6);
                float2 bNDC = cB.xy / max(cB.w, 1e-6);

                float2 dirNDC = bNDC - aNDC;
                float len = max(length(dirNDC), 1e-6);
                float2 t = dirNDC / len;
                float2 n = float2(-t.y, t.x); // perpendicular in NDC

                float2 offA = PixelToClipOffset(n * _ThicknessPx, cA.w);
                float2 offB = PixelToClipOffset(n * _ThicknessPx, cB.w);

                float4 A_plus  = float4(cA.xy + offA, cA.zw);
                float4 A_minus = float4(cA.xy - offA, cA.zw);
                float4 B_plus  = float4(cB.xy + offB, cB.zw);
                float4 B_minus = float4(cB.xy - offB, cB.zw);

                float4 outCS;
                if      (corner == 0) outCS = A_plus;
                else if (corner == 1) outCS = A_minus;
                else if (corner == 2) outCS = B_plus;
                else if (corner == 3) outCS = B_plus;
                else if (corner == 4) outCS = A_minus;
                else                  outCS = B_minus;

                v2f o; o.posCS = outCS; o.col = _LineColor; return o;
            }

            half4 frag(v2f i) : SV_Target { return i.col; }
            ENDHLSL
        }
    }
    FallBack Off
}
