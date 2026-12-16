Shader "Ascension/Survey"
{
    Properties
    {
        _FogMap ("Discovery", 2D) = "white" {}
        _Land ("Basin", 2D) = "white" {}
        _SoilToggle ("Fertility", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_FogMap); SAMPLER(sampler_FogMap);
            TEXTURE2D(_Land); SAMPLER(sampler_Land);
            CBUFFER_START(UnityPerMaterial)
                float _SoilToggle;
                float _Crownmere;
                float4 _Scout;
            CBUFFER_END
            struct App { float4 p : POSITION; float4 c : COLOR; float2 anchor : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Out { float4 p : SV_POSITION; float4 c : COLOR; float2 xz : TEXCOORD0; float2 anchor : TEXCOORD1; };
            Out vert(App a)
            {
                UNITY_SETUP_INSTANCE_ID(a);
                Out o;
                float3 world = TransformObjectToWorld(a.p.xyz);
                // Orthographic depth bias keeps the small scout and its ring legible
                // when a nearby tree or cliff lies between the camera and the path.
                float3 view = TransformWorldToView(world);
                if (a.anchor.x < -1.5) view.z += 6.;
                o.p = mul(UNITY_MATRIX_P, float4(view,1.));
                o.xz = world.xz;
                o.c = a.c;
                o.anchor = a.anchor;
                return o;
            }
            float hash21(float2 p)
            {
                float3 h = frac(p.xyx * float3(.1031,.1030,.0973));
                h += dot(h,h.yzx+33.33);
                return frac((h.x+h.y)*h.z);
            }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f*f*(3.-2.*f);
                return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),
                            lerp(hash21(i+float2(0,1)),hash21(i+1.),f.x),f.y);
            }
            float3 ground(float2 p, float shade, float contact)
            {
                float grain = noise(p*float2(1.45,2.8));
                float patch = noise(p*.33);
                float2 uv = (p+.5)/161.;
                float4 land = SAMPLE_TEXTURE2D(_Land,sampler_Land,uv);
                float bank = land.b + .094*(patch-.5) + .042*(grain-.5);
                float tone = .40*patch+.40*noise(p*.11)+.20*grain-.5;
                float3 grass = lerp(float3(.80,.70,.37),float3(.663,.71,.36),smoothstep(.16,.48,land.g));
                grass = lerp(grass,float3(.515,.632,.292),smoothstep(.49,.96,land.g));
                grass = (grass+tone*float3(.145,.133,.061))*shade;
                if(_Crownmere>.5)
                {
                    float meadow=smoothstep(.15,.89,land.g*.5+patch*.22+.28*noise(p*.14));
                    grass=lerp(float3(.81,.73,.39),float3(.48,.62,.24),meadow)*shade;
                    grass+=.17*tone+.028*(noise(p*5.)-.5);
                    grass+=.041*(noise(floor(p*3.)*.17)-.5);
                    float2 delta=abs(p-80.);
                    float bend=2.45*(1.-smoothstep(2.,11.,delta.x))+.28*sin(1.13*delta.x);
                    float path=(1.-smoothstep(.19,.47,abs(p.y-80.+bend)+tone*.4))*(1.-smoothstep(13.,15.,delta.x));
                    float plaza=1.-smoothstep(1.52,2.36,length(delta)+tone*.4);
                    grass=lerp(grass,float3(.76,.625,.39)+tone*.17,max(.84*path,plaza));
                    bank+=.062*(noise(p*1.1)-.5);
                }
                float3 fertile = lerp(float3(.72,.34,.16),float3(.94,.78,.32),smoothstep(.2,.67,land.g));
                fertile = lerp(fertile,float3(.10,.79,.47),smoothstep(.65,.72,land.g));
                grass = lerp(grass,fertile*(shade+tone*.17),_SoilToggle);
                float3 sand = lerp(float3(.70,.50,.29),float3(.90,.77,.49),smoothstep(.32,.65,bank)) + tone*.10;
                grass = lerp(sand,grass,smoothstep(.602,.68,bank));
                float3 water = lerp(float3(.19,.449,.49),float3(.25,.58,.60),saturate(land.r*1.4 + tone*.64));
                water += float3(.13,.16,.13)*smoothstep(.12,.42,bank);
                float2 wave = float2(p.x+p.y*.24,p.y+.08*sin(p.x*3.2));
                float speed = _Time.y*.20;
                float ripple = noise(wave*float2(1.05,9.)+float2(speed,-speed));
                float light = smoothstep(.79,.90,ripple)*smoothstep(.51,.73,patch);
                water += .34*light*saturate(1.-length(fwidth(p))*4.);
                if(_Crownmere>.5)
                {
                    water=lerp(float3(.16,.452,.50),float3(.26,.62,.61),saturate(.75*land.r+bank+.35*tone));
                    float2 bridge=abs(p-80.);
                    float shadeBridge=(1.-smoothstep(1.55,2.22,bridge.y))*(1.-smoothstep(23.,25.,bridge.x));
                    water*=1.-.37*shadeBridge;
                    water+=.37*light*saturate(1.-length(fwidth(p))*4.);
                    float surf=bank+.033*sin(28.*bank+_Time.y*1.3+patch*7.)+.023*(ripple-.5);
                    water+=float3(.48,.37,.27)*smoothstep(.24,.38,surf);
                }
                else water += .21*smoothstep(.32,.385,bank);
                if(_Crownmere>.5)
                {
                    float known=SAMPLE_TEXTURE2D_LOD(_FogMap,sampler_FogMap,float2(.5,.5),0).r;
                    float2 keep=abs(p-float2(80.39,79.63))/float2(2.73,2.1);
                    grass*=1.- .32*smoothstep(.1,.55,known)*(1.-smoothstep(.78,1.21,length(keep*.83)+.09*noise(p*1.6)));
                }
                float2 offset=(p-_Scout.xy)/_Scout.z;
                float shadow=1.-smoothstep(.17,.71,length((offset-float2(.09,-.05))*float2(.92,1.3)));
                return lerp(water,grass,smoothstep(.399,.44,bank)) * (1.-land.a*.54)*(1.-.38*shadow)*(1.-.47*contact);
            }
            half4 frag(Out i) : SV_Target
            {
                float2 center = (i.xz+.5)/161.;
                float3 fog = SAMPLE_TEXTURE2D(_FogMap,sampler_FogMap,center).rgb;
                float f = fog.r;
                if(_Crownmere>.5 && f>0.)
                {
                    // Feather only inwards. Sites still use the exact discovery texel below.
                    float2 dx=float2(.93/161.,0.);
                    float avg=.25*(SAMPLE_TEXTURE2D_LOD(_FogMap,sampler_FogMap,center+dx,0).r+
                        SAMPLE_TEXTURE2D_LOD(_FogMap,sampler_FogMap,center-dx,0).r+
                        SAMPLE_TEXTURE2D_LOD(_FogMap,sampler_FogMap,center+dx.yx,0).r+
                        SAMPLE_TEXTURE2D_LOD(_FogMap,sampler_FogMap,center-dx.yx,0).r);
                    f=min(f,avg*avg);
                }
                float3 color = i.c.rgb;
                if (i.c.a < .1) color = ground(i.xz,i.c.r,fog.b);
                if (i.anchor.x >= 0.)
                {
                    // A hidden site's entire model must stay hidden, even at the sight edge.
                    f = SAMPLE_TEXTURE2D_LOD(_FogMap,sampler_FogMap,(i.anchor+.5)/161.,0).r;
                    clip(f-.1);
                }
                if (i.anchor.x < -1.5) f = 1.;
                float3 dark = float3(.069,.122,.167);
                float3 memory = lerp(dark,color*.72+float3(.015,.026,.043),smoothstep(0.,.55,f));
                color = lerp(memory,color,smoothstep(.56,.97,f));
                #ifndef UNITY_COLORSPACE_GAMMA
                    color = SRGBToLinear(color);
                #endif
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
