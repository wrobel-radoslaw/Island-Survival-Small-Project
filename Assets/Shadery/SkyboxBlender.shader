Shader "Skybox/Blended" {
    Properties {
        _Tint ("Tint Color", Color) = (.5, .5, .5, .5)
        _TexA ("Skybox A", Cube) = "white" {}
        _TexB ("Skybox B", Cube) = "white" {}
        _Blend ("Blend", Range(0.0, 1.0)) = 0.0
        _Exposure ("Exposure", Range(0, 8)) = 1.0
    }
    SubShader {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            samplerCUBE _TexA;
            samplerCUBE _TexB;
            float _Blend;
            float4 _Tint;
            half _Exposure;

            struct appdata_t {
                float4 vertex : POSITION;
            };
            struct v2f {
                float4 vertex : SV_POSITION;
                float3 texcoord : TEXCOORD0;
            };
            v2f vert (appdata_t v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.vertex.xyz;
                return o;
            }
            fixed4 frag (v2f i) : SV_Target {
                fixed4 colA = texCUBE(_TexA, i.texcoord);
                fixed4 colB = texCUBE(_TexB, i.texcoord);
                // Mieszanie:
                fixed4 col = lerp(colA, colB, _Blend); 
                return col * _Tint * _Exposure;
            }
            ENDCG
        }
    }
}