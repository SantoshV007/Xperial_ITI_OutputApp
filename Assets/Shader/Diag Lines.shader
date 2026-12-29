Shader "URP/Diag Lines"
{
    Properties
    {
        _LineColor   ("Line Color", Color) = (1,1,0,1)
        _ThicknessPx ("Thickness (px)", Float) = 4.0
        _ZTestMode   ("ZTest (0:Never 4:LEqual 8:Always)", Float) = 8  // default Always for debug
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest [_ZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "DiagLines"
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
                float2 ndc = pixelOffset * 2.0 / _ScreenParams.xy;
                return ndc * w;
            }

            v2f vert(uint vid : SV_VertexID)
            {
                // 6 verts per segment (two triangles)
                // 0:A+n, 1:A-n, 2:B+n, 3:B+n, 4:A-n, 5:B-n
                uint seg = vid / 6;
                uint c   = vid % 6;
                uint iA = seg * 2, iB = iA + 1;

                float3 wA = _Points[iA];
                float3 wB = _Points[iB];

                float4 cA = TransformWorldToHClip(float4(wA,1));
                float4 cB = TransformWorldToHClip(float4(wB,1));

                float2 aN = cA.xy / max(cA.w, 1e-6);
                float2 bN = cB.xy / max(cB.w, 1e-6);
                float2 dN = bN - aN;
                float len = max(length(dN), 1e-6);
                float2 t  = dN / len;
                float2 n  = float2(-t.y, t.x);

                float2 offA = PixelToClipOffset(n * _ThicknessPx, cA.w);
                float2 offB = PixelToClipOffset(n * _ThicknessPx, cB.w);

                float4 Aplus  = float4(cA.xy + offA, cA.zw);
                float4 Aminus = float4(cA.xy - offA, cA.zw);
                float4 Bplus  = float4(cB.xy + offB, cB.zw);
                float4 Bminus = float4(cB.xy - offB, cB.zw);

                float4 outCS =
                    (c==0)?Aplus : (c==1)?Aminus : (c==2)?Bplus :
                    (c==3)?Bplus : (c==4)?Aminus : Bminus;

                v2f o; o.posCS = outCS; o.col = _LineColor; return o;
            }

            half4 frag(v2f i) : SV_Target { return i.col; }
            ENDHLSL
        }
    }
}