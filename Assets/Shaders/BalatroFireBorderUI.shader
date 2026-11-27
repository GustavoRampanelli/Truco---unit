Shader "Truco/BalatroFireBorderUI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Speed ("Flame Speed", Float) = 3.5
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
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

            fixed4 _Color;
            float _Speed;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                OUT.color = IN.color * _Color;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;
                float2 edgeDist = min(uv, 1.0 - uv);
                float d = min(edgeDist.x, edgeDist.y);

                float t = _Time.y * _Speed;
                float flicker = sin(uv.x * 18.0 + t) * cos(uv.y * 14.0 - t * 1.3) * 0.035;
                float rim = smoothstep(0.11 + flicker, 0.0, d);

                fixed3 fireCol = lerp(fixed3(1.0, 0.25, 0.05), fixed3(1.0, 0.90, 0.25), smoothstep(0.08, 0.01, d));
                fixed4 res = fixed4(fireCol, rim * IN.color.a);
                return res;
            }
            ENDCG
        }
    }
}
