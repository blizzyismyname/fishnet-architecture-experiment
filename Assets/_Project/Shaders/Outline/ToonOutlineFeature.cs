using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Shaders.Outline
{
    /// <summary>
    /// Screen-space ink lines on silhouettes, creases and intersections.
    /// Visible StoreSim/Toon surfaces write their material's outline settings into two screen textures,
    /// then a full-screen pass finds edges in depth and normals and paints each line with the settings of
    /// the nearest object. Objects with other shaders use <see cref="_otherObjects"/>.
    /// </summary>
    public sealed class ToonOutlineFeature : ScriptableRendererFeature
    {
        [Serializable]
        public sealed class LineSettings
        {
            public Color color = new Color(0.08f, 0.06f, 0.1f, 1f);
            [Range(1f, 6f)] public float thickness = 1f;
            [Tooltip("Beyond this distance in meters lines get thinner; below 1 px they fade out.")]
            [Min(0.01f)] public float thinningDistance = 15f;
            [Tooltip("Minimum angle between faces that draws a line on creases and intersections.")]
            [Range(1f, 90f)] public float creaseAngle = 35f;
            [Tooltip("Relative depth jump that draws a silhouette line; lower draws more lines.")]
            [Range(0.001f, 0.5f)] public float depthThreshold = 0.05f;
        }

        private static readonly int DefaultOutlineColorId = Shader.PropertyToID("_DefaultOutlineColor");
        private static readonly int DefaultOutlineShapeId = Shader.PropertyToID("_DefaultOutlineShape");

        [SerializeField] private Shader _shader;
        [Tooltip("Draw lines on objects that don't use StoreSim/Toon.")]
        [SerializeField] private bool _outlineOtherObjects = true;
        [SerializeField] private LineSettings _otherObjects = new LineSettings();

        private Material _material;
        private ToonOutlinePass _pass;

        public override void Create()
        {
            _pass = new ToonOutlinePass { renderPassEvent = RenderPassEvent.BeforeRenderingTransparents };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            CameraType cameraType = renderingData.cameraData.cameraType;
            if (cameraType == CameraType.Preview || cameraType == CameraType.Reflection || _shader == null)
                return;

            if (_material == null)
                _material = CoreUtils.CreateEngineMaterial(_shader);

            Color defaultColor = _otherObjects.color;
            if (!_outlineOtherObjects)
                defaultColor.a = 0f;

            _material.SetColor(DefaultOutlineColorId, defaultColor);
            _material.SetVector(DefaultOutlineShapeId, new Vector4(
                _otherObjects.thickness, _otherObjects.thinningDistance, _otherObjects.creaseAngle, _otherObjects.depthThreshold));

            _pass.Setup(_material);
            renderer.EnqueuePass(_pass);
        }

        protected override void Dispose(bool disposing)
        {
            CoreUtils.Destroy(_material);
            _material = null;
        }

        private sealed class ToonOutlinePass : ScriptableRenderPass
        {
            private static readonly ShaderTagId ParamsShaderTag = new ShaderTagId("ToonOutlineParams");
            private static readonly int LineColorTextureId = Shader.PropertyToID("_ToonOutlineColorTexture");
            private static readonly int LineShapeTextureId = Shader.PropertyToID("_ToonOutlineShapeTexture");
            private static readonly Vector4 FullScreenScaleBias = new Vector4(1f, 1f, 0f, 0f);

            private Material _material;

            public ToonOutlinePass()
            {
                profilingSampler = new ProfilingSampler("Toon Outline");
                ConfigureInput(ScriptableRenderPassInput.Depth | ScriptableRenderPassInput.Normal);

                // The params pass pairs its own color targets with the camera depth, which needs offscreen targets.
                requiresIntermediateTexture = true;
            }

            public void Setup(Material material)
            {
                _material = material;
            }

            private sealed class ParamsPassData
            {
                public RendererListHandle RendererList;
            }

            private sealed class EdgePassData
            {
                public Material Material;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
                UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
                UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
                UniversalLightData lightData = frameData.Get<UniversalLightData>();

                if (resourceData.isActiveTargetBackBuffer)
                    return;

                RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
                descriptor.depthStencilFormat = GraphicsFormat.None;
                descriptor.graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm;
                TextureHandle lineColor = UniversalRenderer.CreateRenderGraphTexture(renderGraph, descriptor, "_ToonOutlineColorTexture", true);
                descriptor.graphicsFormat = GraphicsFormat.R16G16B16A16_SFloat;
                TextureHandle lineShape = UniversalRenderer.CreateRenderGraphTexture(renderGraph, descriptor, "_ToonOutlineShapeTexture", true);

                using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<ParamsPassData>("Toon Outline Params", out ParamsPassData paramsData, profilingSampler))
                {
                    DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings(
                        ParamsShaderTag, renderingData, cameraData, lightData, cameraData.defaultOpaqueSortFlags);
                    var filteringSettings = new FilteringSettings(RenderQueueRange.opaque);
                    paramsData.RendererList = renderGraph.CreateRendererList(
                        new RendererListParams(renderingData.cullResults, drawingSettings, filteringSettings));

                    builder.UseRendererList(paramsData.RendererList);
                    builder.SetRenderAttachment(lineColor, 0);
                    builder.SetRenderAttachment(lineShape, 1);
                    builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Read);
                    builder.SetGlobalTextureAfterPass(lineColor, LineColorTextureId);
                    builder.SetGlobalTextureAfterPass(lineShape, LineShapeTextureId);

                    builder.SetRenderFunc((ParamsPassData data, RasterGraphContext context) =>
                        context.cmd.DrawRendererList(data.RendererList));
                }

                using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<EdgePassData>("Toon Outline Edges", out EdgePassData edgeData, profilingSampler))
                {
                    edgeData.Material = _material;

                    builder.UseTexture(lineColor);
                    builder.UseTexture(lineShape);
                    builder.UseTexture(resourceData.cameraDepthTexture);
                    builder.UseTexture(resourceData.cameraNormalsTexture);
                    builder.SetRenderAttachment(resourceData.activeColorTexture, 0);

                    builder.SetRenderFunc((EdgePassData data, RasterGraphContext context) =>
                        Blitter.BlitTexture(context.cmd, FullScreenScaleBias, data.Material, 0));
                }
            }
        }
    }
}
