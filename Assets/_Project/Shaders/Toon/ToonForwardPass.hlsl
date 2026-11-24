#ifndef STORESIM_TOON_FORWARD_PASS_INCLUDED
#define STORESIM_TOON_FORWARD_PASS_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

struct Attributes
{
    float4 positionOS       : POSITION;
    float3 normalOS         : NORMAL;
    float2 texcoord         : TEXCOORD0;
    float2 staticLightmapUV : TEXCOORD1;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float2 uv          : TEXCOORD0;
    float3 positionWS  : TEXCOORD1;
    half3 normalWS     : TEXCOORD2;
#ifdef _ADDITIONAL_LIGHTS_VERTEX
    half4 fogFactorAndVertexLight : TEXCOORD3; // x: fog factor, yzw: vertex lighting
#else
    half fogFactor     : TEXCOORD3;
#endif
    DECLARE_LIGHTMAP_OR_SH(staticLightmapUV, vertexSH, 4);
    float4 positionCS  : SV_POSITION;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

// Hard-edged transition around the threshold. Smoothness is clamped to avoid a zero-width smoothstep.
half ToonStep(half value, half threshold, half smoothness)
{
    smoothness = max(smoothness, 0.001h);
    return smoothstep(threshold - smoothness, threshold + smoothness, value);
}

// Banded light amount in [0, 1]: diffuse term and received shadow are both quantized.
half ToonLightAmount(Light light, half3 normalWS)
{
    half halfLambert = dot(normalWS, light.direction) * 0.5h + 0.5h;
    half diffuse = ToonStep(halfLambert, _ShadeThreshold, _ShadeSmoothness);
    half shadow = ToonStep(light.shadowAttenuation, 0.5h, _ReceivedShadowSmoothness);
    return diffuse * shadow;
}

InputData CreateInputData(Varyings input)
{
    InputData inputData = (InputData)0;

    inputData.positionWS = input.positionWS;
    inputData.normalWS = NormalizeNormalPerPixel(input.normalWS);
    inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

#if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
    inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
#else
    inputData.shadowCoord = float4(0, 0, 0, 0);
#endif

#ifdef _ADDITIONAL_LIGHTS_VERTEX
    inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), input.fogFactorAndVertexLight.x);
    inputData.vertexLighting = input.fogFactorAndVertexLight.yzw;
#else
    inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), input.fogFactor);
#endif

    inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.vertexSH, inputData.normalWS);
    inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);

    return inputData;
}

Varyings ToonPassVertex(Attributes input)
{
    Varyings output = (Varyings)0;

    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);
    VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS);

    output.uv = TRANSFORM_TEX(input.texcoord, _BaseMap);
    output.positionWS = vertexInput.positionWS;
    output.normalWS = normalInput.normalWS;
    output.positionCS = vertexInput.positionCS;

    half fogFactor = 0;
#if !defined(_FOG_FRAGMENT)
    fogFactor = ComputeFogFactor(vertexInput.positionCS.z);
#endif

#ifdef _ADDITIONAL_LIGHTS_VERTEX
    half3 vertexLight = VertexLighting(vertexInput.positionWS, normalInput.normalWS);
    output.fogFactorAndVertexLight = half4(fogFactor, vertexLight);
#else
    output.fogFactor = fogFactor;
#endif

    OUTPUT_LIGHTMAP_UV(input.staticLightmapUV, unity_LightmapST, output.staticLightmapUV);
    OUTPUT_SH(output.normalWS, output.vertexSH);

    return output;
}

void ToonPassFragment(
    Varyings input
    , out half4 outColor : SV_Target0
#ifdef _WRITE_RENDERING_LAYERS
    , out uint outRenderingLayers : SV_Target1
#endif
)
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    half4 baseSample = SampleAlbedoAlpha(input.uv, TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap));
    half alpha = Alpha(baseSample.a, _BaseColor, _Cutoff);
    half3 albedo = baseSample.rgb * _BaseColor.rgb;

    // The name "inputData" is required by the URP LIGHT_LOOP_BEGIN macro.
    InputData inputData = CreateInputData(input);
    half4 shadowMask = CalculateShadowMask(inputData);
    AmbientOcclusionFactor aoFactor = CreateAmbientOcclusionFactor(inputData.normalizedScreenSpaceUV, 1.0h);
    uint meshRenderingLayers = GetMeshRenderingLayer();

    // Main light: shaded side is tinted with _ShadowColor instead of going black.
    Light mainLight = GetMainLight(inputData, shadowMask, aoFactor);
    MixRealtimeAndBakedGI(mainLight, inputData.normalWS, inputData.bakedGI);

    half mainLightAmount = 0.0h;
#ifdef _LIGHT_LAYERS
    if (IsMatchingLightLayer(mainLight.layerMask, meshRenderingLayers))
#endif
    {
        mainLightAmount = ToonLightAmount(mainLight, inputData.normalWS);
    }

    half3 lighting = lerp(_ShadowColor.rgb, half3(1.0h, 1.0h, 1.0h), mainLightAmount)
                     * mainLight.color * mainLight.distanceAttenuation;

    // Additional lights only add light, they never darken.
#if defined(_ADDITIONAL_LIGHTS)
    uint pixelLightCount = GetAdditionalLightsCount();

    #if USE_CLUSTER_LIGHT_LOOP
    [loop] for (uint lightIndex = 0; lightIndex < min(URP_FP_DIRECTIONAL_LIGHTS_COUNT, MAX_VISIBLE_LIGHTS); lightIndex++)
    {
        CLUSTER_LIGHT_LOOP_SUBTRACTIVE_LIGHT_CHECK

        Light light = GetAdditionalLight(lightIndex, inputData, shadowMask, aoFactor);
    #ifdef _LIGHT_LAYERS
        if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
    #endif
        {
            lighting += light.color * light.distanceAttenuation * ToonLightAmount(light, inputData.normalWS);
        }
    }
    #endif

    LIGHT_LOOP_BEGIN(pixelLightCount)
        Light light = GetAdditionalLight(lightIndex, inputData, shadowMask, aoFactor);
    #ifdef _LIGHT_LAYERS
        if (IsMatchingLightLayer(light.layerMask, meshRenderingLayers))
    #endif
        {
            lighting += light.color * light.distanceAttenuation * ToonLightAmount(light, inputData.normalWS);
        }
    LIGHT_LOOP_END
#endif

#ifdef _ADDITIONAL_LIGHTS_VERTEX
    lighting += inputData.vertexLighting;
#endif

    lighting += inputData.bakedGI * aoFactor.indirectAmbientOcclusion;

    half3 color = albedo * lighting;

    // Rim light on silhouettes, masked by the lit side of the main light.
    half fresnel = 1.0h - saturate(dot(inputData.normalWS, inputData.viewDirectionWS));
    half rim = ToonStep(fresnel, _RimThreshold, _RimSmoothness) * mainLightAmount;
    color += rim * _RimColor.rgb * mainLight.color;

    // Multiply blend fades towards white instead of black as alpha drops.
    color = AlphaModulate(color, alpha);
    color = MixFog(color, inputData.fogCoord);

#if defined(_SURFACE_TYPE_TRANSPARENT)
    outColor = half4(color, alpha);
#else
    outColor = half4(color, OutputAlpha(alpha, false));
#endif

#ifdef _WRITE_RENDERING_LAYERS
    outRenderingLayers = EncodeMeshRenderingLayer();
#endif
}

#endif
