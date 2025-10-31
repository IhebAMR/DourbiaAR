Shader "Unlit/OcculationShader"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0, 0, 1)
        _SemanticTex ("Semantic Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        LOD 100

        Pass
        {
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _SemanticTex;
            float4 _Color;
            float4x4 _SemanticMat; // Declared here only

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 semanticUV = mul(_SemanticMat, float4(i.uv, 0, 1)).xy;
                float foliage = tex2D(_SemanticTex, semanticUV).r;

                clip(foliage - 0.5); // Discard pixels if foliage is not detected

                return _Color;
            }
            ENDCG
        }
    }
}
