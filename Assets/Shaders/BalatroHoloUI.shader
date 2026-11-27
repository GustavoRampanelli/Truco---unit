Shader "Truco/BalatroHoloUI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _HoloStrength ("Holo Strength", Range(0, 1)) = 0.42
        _Speed ("Speed", Float) = 1.6
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            float _HoloStrength;
            float _Speed;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed3 HueToRGB(float h)
            {
                float3 rgb = saturate(abs(fmod(h * 6.0 + float3(0, 4, 2), 6.0) - 3.0) - 1.0);
                return rgb;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, IN.texcoord) * IN.color;
                float diag = IN.texcoord.x * 1.4 + IN.texcoord.y * 0.9 + _Time.y * _Speed * 0.35;
                fixed3 rainbow = HueToRGB(frac(diag));
                float shimmer = sin(IN.texcoord.x * 12.0 - _Time.y * _Speed * 2.5 + IN.texcoord.y * 6.0) * 0.5 + 0.5;
                tex.rgb = lerp(tex.rgb, tex.rgb * 0.65 + rainbow * 0.75, _HoloStrength * (0.45 + shimmer * 0.55));
                return tex;
            }
            ENDCG
        }
    }
}
