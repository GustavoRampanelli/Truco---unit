Shader "Truco/BalatroCRTOverlay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _ScanlineIntensity ("Scanline Intensity", Range(0, 0.4)) = 0.14
        _ScanlineCount ("Scanline Count", Float) = 270.0
        _VignetteStrength ("Vignette Strength", Range(0, 0.8)) = 0.48
        _GrilleStrength ("Phosphor Grille", Range(0, 0.25)) = 0.06
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
        }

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
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                float2 texcoord : TEXCOORD0;
            };

            float _ScanlineIntensity;
            float _ScanlineCount;
            float _VignetteStrength;
            float _GrilleStrength;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                return OUT;
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                float2 uv = IN.texcoord;

                // Subtle CRT scanlines
                float scan = sin(uv.y * _ScanlineCount * 6.2831853 + _Time.y * 1.5) * 0.5 + 0.5;
                float scanAlpha = (1.0 - scan) * _ScanlineIntensity;

                // Subtle vertical RGB phosphor grille
                float grille = sin(uv.x * 480.0 * 6.2831853) * 0.5 + 0.5;
                float grilleAlpha = (1.0 - grille) * _GrilleStrength;

                // Edge vignette (curved monitor feel)
                float2 centered = (uv - 0.5) * 2.0;
                float dist = dot(centered, centered);
                float vig = smoothstep(0.55, 1.55, dist) * _VignetteStrength;

                float totalDark = saturate(scanAlpha + grilleAlpha + vig);
                return fixed4(0.02, 0.01, 0.02, totalDark);
            }
            ENDCG
        }
    }
}
