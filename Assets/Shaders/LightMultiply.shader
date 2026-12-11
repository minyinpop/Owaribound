Shader "Owaribound/Light Multiply"
{
    Properties
    {
        _MainTex ("Light Map", 2D) = "white" {}
        _SunColor ("Sun Color", Color) = (1, 1, 1, 1)   // ✅
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend DstColor Zero
        ZWrite Off
        Cull Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            half4 _SunColor;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 map = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                half3 light = max(map.a * _SunColor.rgb, map.rgb);
                return half4(light, 1);
            }
            ENDHLSL
        }
    }
}