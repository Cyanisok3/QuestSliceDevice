Shader "SliceLab/Strata"
{
    Properties { _Offset ("Cut (m)", Float) = 0 }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma multi_compile_instancing
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Offset;
            CBUFFER_END
            struct In { float3 pos:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Out { float4 pos:SV_POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float d:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            Out vert(In i)
            {
                Out o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                float3 p = i.pos;
                bool plane = i.uv.x > 2;
                if (plane) p.x = _Offset - 0.3;
                o.d = i.pos.x + 0.3 - _Offset;
                float3 eye = TransformWorldToView(TransformObjectToWorld(p));
                if (!plane) eye.xy += i.uv * (abs(o.d) < 0.008 ? 0.0046 : 0.0031);
                o.pos = mul(UNITY_MATRIX_P,float4(eye,1));
                o.uv = i.uv;
                o.color = i.color;
                return o;
            }
            half4 frag(Out i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i); if (i.uv.x > 2) return i.color;
                clip(i.d + 0.00001);
                float r = dot(i.uv,i.uv);
                clip(1-r);
                float4 c = i.d < 0.008 ? float4(1,0.51,0.12,1) : i.color;
                c.a *= 1-smoothstep(0.62,1,r);
                return c;
            }
            ENDHLSL
        }
    }
}
