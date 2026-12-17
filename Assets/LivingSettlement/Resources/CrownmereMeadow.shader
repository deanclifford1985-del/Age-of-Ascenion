Shader "Ascension/Crownmere meadow"
{
    Properties
    {
        _Known ("Visibility",2D)="black"{}
        _Land ("Basin",2D)="black"{}
        _Turf ("Short grass",2D)="white"{}
        _Earth ("Packed yard",2D)="white"{}
        _Wear ("Footprints",2D)="black"{}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-260" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            ZTest LEqual
            Offset -1,-1
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Known); SAMPLER(sampler_Known);
            TEXTURE2D(_Land); SAMPLER(sampler_Land);
            TEXTURE2D(_Wear); SAMPLER(sampler_Wear);
            TEXTURE2D(_Turf); SAMPLER(sampler_Turf);
            TEXTURE2D(_Earth); SAMPLER(sampler_Earth);
            struct Input { float4 p:POSITION; float4 color:COLOR; };
            struct Output {float4 p:SV_POSITION;float2 pos:TEXCOORD0;float shade:TEXCOORD1;};
            Output vert(Input v)
            {
                Output o;
                float3 p=TransformObjectToWorld(v.p.xyz);
                o.p=TransformWorldToHClip(p);
                o.pos=p.xz;
                o.shade=v.color.r;
                return o;
            }
            float hash(float2 p)
            {
                float3 h=frac(p.xyx*float3(.1031,.1030,.0973));
                h+=dot(h,h.yzx+33.33);
                return frac((h.x+h.y)*h.z);
            }
            float noise(float2 p)
            {
                float2 i=floor(p),f=frac(p);
                f=f*f*(3.-2.*f);
                return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),
                    lerp(hash(i+float2(0,1)),hash(i+1.),f.x),f.y);
            }
            half4 frag(Output i):SV_Target
            {
                float2 p=i.pos;
                float2 uv=(p+.5)/161.;
                float4 map=SAMPLE_TEXTURE2D(_Land,sampler_Land,uv);
                float4 fog=SAMPLE_TEXTURE2D(_Known,sampler_Known,uv);
                // The original renderer still owns all shroud, memory and shores.
                clip(fog.r-.992);
                clip(map.b-.77);
                float closeView=1.-smoothstep(30.,54.,unity_OrthoParams.y);
                float coverage=smoothstep(.78,.96,map.b)*closeView;
                float2 delta=float2(1./161.,0);
                float margin=SAMPLE_TEXTURE2D(_Known,sampler_Known,uv+delta).r*
                     SAMPLE_TEXTURE2D(_Known,sampler_Known,uv-delta).r*
                     SAMPLE_TEXTURE2D(_Known,sampler_Known,uv+delta.yx).r*
                     SAMPLE_TEXTURE2D(_Known,sampler_Known,uv-delta.yx).r;
                coverage*=smoothstep(0.,.91,margin);
                float patch=noise(p*.48);
                float fine=noise(p*4.7);
                float t=noise(p*1.94);
                float lush=smoothstep(.11,.97,.46*map.g+.37*patch+.17*noise(p*.127));
                float2 st=p*.171+float2(.16*t,.13*patch)*.17;
                float3 g=SAMPLE_TEXTURE2D(_Turf,sampler_Turf,st).rgb;
                float3 other=SAMPLE_TEXTURE2D(_Turf,sampler_Turf,float2(p.y,-p.x)*.121+.21).rgb;
                float2 edges=abs(frac(st)-.5);
                g=lerp(g,other,max(.29*patch,smoothstep(.437,.497,max(edges.x,edges.y))));
                float v=dot(g,float3(.267,.655,.078));
                float3 grass=lerp(g,v.xxx,.26)*lerp(float3(1.50,1.09,.86),float3(.73,.91,1.18),lush);
                grass*=.89+.19*t+.07*fine;
                float2 dirtUV=mul(float2x2(.93,.37,-.37,.93),p)*.206;
                float3 earth=SAMPLE_TEXTURE2D(_Earth,sampler_Earth,dirtUV).rgb;
                earth=lerp(earth,dot(earth,float3(.24,.68,.08)).xxx,.18)*float3(.92,1.132,1.08);
                float wear=SAMPLE_TEXTURE2D(_Wear,sampler_Wear,uv).r;
                wear+=.28*(fine-.5)+.34*(t-.5)+.12*(noise(16*p)-.5);
                float dry=smoothstep(.13,.76,wear);
                float3 surface=lerp(grass,earth*(.77+.214*patch+.132*t),dry);
                surface*=i.shade*(1.-.54*map.a)*(1.-.52*fog.b);
                // Retain original bridge approaches and plaza in central Crownmere.
                coverage*=smoothstep(1.85,4.,length((p-80.)*float2(.173,.67)));
                return half4(surface,coverage*lerp(.76,.965,dry));
            }
            ENDHLSL
        }
    }
}
