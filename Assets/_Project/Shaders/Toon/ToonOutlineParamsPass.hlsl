#ifndef STORESIM_TOON_OUTLINE_PARAMS_PASS_INCLUDED
#define STORESIM_TOON_OUTLINE_PARAMS_PASS_INCLUDED

// Layout must match ToonOutline.shader:
// target 0: line color (rgb) and opacity (a, 0 when the outline is off)
// target 1: thickness px, thinning distance, crease angle, silhouette threshold

struct Attributes
{
    float4 positionOS : POSITION;
    float2 texcoord   : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct Varyings
{
    float4 positionCS : SV_POSITION;
    float2 uv         : TEXCOORD0;
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

Varyings ToonOutlineParamsVertex(Attributes input)
{
    Varyings output = (Varyings)0;

    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_TRANSFER_INSTANCE_ID(input, output);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

    output.positionCS = GetVertexPositionInputs(input.positionOS.xyz).positionCS;
    output.uv = TRANSFORM_TEX(input.texcoord, _BaseMap);
    return output;
}

void ToonOutlineParamsFragment(
    Varyings input
    , out half4 outLineColor : SV_Target0
    , out float4 outLineShape : SV_Target1
)
{
    UNITY_SETUP_INSTANCE_ID(input);
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

    // Discards cut-out pixels the same way the lit pass does.
    Alpha(SampleAlbedoAlpha(input.uv, TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap)).a, _BaseColor, _Cutoff);

    outLineColor = half4(_OutlineColor.rgb, _OutlineColor.a * _OutlineEnabled);
    outLineShape = float4(_OutlineThickness, _OutlineThinningDistance, _OutlineCreaseAngle, _OutlineDepthThreshold);
}

#endif
