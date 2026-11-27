// LK-02 — Disolución por ruido con borde de luz sobre sprite (D-010: HLSL para URP; spec docs/specs/LK-02_Dissolve2D.md).
// Base: SH_Glow2D (LK-03): mismos pases y mismo color de sprite. Sin keywords para los parámetros
// (.claude/rules/shaders.md): el Enum viaja como Float por MaterialPropertyBlock (D-001).
// Termina en lerp(sprite, conEfecto, _EffectEnabled) (D-005).
Shader "LumiKit/2D/Dissolve"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}

        _DissolveAmount ("Dissolve Amount", Range(0, 1)) = 0.4
        // Lumi Cyan #00E5D4 (GDD línea 411). Sin [HDR]: el widget de color va de 0 a 1; el brillo
        // lo da _EdgeIntensity.
        _EdgeColor ("Edge Color", Color) = (0, 0.898, 0.831, 1)
        _EdgeWidth ("Edge Width", Range(0, 0.2)) = 0.05
        _EdgeIntensity ("Edge Intensity", Range(0, 2)) = 1.5
        [Enum(Manual,0,Cycle,1)] _DissolveMode ("Dissolve Mode", Float) = 0
        _EffectEnabled ("Effect Enabled", Float) = 1

        // Fija en MAT_Dissolve2D_Default (TEX_NoisePerlin_512, la escribe DissolveAssetBuilder): nunca un
        // widget. "gray" sin material: n = 0,5 en todo el sprite.
        [NoScaleOffset] _NoiseTexture ("Noise Texture", 2D) = "gray" {}

        // Legado de Sprite-Unlit-Default, por el mismo motivo: fallback al shader de sprite clásico.
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] PixelSnap ("Pixel snap", Float) = 0
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _AlphaTex ("External Alpha", 2D) = "white" {}
        [HideInInspector] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" }

        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        // Código común a los dos pases: así el CBUFFER tiene el mismo orden en ambos (SRP Batcher).
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

        // Modo Ciclo: segundos de una ida y vuelta completa (de 0 a 1 y de vuelta a 0).
        #define CYCLE_SECONDS 4.0
        // Suelo de las divisiones: sin NaN con fwidth = 0 (zonas planas) ni con _EdgeWidth = 0.
        #define MIN_DIVISOR 1e-4

        struct Attributes
        {
            float3 positionOS   : POSITION;
            float4 color        : COLOR;
            float2 uv           : TEXCOORD0;
            UNITY_SKINNED_VERTEX_INPUTS
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings
        {
            float4  positionCS  : SV_POSITION;
            half4   color       : COLOR;
            float2  uv          : TEXCOORD0;
            UNITY_VERTEX_OUTPUT_STEREO
        };

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        // Sampler propio: el del sprite lleva su Clamp, y el ruido es Repeat.
        TEXTURE2D(_NoiseTexture);
        SAMPLER(sampler_NoiseTexture);

        // Sin #ifdef dentro: el SRP Batcher no admite layouts distintos.
        CBUFFER_START(UnityPerMaterial)
            half4 _Color;
            half4 _EdgeColor;
            float _DissolveAmount;
            float _EdgeWidth;
            float _EdgeIntensity;
            float _DissolveMode;
            float _EffectEnabled;
        CBUFFER_END

        Varyings DissolveVertex(Attributes v)
        {
            Varyings o = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            UNITY_SKINNED_VERTEX_COMPUTE(v);

            SetUpSpriteInstanceProperties();
            v.positionOS = UnityFlipSprite(v.positionOS, unity_SpriteProps.xy);
            o.positionCS = TransformObjectToHClip(v.positionOS);
            o.uv = v.uv;
            o.color = v.color * _Color * unity_SpriteColor;
            return o;
        }

        // Manual: la del slider. Ciclo: oscila sola entre 0 y 1 con el tiempo y el slider no manda.
        float DissolveAmount()
        {
            float cycle = 0.5 - 0.5 * cos(TWO_PI * _Time.y / CYCLE_SECONDS);
            return _DissolveMode > 0.5 ? cycle : _DissolveAmount;
        }

        half4 DissolveFragment(Varyings i) : SV_Target
        {
            half4 sprite = i.color * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);

            // Canal G: con compresión BC1 es el de 6 bits (R y B, 5). El ruido es gris: R = G = B.
            float noise = SAMPLE_TEXTURE2D(_NoiseTexture, sampler_NoiseTexture, i.uv).g;
            // Un píxel de ruido en pantalla: el corte se suaviza en ese ancho y no sale dentado.
            float aa = max(fwidth(noise), MIN_DIVISOR);
            float edgeWidth = _EdgeWidth;

            // Corte en el ruido. A 0 queda por debajo de todo el ruido, borde incluido: no quita nada.
            // A 1 queda en 1: lo quita todo, también el borde.
            float cutoff = lerp(-(edgeWidth + aa), 1.0, DissolveAmount());
            float aboveCut = noise - cutoff;

            float visible = saturate(aboveCut / aa);
            // 1 en la línea del corte y 0 a edgeWidth de ella, hacia dentro de lo que queda.
            float edge = 1.0 - saturate(aboveCut / max(edgeWidth, MIN_DIVISOR));

            // Borde emisivo: luz que se suma al sprite. Intensidad 0, sin borde. Sin bloom en la demo
            // (LK-03): lo que pase de 1 se recorta.
            float3 emission = _EdgeColor.rgb * (_EdgeIntensity * edge * _EdgeColor.a);
            half4 dissolved = half4(sprite.rgb + emission, sprite.a * visible);

            return lerp(sprite, dissolved, _EffectEnabled);
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex DissolveVertex
            #pragma fragment DissolveFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ SKINNED_SPRITE
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" "Queue" = "Transparent" "RenderType" = "Transparent" }

            HLSLPROGRAM
            #pragma vertex DissolveVertex
            #pragma fragment DissolveFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ SKINNED_SPRITE
            ENDHLSL
        }
    }
}
