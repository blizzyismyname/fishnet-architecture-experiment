#ifndef STORESIM_TOON_INPUT_INCLUDED
#define STORESIM_TOON_INPUT_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"

// Must be identical in every pass to keep the shader SRP Batcher compatible.
CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    half4 _BaseColor;
    half4 _ShadowColor;
    half _ShadeThreshold;
    half _ShadeSmoothness;
    half _ReceivedShadowSmoothness;
    half4 _RimColor;
    half _RimThreshold;
    half _RimSmoothness;
    half _Cutoff;
    half _OutlineEnabled;
    half4 _OutlineColor;
    float _OutlineThickness;
    float _OutlineThinningDistance;
    float _OutlineCreaseAngle;
    float _OutlineDepthThreshold;
CBUFFER_END

#endif
