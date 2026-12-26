Shader "Lantern/WorldGround"
{
    Properties
    {
        _Cells ("Day, lamp, depth", 2D) = "black" {}
        _Area ("Corner and inverse size", Vector) = (0,0,1,1)
        _Day ("Day", Vector) = (1,1,1,1)
        _Lamp ("Lamp", Vector) = (1,1,1,1)
        _Dark ("Dark", Vector) = (1,1,1,1)
        _Brown ("Dark on brown", Vector) = (1,1,1,1)
        _Ink ("Deep ink", Vector) = (0,0,0,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Draw
            #pragma fragment Show
            #pragma multi_compile_local _ OWN_LIGHT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Cells);
            SAMPLER(sampler_Cells);
            CBUFFER_START(UnityPerMaterial)
                float4 _Area, _Day, _Lamp, _Dark, _Brown, _Ink;
            CBUFFER_END

            struct Vertex
            {
                float3 positionOS : POSITION;
                float4 colour : COLOR;
                float2 light : TEXCOORD0;
                float2 ground : TEXCOORD1;
            };

            struct Pixel
            {
                float4 positionCS : SV_POSITION;
                float4 colour : COLOR;
                float2 uv : TEXCOORD0;
                float3 settings : TEXCOORD1;
            };

            Pixel Draw(Vertex v)
            {
                Pixel o;
                float3 place = TransformObjectToWorld(v.positionOS);
                o.positionCS = TransformWorldToHClip(place);
                o.colour = v.colour;
                o.uv = (place.xy - _Area.xy) * _Area.zw;
                o.settings = float3(v.light, v.ground.x);
                return o;
            }

            float4 Show(Pixel p) : SV_Target
            {
                #if defined(OWN_LIGHT)
                    return p.colour;
                #else
                    // Brightness.Of, in linear light. The two green weights must stay in full precision.
                    float3 cell = SAMPLE_TEXTURE2D(_Cells, sampler_Cells, p.uv).rgb;
                    float3 dark = lerp(_Dark.rgb, _Brown.rgb, p.settings.y);
                    float3 day = lerp(dark, p.settings.x * _Day.rgb, cell.r * cell.r);
                    float3 lamp = lerp(dark, p.settings.x * _Lamp.rgb, cell.g * cell.g);
                    float2 weight = float2(day.g, lamp.g);
                    weight *= weight;
                    weight *= weight;
                    float3 amount = lerp(day, lamp, weight.y / (weight.x + weight.y));
                    float3 lit = saturate(p.colour.rgb * amount);
                    return float4(lerp(lit, _Ink.rgb, cell.b * p.settings.z), p.colour.a);
                #endif
            }
            ENDHLSL
        }
    }
}
