Shader "Custom/TouchRipple"
{
    Properties{
        _MainTex("Texture", 2D) = "white" {}
        _TouchPos("Touch Position (uv)", Vector) = (0.5, 0.5, 0, 0)
        _TimeFactor("Time Factor", Float) = 0
        _Strength("Distortion Strength", Float) = 0.05
        _Radius("Effect Radius", Float) = 0.2
    }
    SubShader{
        Tags{ "RenderType"="Opaque" }
        LOD 100
        Pass{
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex: POSITION; float2 uv: TEXCOORD0; };
            struct v2f     { float2 uv: TEXCOORD0; float4 vertex: SV_POSITION; };

            sampler2D _MainTex; float4 _MainTex_ST;
            float4 _TouchPos; float _TimeFactor; float _Strength; float _Radius;

            v2f vert (appdata v){
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target{
                float2 diff = i.uv - _TouchPos.xy;
                float dist = length(diff);
                if (dist < _Radius){
                    float ripple = sin(dist * 40 - _TimeFactor * 8) * (1.0 - saturate(dist / _Radius));
                    i.uv += normalize(diff) * ripple * _Strength;
                }
                return tex2D(_MainTex, i.uv);
            }
            ENDCG
        }
    }
}
