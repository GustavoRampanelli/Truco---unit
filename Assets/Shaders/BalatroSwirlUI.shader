Shader "Truco/BalatroSwirlUI"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Color1 ("Primary Color", Color) = (0.04, 0.14, 0.22, 1)
        _Color2 ("Secondary Color", Color) = (0.42, 0.05, 0.10, 1)
        _Color3 ("Accent Color", Color) = (0.28, 0.08, 0.36, 1)
        _Speed ("Swirl Speed", Float) = 0.35
        _Scale ("Pattern Scale", Float) = 3.2
        _Contrast ("Contrast", Float) = 1.15
        _PixelDensity ("Pixel Density", Float) = 240.0

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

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
            fixed4 _Color1;
            fixed4 _Color2;
            fixed4 _Color3;
            float _Speed;
            float _Scale;
            float _Contrast;
            float _PixelDensity;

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
                // Balatro-style quantized pixel grid
                float2 pixelUV = floor(IN.texcoord * float2(_PixelDensity * 1.777, _PixelDensity)) / float2(_PixelDensity * 1.777, _PixelDensity);
                float2 uv = (pixelUV - 0.5) * 2.0;
                float t = _Time.y * _Speed;

                float len = length(uv);
                float angle = atan2(uv.y, uv.x) + len * 1.8 - t * 0.6;

                float2 p = float2(cos(angle), sin(angle)) * len * _Scale;
                float wave1 = sin(p.x + sin(p.y + t));
                float wave2 = cos(p.y * 1.3 - cos(p.x * 1.1 - t * 0.8));
                float v = (wave1 + wave2) * 0.5;
                v = saturate(v * 0.5 + 0.5);
                v = pow(v, _Contrast);

                fixed4 col = lerp(_Color1, _Color2, smoothstep(0.15, 0.75, v));
                col = lerp(col, _Color3, smoothstep(0.72, 0.98, v) * 0.65);

                // Subtle CRT / vignette darkening at edges
                float vig = 1.0 - smoothstep(0.55, 1.35, len) * 0.55;
                col.rgb *= vig;
                col.a = IN.color.a;
                return col;
            }
            ENDCG
        }
    }
}
