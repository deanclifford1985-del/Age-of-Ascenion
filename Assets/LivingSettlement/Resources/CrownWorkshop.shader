Shader "Ascension/Workshop"
{
    Properties
    {
        _BaseMap ("Paint", 2D) = "white" {}
        _NormalMap ("Relief", 2D) = "bump" {}
        _Surface ("Occlusion Roughness Metal", 2D) = "white" {}
        _Profile ("Outfit, rank, variant, trim", Vector) = (0,1,0,0)
        _Founder ("Founding household", Float) = 0
        _Hair ("Hair", Color) = (1,1,1,1)
        _Skin ("Skin", Color) = (1,1,1,1)
        _Paint ("Sculpted accessories", Float) = 0
        _DepthLift ("Canopy clearance", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Cull Back
            HLSLPROGRAM
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NormalMap); SAMPLER(sampler_NormalMap);
            TEXTURE2D(_Surface); SAMPLER(sampler_Surface);
            CBUFFER_START(UnityPerMaterial)
                float4 _Profile, _Hair, _Skin;
                float _Paint, _DepthLift, _Founder;
            CBUFFER_END
            struct In
            {
                float4 pos : POSITION;
                float3 n : NORMAL;
                float4 t : TANGENT;
                float2 uv : TEXCOORD0;
                float3 rest : TEXCOORD1;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Out
            {
                float4 pos : SV_POSITION;
                float3 n : TEXCOORD0;
                float4 t : TEXCOORD1;
                float2 uv : TEXCOORD2;
                float3 rest : TEXCOORD3;
                float4 color : COLOR;
            };
            Out vert(In v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Out o;
                float3 vpos=TransformWorldToView(TransformObjectToWorld(v.pos.xyz));
                // Preserve contact and occlusion at the inspection zoom. At tactical
                // distance keep the historical canopy clearance for the small units.
                vpos.z+=_DepthLift*lerp(.009,1,smoothstep(7.,31.,unity_OrthoParams.y));
                o.pos=mul(UNITY_MATRIX_P,float4(vpos,1));
                o.n=TransformObjectToWorldNormal(v.n);
                o.t=float4(TransformObjectToWorldDir(v.t.xyz,false),v.t.w*GetOddNegativeScale());
                o.uv=v.uv; o.rest=v.rest; o.color=v.color;
                return o;
            }
            float3 dyes(float3 c, float3 p)
            {
                float y=p.y, x=abs(p.x);
                float blue=smoothstep(.016,.083,c.b-max(c.g,c.r));
                float linen=smoothstep(.3,.63,c.g)*smoothstep(.22,.58,c.b)*step(c.g,c.r+.08);
                float wheat=smoothstep(.025,.13,c.r-c.g)*smoothstep(.075,.3,c.g)*(1-linen);
                float face=smoothstep(.792,.838,y)*(1-blue);
                float hair=(1-smoothstep(.095,.25,c.g)) * smoothstep(.004,.052,c.r-c.b) * face;
                float arm=step(.395,y)*step(y,.665)*smoothstep(.129,.197,x);
                c*=lerp(1,_Skin.rgb,wheat*max(face,arm));
                c*=lerp(1,_Hair.rgb,hair);
                float cut=_Profile.x, rank=_Profile.y;
                float3 royal=float3(.032,.145,.78), cream=float3(1.55,1.28,.87), teal=float3(.083,.314,.278);
                float3 leather=float3(.58,.182,.056);
                float bodice=step(.29,y)*step(y,.81)*step(x,.122);
                float vest=step(.47,y)*step(y,.765)*step(x,.125);
                float trim=step(.02,abs(y-.585));
                if (cut==1) // unassigned, hood and overskirt
                    c=lerp(c,cream*(c.b*.9+.18),blue);
                if (cut==2)
                {
                    float2 check=sin(p.xy*float2(112,118));
                    float dyer=step(0,check.x)*.5+step(0,check.y)*.5;
                    float3 plaid=lerp(royal,cream,dyer)*(.21+c.b*.6);
                    c=lerp(c,plaid,step(.593,y)*step(y,.772)*max(linen,blue));
                    c=lerp(c,royal*(.56+c.b*.38),linen*step(y,.47));
                }
                if (cut==3) c=lerp(c,leather*(c.b+.37),max(linen,blue)*bodice*step(y,.743));
                if (cut==4) c=lerp(c,teal*(c.b+.31),max(blue,linen*step(y,.45)));
                if (cut==5)
                {
                    // Keep dyed linen in the shaded folds. A brightness key
                    // alone leaves isolated blue flecks next to every buckle.
                    float thread=smoothstep(.084,.178,c.b/(.007+c.r))*smoothstep(.012,.064,c.b);
                    float bib=step(x,.106-.039*smoothstep(.69,.757,y))*step(.392,y)*step(y,.751-.028*max(0.,1.-x*25.));
                    float edge=1.-smoothstep(.002,.005,abs(x-.094+.039*smoothstep(.69,.757,y)));
                    float3 weave=lerp(royal,float3(1.24,.754,.205),edge)*(.096+c.g*1.12);
                    c=lerp(c,weave,bib*thread);
                }
                if (cut==7)c=lerp(c,float3(.29,.39,.57)*(.51+c.b),step(.522,y)*step(y,.78)*max(blue,linen));
                if (cut==8)
                {
                    float hood=max(blue,smoothstep(.006,.057,c.g-c.r));
                    c=lerp(c,royal*(.24+1.5*max(c.b,c.g)),hood);
                    c=lerp(c,cream*(c.b+.134),linen*step(y,.42));
                }
                if (cut>=9)
                {
                    float value=max(max(c.r,c.g),c.b);
                    float3 indigo=float3(.046,.12,.52);
                    float3 violet=float3(.366,.04,.445);
                    float3 moss=float3(.226,.354,.042);
                    float purple=smoothstep(.007,.057,min(c.r,c.b)-c.g);
                    float green=smoothstep(.018,.07,c.g-c.b)*smoothstep(.012,.084,c.g-c.r*.81);
                    if(cut==9||cut==11)
                    {
                        float cloth=smoothstep(.052,.164,c.b)*smoothstep(.34,.46,y)*step(y,.765);
                        float zone=step(x,.111+max(0,.5-y)*.136);
                        c=lerp(c,indigo*(.34+.94*value),zone*cloth);
                        if(cut==11)c=lerp(c,cream*(.23+value*.56),max(linen,blue)*step(.124,x)*step(.588,y)*step(y,.77));
                    }

                    if(cut==10)c=lerp(c,rank==1?moss*(.7+value):violet*(.35+value),purple*step(y,.795));
                    if(cut==12||cut==14)
                    {
                        float2 squares=sin(p.xy*float2(123,146));
                        float thread=.5*step(0,squares.x)+.5*step(0,squares.y);
                        float3 fabric=cut==12?lerp(violet,cream,thread)*.69:moss;
                        c=lerp(c,fabric*(value+.31),linen*step(.582,y)*step(y,.746)*step(.122,x));
                        c=lerp(c,rank==1?moss*(.44+value):violet*(.47+value),purple*step(y,.81));
                    }
                    if(cut==13)c=lerp(c,rank==1?moss*(value+.45):violet*(.33+value),max(purple,blue));
                    if(_Profile.w>0 && rank>2)c=lerp(c,violet*(value+.2),green*bodice);
                }
                if (rank>1 && _Profile.z>0)
                {
                    float coat=max(blue*step(.30,y),max(blue,linen)*bodice*trim);
                    if (cut==5 || (_Profile.z==1&&cut==0))coat=blue*step(.30,y);
                    if (_Profile.z==3) coat=max(coat,smoothstep(.002,.028,c.g-c.r)*smoothstep(.62,.69,y));
                    if (_Profile.z==2) coat=max(coat,vest*step(.627,y)*step(.04,c.r-c.g));
                    float luminance=max(max(c.r,c.g),c.b);
                    float3 thread=rank==3 && _Profile.z==1 ? cream*.86 : royal;
                    c=lerp(c,thread*(.25+luminance),coat);
                }
                // Dye in bind space, so the folds, trim and weave follow the cloth.
                // The same personal headscarf remains recognisable across assignments.
                if (_Founder>0)
                {
                    float edge=step(.8,y);
                    float cloth=blue;
                    if (_Founder==1 || _Founder==3)
                    {
                        float3 accent=_Founder==1?float3(.029,.13,.43):float3(1.18,1.03,.86);
                        float3 lace=_Founder==1?float3(1.15,.71,.18):float3(.042,.17,.63);
                        float border=1.-smoothstep(.003,.009,abs(p.z-.047-.044*(y-.8)));
                        float3 scarf=lerp(accent,lace,border)*(.26+.94*c.b);
                        c=lerp(c,scarf,cloth*smoothstep(.766,.806,y));
                        if(cut==2)
                        {
                            float skirt=step(.198,y)*step(y,.536);
                            c=lerp(c,float3(.246,.094,.042)*(.42+c.b),skirt*max(blue,linen));
                            float weave=sin(p.x*126)*sin(y*152);
                            float3 apron=lerp(float3(.103,.165,.293),float3(.42,.61,.96),.46+.43*weave);
                            c=lerp(c,apron,skirt*linen*step(abs(p.x),.112));
                        }
                        if(cut==3)c=lerp(c,float3(.53,.182,.07)*(.3+c.b),step(.17,y)*step(y,.48)*blue);
                        if(_Founder==3 && cut==1)c=lerp(c,royal*(.18+c.b*.94),blue*step(y,.371));
                    }
                    else
                    {
                        float3 cap=_Founder==2?float3(.088,.235,.665):_Founder==4?float3(.392,.15,.062):float3(.54,.69,.78);
                        float above=smoothstep(.905,.922,y);
                        float ribbon=1.-smoothstep(.002,.007,abs(y-.934-p.x*.1));
                        float3 newHue=lerp(cap,_Founder==5?royal:float3(1.13,.818,.285),ribbon);
                        float weave=lerp(.3+.72*c.b,.14+c.g*.97,linen);
                        float headcloth=max(smoothstep(.941,.954,y),smoothstep(.137,.229,c.b/(.013+c.r)));
                        if(_Profile.z!=3&&cut!=8)c=lerp(c,newHue*weave,max(blue,headcloth)*above);
                    }
                }
                return c;
            }
            half4 frag(Out i) : SV_Target
            {
                float3 n=normalize(i.n);
                float3 color;
                float ao=1, metal=0, rough=.78, glow=0;
                [branch] if (_Paint<.5)
                {
                    float3 tn=UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap,sampler_NormalMap,i.uv),.56);
                    float3 T=i.t.xyz-n*dot(i.t.xyz,n);
                    T*=rsqrt(max(dot(T,T),.00001));
                    n=normalize(tn.x*T+tn.y*cross(n,T)*i.t.w+tn.z*n);
                    float3 orm=SAMPLE_TEXTURE2D(_Surface,sampler_Surface,i.uv).rgb;
                    ao=.56+.44*orm.r;
                    metal=orm.b;
                    rough=orm.g;
                    color=dyes(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb,i.rest);
                    if (_Profile.w>=2)
                    {
                        // Cooler violet in the shaded blossom clusters, with
                        // pink highlights and the bark left warm underneath.
                        float petal=smoothstep(.048,.21,min(color.r,color.b)-color.g)*smoothstep(.607,.751,i.rest.y);
                        color*=lerp(1.,float3(.61,.79,1.026),petal);
                        // Preserve the luminous eyes as the atlas mipmaps soften.
                        // Bind coordinates follow the three sculpted faces through
                        // skinning, unlike a light fixed to the world or camera.
                        bool elder=_Profile.w>2;
                        bool ancient=elder&&_Profile.y==4;
                        float3 eye=ancient?float3(.023,.753,.147):elder?
                            float3(.025,.66,.177):float3(.024,.71,.122);
                        float3 delta=float3(abs(i.rest.x),i.rest.yz)-eye;
                        float lid=length(float2(delta.x/.0155,(delta.y-delta.x*.46)/.0059));
                        float socket=1.-smoothstep(.009,.016,abs(delta.z+.52*delta.x));
                        color*=1.-.55*socket*(1.-smoothstep(1.23,1.73,lid));
                        color=lerp(color,float3(.009,.93,.831),socket*(1.-smoothstep(.65,1.07,lid)));
                    }
                    if (_Profile.w>0) glow=smoothstep(.25,.62,min(color.b,color.g)-color.r)*.58;
                }
                else
                {
                    color=SRGBToLinear(i.color.rgb);
                    metal=i.uv.x;
                    rough=lerp(.77,.32,metal);
                    glow=i.uv.y;
                    ao=i.color.a;
                }
                float3 v=normalize(UNITY_MATRIX_V[2].xyz);
                float3 key=normalize(float3(-.48,.79,-.36));
                float3 side=normalize(float3(.7,.32,.68));
                float top=saturate(.5+.5*n.y);
                float diff=smoothstep(-.48,.88,dot(n,key));
                float rim=pow(1-saturate(dot(n,v)),3.0)*smoothstep(-.2,.78,dot(n,side));
                float shine=pow(saturate(dot(n,normalize(v+key))),lerp(96,9,rough))*(.022+.66*metal);
                float3 sky=lerp(float3(.33,.29,.32),float3(.56,.633,.76),top);
                float3 lit=color*ao*(sky+diff*float3(.75,.65,.49)+.22*saturate(dot(n,v)));
                lit+=shine*lerp(float3(1,.95,.88),color+.13,metal)+rim*(.08+.16*metal+.21*color);
                if(_Paint>.5)
                {
                    // Brush a darker cool bounce below the rim and reflect a soft
                    // horizon in polished brass and steel. Preserve painted metal
                    // values under the elevated and low-angle gallery cameras.
                    float3 r=reflect(-v,n);
                    float skyLight=smoothstep(-.35,.44,r.y);
                    float surfaceBand=1.-smoothstep(.02,.27,abs(r.y-.17));
                    lit*=lerp(float3(.78,.73,.78),float3(1.04,1.,.94),smoothstep(-.10,.8,dot(n,key)));
                    lit=lerp(lit,lit*(.61+.47*skyLight)+.27*surfaceBand*(.18+color),metal);
                }
                return half4(lit+glow*color,1);
            }
            ENDHLSL
        }
    }
}
