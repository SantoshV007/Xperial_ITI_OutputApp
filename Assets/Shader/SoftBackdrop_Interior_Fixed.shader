Shader "Custom/SoftBackdrop_Interior_Corners"
{
    Properties
    {
        // Main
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
        _FlipY("Flip Y (platform fix)", Range(0,1)) = 0

        // Corner tint / shadow
        _CornerColor("Corner Color", Color) = (0.03,0.07,0.10,1)
        _CornerRadius("Corner Radius (screen)", Range(0.0,0.7)) = 0.25
        _CornerFalloff("Corner Falloff", Range(0.001,0.5)) = 0.12
        _CornerStrength("Corner Strength", Range(0,1)) = 0.9
        _CornerInvert("Corner Invert (1=ring)", Range(0,1)) = 0

        // Debug / safety
        _DebugSolid("Debug - Draw solid color (1 = on)", Range(0,1)) = 0
        _DebugColor("Debug Color", Color) = (1,0,1,1)
    }

    SubShader
    {
        // Draw early so other objects may occlude us if you want; ZTest Always ensures it still draws
        Tags { "Queue"="Background" "RenderType"="Transparent" }
        LOD 100

        Pass
        {
            Cull Off        // show interior
            ZWrite Off      // don't write to depth
            ZTest Always    // always draw (guaranteed visible for debugging)
            ColorMask RGB
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 screenPos : TEXCOORD0;
            };

            // main params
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

            // corner params
            float4 _CornerColor;
            float _CornerRadius;
            float _CornerFalloff;
            float _CornerStrength;
            float _CornerInvert;

            // debug
            float _DebugSolid;
            float4 _DebugColor;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            // Hermite smoothstep
            float smoothHermite(float a, float b, float x)
            {
                float t = saturate((x - a) / max(1e-5, b - a));
                return t * t * (3.0 - 2.0 * t);
            }

            // distance to nearest screen corner
            float cornerDistance(float2 uv)
            {
                // compute distances to four corners and return minimum
                float2 d0 = uv - float2(0.0, 0.0);
                float2 d1 = uv - float2(1.0, 0.0);
                float2 d2 = uv - float2(0.0, 1.0);
                float2 d3 = uv - float2(1.0, 1.0);
                float m0 = dot(d0,d0);
                float m1 = dot(d1,d1);
                float m2 = dot(d2,d2);
                float m3 = dot(d3,d3);
                float m = min(min(m0,m1), min(m2,m3));
                return sqrt(m); // actual euclidean distance
            }

            float4 frag(v2f i) : SV_Target
            {
                // Debug override: show solid color to confirm material renders
                if (_DebugSolid > 0.5)
                    return _DebugColor;

                // normalized screen uv (0..1)
                float2 uv = i.screenPos.xy / i.screenPos.w;
                if (_FlipY > 0.5) uv.y = 1.0 - uv.y;

                // radial light
                float2 center = _Center.xy;
                float2 toCenter = uv - center;
                float dist = length(toCenter);
                float r = saturate(dist / max(1e-5, _Radius));
                float radial = pow(1.0 - r, _Power);

                // vignette
                float vignette = 1.0 - pow(saturate(dist), _EdgeFalloff) * _VignetteStrength;
                vignette = saturate(vignette);

                // base colors and glow
                float3 centerCol = _Color.rgb * (0.6 + radial * 0.9);
                float3 edgeCol = _VignetteColor.rgb;
                float3 baseBackground = lerp(edgeCol, centerCol, radial * 0.86);
                float3 background = lerp(baseBackground, baseBackground * vignette, 0.6);

                // glow layer separated so corners can block it
                float3 glowLayer = _Color.rgb * radial * 0.9;

                // floor seam highlight
                float band = 1.0 - smoothHermite(_FloorPosition, _FloorPosition + _FloorHeightBlend, uv.y);
                float floorGlow = pow(1.0 - abs((uv.x - center.x) / max(1e-3, _Radius)), 2.5) * _FloorGlow;
                float spec = pow(saturate(band + floorGlow), 2.0) * _SpecularBoost;
                float3 floorTint = lerp(background, background * 1.12 + 0.02, spec * 0.9);
                float horizonFade = smoothstep(0.0, 1.0, (uv.y - _FloorPosition) / (0.5));
                float3 preCorner = lerp(floorTint, background, horizonFade);

                // corner mask (1 = corner effect present)
                float dCorner = cornerDistance(uv);
                float cornerMask = 1.0 - smoothHermite(_CornerRadius, _CornerRadius + _CornerFalloff, dCorner);
                if (_CornerInvert > 0.5) cornerMask = 1.0 - cornerMask;
                cornerMask = saturate(cornerMask * _CornerStrength);

                // compose: apply glow but exclude corners; then mix corner color
                float3 withGlow = preCorner + glowLayer * (1.0 - cornerMask) * 0.6;
                float3 finalColor = lerp(withGlow, _CornerColor.rgb, cornerMask);

                // small grading
                finalColor = lerp(finalColor, finalColor * 1.02 + float3(0.0, 0.006, 0.01), 0.07);

                return float4(finalColor, 1.0);
            }
            ENDCG
        }
    }

    FallBack "Unlit/Color"
}
