Shader "CustomRenderTexture/OverlayShader"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
    }

     SubShader
     {
         Tags
         {
             "RenderPipeline" = "UniversalPipeline"
             "RenderType" = "Opaque"
             "Queue" = "Geometry"
         }
        Pass
        {
            Name "OverlayShader"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            float4 _Color;


            struct appdata
            {
                float4 positionOS : POSITION;
            };
            struct v2f
            {
                float4 positionCS : SV_Position;
            };

            v2f vert(appdata v)
            {
                v2f o = (v2f)0;

                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);

                return o;
            }
            
            float4 frag(v2f i) : SV_Target
            {
                return _Color;
            }
            ENDHLSL
        }
    }
}
