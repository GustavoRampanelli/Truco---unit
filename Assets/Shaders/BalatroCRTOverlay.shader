Shader "Truco/BalatroCRTOverlay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _ScanlineIntensity ("Scanline Intensity", Range(0, 0.4)) = 0.14
        _ScanlineCount ("Scanline Count", Float) = 270.0
        _VignetteStrength ("Vignette Strength", Range(0, 0.8)) = 0.48
        _GrilleStrength ("Phosphor Grille", Range(0, 0.25)) = 0.06
        _GrainStrength ("Film Grain", Range(0, 0.15)) = 0.045
        _EdgeChromatic ("Edge Chromatic", Range(0, 0.25)) = 0.08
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
            float _GrainStrength;
            float _EdgeChromatic;

            v2f vert(appdata_t IN)
            {
                v2f OUT;
                OUT.vertex = UnityObjectToClipPos(IN.vertex);
                OUT.texcoord = IN.texcoord;
                return OUT;
            }

            float Hash12(float2 p)
            {
                float3 p3 = frac(float3(p.xyx) * 0.1031);
                p3 += dot(p3, p3.yzx + 33.33);
                return frac((p3.x + p3.y) * p3.z);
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

                // Animated film grain
                float grain = Hash12(floor(uv * float2(480.0, 270.0)) + floor(_Time.y * 24.0) * 17.3);
                float grainAlpha = grain * _GrainStrength;

                // Edge vignette + subtle chromatic tint at outer rim
                float2 centered = (uv - 0.5) * 2.0;
                float dist = dot(centered, centered);
                float vig = smoothstep(0.50, 1.55, dist) * _VignetteStrength;
                float edgeRim = smoothstep(0.75, 1.55, dist) * _EdgeChromatic;
                fixed3 tint = lerp(fixed3(0.02, 0.01, 0.02), fixed3(0.18, 0.02, 0.22), edgeRim * (centered.x > 0 ? 1.0 : 0.4));

                float totalDark = saturate(scanAlpha + grilleAlpha + grainAlpha + vig);
                return fixed4(tint, totalDark);
            }
            ENDCG
        }
    }
}
