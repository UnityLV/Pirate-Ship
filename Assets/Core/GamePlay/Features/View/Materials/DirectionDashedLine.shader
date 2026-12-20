Shader "Custom/DirectionDashedLine"
{
    Properties
    {
        _Color ("Dash Color", Color) = (0.96, 0.90, 0.76, 0.95)
        _OutlineColor ("Outline Color", Color) = (0.14, 0.09, 0.07, 0.85)
        _DashLength ("Dash Length", Float) = 0.55
        _GapLength ("Gap Length", Float) = 0.45
        _DashThickness ("Dash Thickness", Float) = 0.18
        _OutlineWidth ("Outline Width", Float) = 0.05
        _StartGap ("Start Gap", Float) = 0.55
        _EndGap ("End Gap", Float) = 0.55
        _FadeLength ("End Fade Length", Float) = 0.45
        _ScrollSpeed ("Scroll Speed", Float) = 0.0
        _LineLength ("Line Length (Auto)", Float) = 5.0
        _LineWidth ("Line Width (Auto)", Float) = 0.5
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            fixed4 _Color;
            fixed4 _OutlineColor;
            float _DashLength;
            float _GapLength;
            float _DashThickness;
            float _OutlineWidth;
            float _StartGap;
            float _EndGap;
            float _FadeLength;
            float _ScrollSpeed;
            float _LineLength;
            float _LineWidth;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float lineLen = max(_LineLength, 0.0001);
                float lineWidth = max(_LineWidth, 0.0001);
                float x = i.uv.x * lineLen;
                float y = (i.uv.y - 0.5) * lineWidth;

                float dashLen = max(_DashLength, 0.01);
                float gapLen = max(_GapLength, 0.01);
                float period = dashLen + gapLen;

                float maxVisualHalf = max(lineWidth * 0.5 - 0.01, 0.005);
                float outlineW = clamp(_OutlineWidth, 0.0, maxVisualHalf * 0.6);
                float halfThick = clamp(_DashThickness * 0.5, 0.005, maxVisualHalf - outlineW);

                float xFromEnd = lineLen - x;
                float scrollPos = xFromEnd + _Time.y * _ScrollSpeed;
                float cellX = scrollPos - period * floor(scrollPos / period) - period * 0.5;
                float halfSegment = max(dashLen * 0.5 - halfThick, 0.0);

                float dx = max(abs(cellX) - halfSegment, 0.0);
                float dist = length(float2(dx, y)) - halfThick;

                float aa = max(fwidth(dist), 0.004);
                float fillMask = 1.0 - smoothstep(-aa, aa, dist);
                float outlineMask = (outlineW > 0.0001)
                    ? (1.0 - smoothstep(outlineW - aa, outlineW + aa, dist))
                    : fillMask;

                fixed4 fillCol = _Color * i.color;
                fixed4 outCol = _OutlineColor;
                outCol.a *= i.color.a;

                float inAlpha = fillMask * fillCol.a;
                float outAlpha = outlineMask * outCol.a;
                float alpha = inAlpha + outAlpha * (1.0 - inAlpha);
                fixed3 rgb = (fillCol.rgb * inAlpha + outCol.rgb * outAlpha * (1.0 - inAlpha)) / max(alpha, 0.0001);

                float fadeLen = max(_FadeLength, 0.001);
                float startFade = smoothstep(_StartGap, _StartGap + fadeLen, x);
                float endFade = smoothstep(_EndGap, _EndGap + fadeLen, lineLen - x);
                alpha *= startFade * endFade;

                return fixed4(rgb, alpha);
            }
            ENDCG
        }
    }

    Fallback Off
}
