Shader "Custom/UI/WavyPanelSimple"
{
    Properties
    {
        _MainColor ("Main Color", Color) = (0.08, 0.09, 0.16, 0.9)
        _BorderColor ("Border Color", Color) = (0.4, 0.8, 1.0, 1.0)
        _WaveAmount ("Wave Amount", Range(0, 0.05)) = 0.015
        _WaveSpeed ("Wave Speed", Range(0, 10)) = 2.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _MainColor;
            fixed4 _BorderColor;
            float _WaveAmount;
            float _WaveSpeed;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            v2f vert(appdata v)
            {
                v2f o;

                float2 centeredUv = v.uv - 0.5;

                float wave =
                    sin((v.uv.y + _Time.y * _WaveSpeed) * 20.0) *
                    _WaveAmount;

                v.vertex.x += wave * 100.0;

                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;

                float border =
                    step(uv.x, 0.04) +
                    step(1.0 - uv.x, 0.04) +
                    step(uv.y, 0.04) +
                    step(1.0 - uv.y, 0.04);

                fixed4 color = _MainColor;

                if (border > 0)
                    color = _BorderColor;

                color *= i.color;
                return color;
            }
            ENDCG
        }
    }
}