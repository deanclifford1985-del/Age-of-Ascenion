Shader "Ascension/Workshop ground"
{
    Properties
    {
        _Contact ("Contact shadow",Float)=0
        _Course ("Stride study",Vector)=(0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-20" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input { float4 p:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Output { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; };
            CBUFFER_START(UnityPerMaterial)
                float _Contact;
                float4 _Course;
            CBUFFER_END
            Output vert(Input v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Output o; o.uv=v.uv;
                o.world=TransformObjectToWorld(v.p.xyz);
                float3 view=TransformWorldToView(o.world);
                view.z+=_Contact*.06;
                o.p=mul(UNITY_MATRIX_P,float4(view,1));
                return o;
            }
            half4 frag(Output i):SV_Target
            {
                if(_Contact>.5)
                {
                    float2 u=i.uv*2.-1.;
                    float v=length(u*float2(1,1.33));
                    float sole=1.-smoothstep(.16,.76,v);
                    float wash=1.-smoothstep(.06,.95,length((u+float2(-.09,.02))*float2(.84,.96)));
                    return half4(.009,.014,.023,.48*sole+.28*wash);
                }
                float2 uv=GetNormalizedScreenSpaceUV(i.p)*2.-1.;
                float3 c=lerp(float3(.026,.049,.075),float3(.154,.227,.278),exp(-dot(uv,uv)*1.28));
                c+=.012*sin(i.world.z*.57);
                // Stationary painted markers give a world-space reference
                // while the study camera follows a rider along the X axis.
                if(_Course.x>.5)
                {
                    float z=abs(i.world.z-_Course.y);
                    float band=abs(z-.81);
                    float width=max(.005,fwidth(z));
                    float rail=1.-smoothstep(.009,.009+width,band);
                    float tick=abs(frac(i.world.x+.5)-.5);
                    float peg=(1.-smoothstep(.011,.011+fwidth(i.world.x),tick))*
                        (1.-smoothstep(.099,.099+width,band));
                    c=lerp(c,float3(.74,.52,.24),max(rail*.34,peg*.65));
                }
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
