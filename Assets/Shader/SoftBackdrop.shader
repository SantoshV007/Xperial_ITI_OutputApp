Shader "Custom/SoftBackdrop"
{
    Properties
    {
        _Color("Base Color", Color) = (0.86,0.92,0.96,1)
        _VignetteColor("Vignette Color", Color) = (0.05,0.12,0.18,1)
        _Center("Light Center (Screen UV)", Vector) = (0.5,0.55,0,0)
        _Radius("Light Radius (screen)", Range(0.02,2)) = 0.6
        _Power("Light Power (softness)", Range(0.1,8)) = 1.8
        _VignetteStrength("Vignette Strength", Range(0,2)) = 1.2
        _FloorPosition("Floor seam Y (screen UV)", Range(0,1)) = 0.22
        _FloorHeightBlend("Floor blend height (screen)", Range(0.001,0.5)) = 0.08
        _FloorGlow("Floor center glow", Range(0,2)) = 0.6
        _SpecularBoost("Floor specular boost", Range(0,4)) = 0.7
        _EdgeFalloff("Edge falloff (vignette curve)", Range(0.1,4)) = 1.0
        _FlipY("Flip Y (platform fix)", Range(0,1)) = 0 // set to 1 if vertically flipped
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Transparent" }
        LOD 100
        Blend Off

        Pass
        {
            Cull Off           // show both sides / interior
            ZWrite Off         // don't write depth so it won't occlude other objects
            ZTest Always       // draw regardless of existing depth (safer for inside-cube backdrop)
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            float4 _Color;
            float4 _VignetteColor;
            float4 _Center;
            float _Radius;
            float _Power;
            float _VignetteStrength;
            float _FloorPosition;
            float _FloorHeightBlend;
            float _FloorGlow;
            float _SpecularBoost;
            float _EdgeFalloff;
            float _FlipY;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            float softstep(float a, float b, float x)
            {
                float t = saturate((x - a) / max(1e-5, b - a));
                return t * t * (3.0 - 2.0 * t);
            }

            float4 frag(v2f i) : SV_Target
            {
                // get normalized screen uv 0..1
                float2 screenUV = i.screenPos.xy / i.screenPos.w;

                // Some platforms invert the screen Y; allow parameter to flip if needed
                if (_FlipY > 0.5) screenUV.y = 1.0 - screenUV.y;

                float2 center = _Center.xy;

                float2 toCenter = screenUV - center;
                float dist = length(toCenter);

                float r = saturate(dist / max(1e-5, _Radius));
                float radial = pow(1.0 - r, _Power);

                float vignette = 1.0 - pow(saturate(dist), _EdgeFalloff) * _VignetteStrength;
                vignette = saturate(vignette);

                float3 centerCol = _Color.rgb * (0.6 + radial * 0.9);
                float3 edgeCol = _VignetteColor.rgb;
                float3 background = lerp(edgeCol, centerCol, radial);
                background = lerp(background, background * vignette, 0.6);

                float band = 1.0 - softstep(_FloorPosition, _FloorPosition + _FloorHeightBlend, screenUV.y);
                float floorGlow = pow(1.0 - abs((screenUV.x - center.x) / max(1e-3, _Radius)), 2.5) * _FloorGlow;
                float spec = pow(saturate(band + floorGlow), 2.0) * _SpecularBoost;

                float3 floorTint = lerp(background, background * 1.12 + 0.02, spec * 0.9);
                float horizonFade = smoothstep(0.0, 1.0, (screenUV.y - _FloorPosition) / (0.5));
                float3 final = lerp(floorTint, background, horizonFade);

                final = lerp(final, final * 1.02 + float3(0.0, 0.006, 0.01), 0.07);

                return float4(final, 1.0);
            }
            ENDCG
        }
    }
    FallBack "Unlit/Color"
}