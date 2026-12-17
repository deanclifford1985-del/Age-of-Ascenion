Shader "Ascension/Overhanging boughs"
{
    Properties { _Opacity ("Opacity", Float)=.12 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back
            HLSLPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            struct In { float4 p:POSITION; float3 n:NORMAL; float4 c:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Out { float4 p:SV_POSITION; float4 c:COLOR; };
            CBUFFER_START(UnityPerMaterial)
                float _Opacity;
            CBUFFER_END
            Out vert(In v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Out o;
                o.p=TransformObjectToHClip(v.p.xyz);
                float key=smoothstep(-.48,.88,dot(TransformObjectToWorldNormal(v.n),float3(-.48,.79,-.36)));
                // Keep the crown overhead. Clear only low boughs around a
                // reserved tree while the axe is swinging underneath it.
                float a=_Opacity==0?smoothstep(1.94,2.68,v.p.y):_Opacity;
                o.c=half4(SRGBToLinear(v.c.rgb)*(.64+.63*key)*v.c.a,a);
                return o;
            }
            half4 frag(Out i):SV_Target { clip(i.c.a-.001); return i.c; }
            ENDHLSL
        }
    }
}
