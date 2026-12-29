Shader "Custom/InteriorCube_Lit"
{
    Properties
    {
        _Color("Base Color", Color) = (0.86,0.92,0.96,1)
        _VignetteColor("Vignette Color", Color) = (0.05,0.12,0.18,1)
        _Center("Light Center (Screen UV)", Vector) = (0.5,0.55,0,0)
        _Radius("Light Radius", Range(0.02,2)) = 0.6
        _Power("Light Power", Range(0.1,8)) = 1.8
        _VignetteStrength("Vignette Strength", Range(0,2)) = 1.2
        _FloorPosition("Floor seam Y", Range(0,1)) = 0.22
        _FloorHeightBlend("Floor blend height", Range(0.001,0.5)) = 0.08
        _FloorGlow("Floor glow", Range(0,2)) = 0.6
        _SpecularBoost("Floor specular", Range(0,4)) = 0.7
        _EdgeFalloff("Edge falloff", Range(0.1,4)) = 1.0
        _FlipY("Flip Y", Range(0,1)) = 0

        // Corners
        _CornerColor("Corner Color", Color) = (0.03,0.07,0.10,1)
        _CornerRadius("Corner Radius", Range(0,0.7)) = 0.25
        _CornerFalloff("Corner Falloff", Range(0.001,0.5)) = 0.12
        _CornerStrength("Corner Strength", Range(0,1)) = 0.9

        // Side walls
        _LeftWallX("Left Wall X", Range(0,1)) = 0.12
        _RightWallX("Right Wall X", Range(0,1)) = 0.88
        _WallWidth("Wall Width", Range(0.001,0.5)) = 0.06
        _WallBlend("Wall Blend", Range(0.001,0.3)) = 0.06
        _WallColor("Wall Color", Color) = (0.09,0.12,0.16,1)
        _WallGlow("Wall Glow", Range(0,2)) = 0.45
        _WallSpecBoost("Wall Spec Boost", Range(0,4)) = 0.6
        _WallStrength("Wall Strength", Range(0,1)) = 1.0

        // New 3D style controls
        _WallAngle("Wall Tilt Angle", Range(-80,80)) = 0
        _PerspectiveMix("3D Perspective Mix", Range(0,1)) = 0.8

        // Debug
        _DebugSolid("Debug Solid", Range(0,1)) = 0
        _DebugColor("Debug Color", Color) = (1,0,1,1)
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        Cull Off
        ZWrite Off
        ZTest LEqual
        LOD 150

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 screenPos : TEXCOORD0;
                float3 localPos : TEXCOORD1;
            };

            float4 _Color, _VignetteColor, _Center, _CornerColor, _WallColor, _DebugColor;
            float _Radius, _Power, _VignetteStrength, _FloorPosition, _FloorHeightBlend;
            float _FloorGlow, _SpecularBoost, _EdgeFalloff, _FlipY;
            float _CornerRadius, _CornerFalloff, _CornerStrength;
            float _LeftWallX, _RightWallX, _WallWidth, _WallBlend;
            float _WallGlow, _WallSpecBoost, _WallStrength;
            float _WallAngle, _PerspectiveMix;
            float _DebugSolid;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(o.pos);
                o.localPos = v.vertex.xyz;
                return o;
            }

            float softstep(float a, float b, float x)
            {
                float t = saturate((x - a) / max(1e-5, b - a));
                return t * t * (3.0 - 2.0 * t);
            }

            float4 frag(v2f i) : SV_Target
            {
                if (_DebugSolid > 0.5) return _DebugColor;

                float2 uv = i.screenPos.xy / i.screenPos.w;
                if (_FlipY > 0.5) uv.y = 1 - uv.y;

                // --- 3D interior projection based on local cube space ---
                float3 p = i.localPos;
                // simulate wall tilt by rotating local Z around Y axis
                float rad = radians(_WallAngle);
                float3x3 rot = float3x3(
                    cos(rad), 0, sin(rad),
                    0, 1, 0,
                    -sin(rad), 0, cos(rad)
                );
                float3 tilted = mul(rot, p);

                // normalized local coords (-1..1)
                float2 localUV = saturate((tilted.xz + 1.0) * 0.5);
                // blend screen uv and local uv for perspective
                float2 finalUV = lerp(localUV, uv, _PerspectiveMix);

                // --- old radial light logic ---
                float2 center = _Center.xy;
                float2 toCenter = finalUV - center;
                float dist = length(toCenter);
                float r = saturate(dist / max(1e-5, _Radius));
                float radial = pow(1 - r, _Power);

                float vignette = 1 - pow(saturate(dist), _EdgeFalloff) * _VignetteStrength;
                vignette = saturate(vignette);

                float3 centerCol = _Color.rgb * (0.6 + radial * 0.9);
                float3 edgeCol = _VignetteColor.rgb;
                float3 background = lerp(edgeCol, centerCol, radial);
                background = lerp(background, background * vignette, 0.6);

                // floor mask using local Y (bottom is y=-1)
                float floorMask = 1.0 - softstep(_FloorPosition, _FloorPosition + _FloorHeightBlend, (p.y + 1) * 0.5);
                float floorGlow = pow(1 - abs((uv.x - center.x) / max(0.001, _Radius)), 2.5) * _FloorGlow;
                float spec = pow(saturate(floorMask + floorGlow), 2.0) * _SpecularBoost;

                // combine base & floor tint
                float3 floorTint = lerp(background, background * 1.12 + 0.02, spec * 0.9);
                float3 col = lerp(floorTint, background, smoothstep(0,1,(p.y + 1)*0.5));

                // --- side walls using local X ---
                float leftMask = smoothstep(-1.0, -1.0 + _WallWidth*2.0, p.x);
                float rightMask = smoothstep(1.0, 1.0 - _WallWidth*2.0, p.x);
                float wallMask = saturate((1-leftMask) + (1-rightMask));
                float3 wallBase = lerp(col, _WallColor.rgb, wallMask * _WallStrength);

                // add subtle wall glow
                float wallSpec = pow(1 - abs(p.z), 2.0) * _WallGlow;
                wallBase += _Color.rgb * wallSpec * _WallSpecBoost * wallMask;

                // --- corner darkening ---
                float cornerDist = length(float2(p.x, p.z));
                float cornerMask = saturate(1.0 - smoothstep(_CornerRadius, _CornerRadius + _CornerFalloff, cornerDist));
                wallBase = lerp(wallBase, _CornerColor.rgb, cornerMask * _CornerStrength);

                return float4(wallBase, 1);
            }
            ENDCG
        }
    }
    FallBack "Unlit/Color"
}
