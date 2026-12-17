Shader "Ascension/Workshop shadow"
{
    Properties
    {
        _Heights ("Crownmere heights", 2D) = "black" {}
        _Known ("Survey visibility", 2D) = "white" {}
        _Grid ("Tile count", Float) = 161
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-88" "RenderType"="Transparent" }
        Pass
        {
            // Apply a single wash to the union of projected triangles. The field
            // camera clears the stencil with the depth buffer each frame.
            Stencil { Ref 2 ReadMask 2 WriteMask 2 Comp NotEqual Pass Replace }
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.5
            #pragma multi_compile_instancing
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Heights); SAMPLER(sampler_Heights);
            TEXTURE2D(_Known); SAMPLER(sampler_Known);
            CBUFFER_START(UnityPerMaterial)
                float _Grid;
            CBUFFER_END
            struct Input { float4 p:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Output { float4 p:SV_POSITION; float2 uv:TEXCOORD0; };
            Output vert(Input v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Output o;
                float3 world=TransformObjectToWorld(v.p.xyz);
                float2 uv=(world.xz+.5)/_Grid;
                float y=SAMPLE_TEXTURE2D_LOD(_Heights,sampler_Heights,uv,0).r;
                world.xz+=max(0,world.y-y)*float2(.55,.419);
                o.uv=(world.xz+.5)/_Grid;
                world.y=SAMPLE_TEXTURE2D_LOD(_Heights,sampler_Heights,o.uv,0).r+.015;
                o.p=TransformWorldToHClip(world);
                return o;
            }
            half4 frag(Output i):SV_Target
            {
                // Never reveal a hidden resource or the shape of the fog boundary.
                float f=SAMPLE_TEXTURE2D_LOD(_Known,sampler_Known,i.uv,0).r;
                clip(f-.99);
                return half4(.021,.028,.061,.32*(1.-smoothstep(21.,33.,unity_OrthoParams.y)));
            }
            ENDHLSL
        }
    }
}
