Shader "Ascension/Survey" {
 Properties { _FogMap ("Discovery", 2D) = "white" {} _SoilToggle ("Soil", Float) = 0 }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_FogMap); SAMPLER(sampler_FogMap);
 float _SoilToggle;
 struct App { float4 p:POSITION; float4 c:COLOR; };
 struct Out { float4 p:SV_POSITION; float4 c:COLOR; float2 uv:TEXCOORD0; };
 Out vert(App a){Out o; o.p=TransformObjectToHClip(a.p.xyz); o.uv=(TransformObjectToWorld(a.p.xyz).xz+0.5)/161.0; o.c=a.c;return o;}
 half4 frag(Out i):SV_Target{
 float2 f=SAMPLE_TEXTURE2D(_FogMap,sampler_FogMap,i.uv).rg;
 half3 h=lerp(i.c.rgb,lerp(half3(.39,.16,.05),half3(.03,.55,.19),f.g),step(.5,i.c.a)*_SoilToggle);
 return half4(lerp(half3(.009,.017,.026),h,f.r),1);
 }
 ENDHLSL
 }
 }
}
