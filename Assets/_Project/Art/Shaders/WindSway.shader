// Wind sway for scenery sprites (trees, bamboo, areca, banana, grass, reeds, stubble, flags, torn cloth).
// The top of the sprite moves, the root stays still. Needs the sprite pivot at Bottom Center
// (project rule for scenery) so object-space Y = height above the root.
// Wind strength/time come from WindController (globals _HacHoWindStrength, _HacHoWindTime); without one
// in the scene the sprite still sways gently at _MinStrength, so it also moves in the Scene view.
// Batching is disabled so each sprite keeps its own object space: about 30 swaying sprites per screen
// is cheap even on WebGL. Use one material per kind of plant (tree, grass, flag) to set heights.
Shader "HacHo/WindSway"
{
    Properties
    {
        [MainTexture] [NoScaleOffset] _MainTex ("Sprite Texture", 2D) = "white" {}
        _MaxOffset ("Max sway at the top (units)", Float) = 0.25
        _SwayHeight ("Height that gets full sway (units)", Float) = 4
        _Curve ("Bend curve (1 = straight, 2+ = only the top moves)", Range(0.5, 4)) = 1.6
        _Speed ("Sway speed", Float) = 1.8
        _PhaseScale ("Phase change per unit of world X", Float) = 0.45
        _Lean ("Lean with the wind", Range(0, 1)) = 0.3
        _MinStrength ("Strength without a WindController", Float) = 0.6
        [Toggle] _PixelSnap ("Snap sway to the pixel grid", Float) = 1
        _PixelsPerUnit ("Pixels per unit", Float) = 16
        [HideInInspector] _Color ("Tint", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            "DisableBatching" = "True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float _MaxOffset;
                float _SwayHeight;
                float _Curve;
                float _Speed;
                float _PhaseScale;
                float _Lean;
                float _MinStrength;
                float _PixelSnap;
                float _PixelsPerUnit;
                half4 _Color;
            CBUFFER_END

            // Set by WindController every frame.
            float _HacHoWindStrength;
            float _HacHoWindTime;

            Varyings Vert(Attributes input)
            {
                Varyings output;

                float strength = max(_HacHoWindStrength, _MinStrength);
                float t = _HacHoWindTime > 0.0 ? _HacHoWindTime : _Time.y;
                float rootX = TransformObjectToWorld(float3(0.0, 0.0, 0.0)).x;

                // SpriteRenderer.flipX/flipY live in the shader since Unity 2023 (unity_SpriteProps.xy = +-1).
                // Flip first, then bend: a flipped tree still leans downwind (+x, same as every other sprite).
                float3 positionOS = input.positionOS;
                positionOS.xy *= unity_SpriteProps.xy;

                float height = saturate(positionOS.y / max(_SwayHeight, 0.01));
                float bend = pow(height, _Curve);

                float phase = rootX * _PhaseScale;
                float wave = sin(t * _Speed + phase) * 0.7 + sin(t * _Speed * 2.3 + phase * 1.7) * 0.3;
                float offset = bend * _MaxOffset * strength * (wave + _Lean * strength);

                if (_PixelSnap > 0.5)
                {
                    offset = round(offset * _PixelsPerUnit) / _PixelsPerUnit;
                }

                positionOS.x += offset;

                output.positionCS = TransformObjectToHClip(positionOS);
                output.color = input.color * _Color;
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                clip(c.a - 0.001);
                return c;
            }
            ENDHLSL
        }
    }

    Fallback "Universal Render Pipeline/2D/Sprite-Unlit-Default"
}
