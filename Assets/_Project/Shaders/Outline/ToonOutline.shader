// Screen-space ink lines for the whole frame, drawn by ToonOutlineFeature and alpha-blended over the opaque image.
// - Depth jumps give silhouettes and lines where objects overlap.
// - Normal jumps give inner lines on creases, hard edges and where meshes intersect.
// Each line uses the settings of the nearest object around it: StoreSim/Toon materials write their own
// settings in the ToonOutlineParams pass, everything else uses the feature defaults (_Default*).
Shader "Hidden/StoreSim/Toon Outline"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ToonOutline"

            ZTest Always
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma target 2.0

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareNormalsTexture.hlsl"

            // Written by the ToonOutlineParams pass of StoreSim/Toon, see ToonOutlineParamsPass.hlsl.
            TEXTURE2D_X(_ToonOutlineColorTexture);
            TEXTURE2D_X_FLOAT(_ToonOutlineShapeTexture);

            half4 _DefaultOutlineColor;
            float4 _DefaultOutlineShape;

            struct LineSettings
            {
                half4 color;
                float thickness;
                float thinningDistance;
                float creaseAngle;
                float depthThreshold;
            };

            LineSettings LoadLineSettings(float2 uv)
            {
                float2 screenUV = UnityStereoTransformScreenSpaceTex(uv);
                half4 color = SAMPLE_TEXTURE2D_X_LOD(_ToonOutlineColorTexture, sampler_PointClamp, screenUV, 0);
                float4 shape = SAMPLE_TEXTURE2D_X_LOD(_ToonOutlineShapeTexture, sampler_PointClamp, screenUV, 0);

                // Thickness is at least 1 for every Toon material, 0 means nothing wrote this pixel.
                bool isToon = shape.x > 0.5;

                LineSettings settings;
                settings.color = isToon ? color : _DefaultOutlineColor;
                shape = isToon ? shape : _DefaultOutlineShape;
                settings.thickness = shape.x;
                settings.thinningDistance = shape.y;
                settings.creaseAngle = shape.z;
                settings.depthThreshold = shape.w;
                return settings;
            }

            // Line width in pixels: constant up close, then shrinks with distance like a real stroke would.
            float LineWidth(LineSettings settings, float eyeDepth)
            {
                return settings.thickness * min(1.0, settings.thinningDistance / max(eyeDepth, 1e-4));
            }

            float SampleEyeDepth(float2 uv)
            {
                float rawDepth = SampleSceneDepth(uv);
                return unity_OrthoParams.w == 0 ? LinearEyeDepth(rawDepth, _ZBufferParams) : LinearDepthToEyeDepth(rawDepth);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                float2 texel = _CameraDepthTexture_TexelSize.xy;

                // The sampling radius comes from the surface under this pixel.
                float radius = max(round(LineWidth(LoadLineSettings(uv), SampleEyeDepth(uv))), 1.0);

                // Roberts cross: two diagonal pairs around the pixel.
                // floor/ceil keep a 1 px line exactly 1 px wide instead of sampling between texels.
                float halfLow = floor(radius * 0.5);
                float halfHigh = ceil(radius * 0.5);
                float2 uvBottomLeft = uv - texel * halfLow;
                float2 uvTopRight = uv + texel * halfHigh;
                float2 uvBottomRight = uv + texel * float2(halfHigh, -halfLow);
                float2 uvTopLeft = uv + texel * float2(-halfLow, halfHigh);

                float depthBottomLeft = SampleEyeDepth(uvBottomLeft);
                float depthTopRight = SampleEyeDepth(uvTopRight);
                float depthBottomRight = SampleEyeDepth(uvBottomRight);
                float depthTopLeft = SampleEyeDepth(uvTopLeft);

                // The nearest of the four samples owns the line: an object draws its own silhouette
                // over whatever is behind it.
                float nearestDepth = depthBottomLeft;
                float2 ownerUV = uvBottomLeft;
                if (depthTopRight < nearestDepth) { nearestDepth = depthTopRight; ownerUV = uvTopRight; }
                if (depthBottomRight < nearestDepth) { nearestDepth = depthBottomRight; ownerUV = uvBottomRight; }
                if (depthTopLeft < nearestDepth) { nearestDepth = depthTopLeft; ownerUV = uvTopLeft; }
                LineSettings owner = LoadLineSettings(ownerUV);

                // Depth: silhouettes against the background and objects in front of other objects.
                // A surface seen at a grazing angle changes depth quickly between pixels, so raise the
                // threshold there to avoid filling floors and walls with false lines.
                float depthDelta = max(abs(depthTopRight - depthBottomLeft), abs(depthTopLeft - depthBottomRight));
                float3 centerNormalWS = SampleSceneNormals(uv);
            #if UNITY_REVERSED_Z
                float centerDeviceDepth = SampleSceneDepth(uv);
            #else
                // OpenGL clip space depth is [-1, 1].
                float centerDeviceDepth = lerp(UNITY_NEAR_CLIP_VALUE, 1, SampleSceneDepth(uv));
            #endif
                float3 centerPositionWS = ComputeWorldSpacePosition(uv, centerDeviceDepth, UNITY_MATRIX_I_VP);
                float viewAlignment = saturate(dot(centerNormalWS, GetWorldSpaceNormalizeViewDir(centerPositionWS)));
                float depthThreshold = owner.depthThreshold / max(viewAlignment, 0.1);
                float relativeDepthDelta = depthDelta / max(nearestDepth, 1e-4);
                float depthEdge = smoothstep(depthThreshold, depthThreshold * 1.25, relativeDepthDelta);

                // Normals: creases, hard edges and mesh intersections, where depth is continuous.
                float3 normalBottomLeft = SampleSceneNormals(uvBottomLeft);
                float3 normalTopRight = SampleSceneNormals(uvTopRight);
                float3 normalBottomRight = SampleSceneNormals(uvBottomRight);
                float3 normalTopLeft = SampleSceneNormals(uvTopLeft);

                // Distance between two unit normals that are creaseAngle apart is 2 * sin(angle / 2).
                float normalDelta = max(length(normalTopRight - normalBottomLeft), length(normalTopLeft - normalBottomRight));
                float creaseThreshold = 2.0 * sin(radians(owner.creaseAngle) * 0.5);
                float normalEdge = smoothstep(creaseThreshold, creaseThreshold * 1.15, normalDelta);

                float edge = max(depthEdge, normalEdge);

                // Lines thinner than a pixel fade out instead of staying 1 px wide in the distance.
                float coverage = saturate(LineWidth(owner, nearestDepth));

                return half4(owner.color.rgb, owner.color.a * edge * coverage);
            }
            ENDHLSL
        }
    }
}
