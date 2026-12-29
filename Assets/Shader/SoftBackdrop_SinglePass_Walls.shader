Shader "Custom/SoftBackdrop_SinglePass_Walls"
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
        _FlipY("Flip Y (platform fix)", Range(0,1)) = 0

        // corner tint / shadow
        _CornerColor("Corner Color", Color) = (0.03,0.07,0.10,1)
        _CornerRadius("Corner Radius (screen)", Range(0.0,0.7)) = 0.25
        _CornerFalloff("Corner Falloff", Range(0.001,0.5)) = 0.12
        _CornerStrength("Corner Strength", Range(0,1)) = 0.9
        _CornerInvert("Corner Invert (1=ring)", Range(0,1)) = 0

        // side walls
        _LeftWallX("Left Wall X (screen)", Range(0,1)) = 0.12
        _RightWallX("Right Wall X (screen)", Range(0,1)) = 0.88
        _WallWidth("Wall Width (screen)", Range(0.001,0.5)) = 0.06
        _WallBlend("Wall Blend (softness)", Range(0.001,0.3)) = 0.06
        _WallColor("Wall Color", Color) = (0.09,0.12,0.16,1)
        _WallGlow("Wall Glow", Range(0,2)) = 0.45
        _WallSpecBoost("Wall Spec Boost", Range(0,4)) = 0.6
        _WallStrength("Wall Strength (0..1)", Range(0,1)) = 1.0

        // behavior
        _AlwaysOnTop("Always draw on top (not recommended)", Range(0,1)) = 0

        // debug
        _DebugSolid("Debug - Draw solid color (1 = on)", Range(0,1)) = 0
        _DebugColor("Debug Color", Color) = (1,0,1,1)
    }

    SubShader
    {
        // Render early so normal geometry can draw in front
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        LOD 150

        Pass
        {
            Cull Off
            ZWrite Off
            // Use LEqual so nearer objects are visible; if _AlwaysOnTop==1 we'll still output but try to avoid forcing Always depth state.
            ZTest LEqual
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

            // wall params
            float _LeftWallX;
            float _RightWallX;
            float _WallWidth;
            float _WallBlend;
            float4 _WallColor;
            float _WallGlow;
            float _WallSpecBoost;
            float _WallStrength;

            // behavior/debug
            float _AlwaysOnTop;
            float _DebugSolid;
            float4 _DebugColor;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                return o;
            }

            float smoothHermite(float a, float b, float x)
            {
                float t = saturate((x - a) / max(1e-5, b - a));
                return t * t * (3.0 - 2.0 * t);
            }

            float cornerDistance(float2 uv)
            {
                float2 d0 = uv - float2(0.0, 0.0);
                float2 d1 = uv - float2(1.0, 0.0);
                float2 d2 = uv - float2(0.0, 1.0);
                float2 d3 = uv - float2(1.0, 1.0);
                float m0 = dot(d0,d0);
                float m1 = dot(d1,d1);
                float m2 = dot(d2,d2);
                float m3 = dot(d3,d3);
                float m = min(min(m0,m1), min(m2,m3));
                return sqrt(m);
            }

            float wallMaskAt(float xCenter, float uvx, float width, float blend)
            {
                float half = width * 0.5;
                float dist = abs(uvx - xCenter);
                float s = smoothHermite(half, half + blend, dist);
                return saturate(1.0 - s);
            }

            float4 ComposeBackdrop(float2 uv)
            {
                float2 center = _Center.xy;
                float2 toCenter = uv - center;
                float dist = length(toCenter);
                float r = saturate(dist / max(1e-5, _Radius));
                float radial = pow(1.0 - r, _Power);

                float vignette = 1.0 - pow(saturate(dist), _EdgeFalloff) * _VignetteStrength;
                vignette = saturate(vignette);

                float3 centerCol = _Color.rgb * (0.6 + radial * 0.9);
                float3 edgeCol = _VignetteColor.rgb;
                float3 baseBackground = lerp(edgeCol, centerCol, radial * 0.86);
                float3 background = lerp(baseBackground, baseBackground * vignette, 0.6);
                float3 glowLayer = _Color.rgb * radial * 0.9;

                // floor seam (horizontal)
                float band = 1.0 - smoothHermite(_FloorPosition, _FloorPosition + _FloorHeightBlend, uv.y);
                float floorGlow = pow(1.0 - abs((uv.x - center.x) / max(1e-3, _Radius)), 2.5) * _FloorGlow;
                float specFloor = pow(saturate(band + floorGlow), 2.0) * _SpecularBoost;
                float3 floorTint = lerp(background, background * 1.12 + 0.02, specFloor * 0.9);
                float horizonFade = smoothstep(0.0, 1.0, (uv.y - _FloorPosition) / (0.5));
                float3 preCorner = lerp(floorTint, background, horizonFade);

                // corner mask (1 at corner)
                float dCorner = cornerDistance(uv);
                float cornerMask = 1.0 - smoothHermite(_CornerRadius, _CornerRadius + _CornerFalloff, dCorner);
                if (_CornerInvert > 0.5) cornerMask = 1.0 - cornerMask;
                cornerMask = saturate(cornerMask * _CornerStrength);

                // side walls
                float leftMask = wallMaskAt(_LeftWallX, uv.x, _WallWidth, _WallBlend) * _WallStrength;
                float rightMask = wallMaskAt(_RightWallX, uv.x, _WallWidth, _WallBlend) * _WallStrength;
                float wallMask = saturate(max(leftMask, rightMask));
                float wallVertFactor = pow(1.0 - abs((uv.y - center.y) / max(0.001, _Radius)), 2.0);
                float wallSpec = pow(saturate(wallMask * (wallVertFactor * _WallGlow)), 1.6) * _WallSpecBoost;

                // mask excludes areas where glow shouldn't appear
                float maskExclude = saturate(1.0 - cornerMask) * (1.0 - wallMask);
                float3 withGlow = preCorner + glowLayer * maskExclude * 0.6;

                // apply wall color & spec
                float3 wallBase = lerp(withGlow, _WallColor.rgb, wallMask * 0.95);
                float3 wallSpecular = _Color.rgb * wallSpec * 0.6;
                float3 afterWalls = wallBase + wallSpecular;

                // final compose with corners
                float3 finalColor = lerp(afterWalls, _CornerColor.rgb, cornerMask);
                finalColor = lerp(finalColor, finalColor * 1.02 + float3(0.0, 0.006, 0.01), 0.07);

                return float4(finalColor, 1.0);
            }

            float4 frag(v2f i) : SV_Target
            {
                // debug: show solid color to confirm rendering
                if (_DebugSolid > 0.5) return _DebugColor;

                // If user insisted on AlwaysOnTop, we still attempt to output but depth test is LEqual in pass.
                // Keep _AlwaysOnTop as a hint only — we avoid global state changes that would break scene composition.
                float2 uv = i.screenPos.xy / i.screenPos.w;
                if (_FlipY > 0.5) uv.y = 1.0 - uv.y;

                float4 outCol = ComposeBackdrop(uv);

                return outCol;
            }
            ENDCG
        }
    }

    FallBack "Unlit/Color"
}