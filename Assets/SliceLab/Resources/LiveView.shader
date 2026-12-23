Shader "SliceLab/LiveView"
{
 Properties { _MainTex ("Camera",2D)="black" {} }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
  Pass
  {
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
    float4 _AB,_CD,_Tint,_Params;
   CBUFFER_END
   struct In {float3 pos:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
   struct Out {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
   Out vert(In i)
   {
    Out o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=TransformObjectToHClip(i.pos);o.uv=i.uv;return o;
   }
   float segment(float2 p,float2 a,float2 b)
   {
    float2 v=b-a;
    return length(p-a-v*saturate(dot(p-a,v)/max(dot(v,v),.00001)));
   }
   half4 frag(Out i):SV_Target
   {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    half3 rgb=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb;
    float2 p=float2(i.uv.x,1-i.uv.y)*_Params.xy;
    float d=10000;
    if(_Params.z==1)d=abs(length(p-_AB.xy)-14);
    if(_Params.z==2)d=segment(p,_AB.xy,_AB.zw);
    if(_Params.z==3)
    {
     d=min(segment(p,_AB.xy,_AB.zw),segment(p,_AB.zw,_CD.xy));
     d=min(d,min(segment(p,_CD.xy,_CD.zw),segment(p,_CD.zw,_AB.xy)));
    }
    return half4(lerp(rgb,_Tint.rgb,1-smoothstep(1.35,2.6,d)),1);
   }
   ENDHLSL
  }
 }
}
