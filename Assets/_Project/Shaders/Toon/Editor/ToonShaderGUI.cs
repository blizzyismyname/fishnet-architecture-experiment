using UnityEditor;
using UnityEngine;

namespace Shaders.Toon
{
    /// <summary>
    /// Material inspector for StoreSim/Toon. Draws the default property list and keeps blend factors,
    /// ZWrite, render queue, RenderType tag and surface keywords in sync with Surface Type / Blend Mode,
    /// using the same rules as URP Lit.
    /// </summary>
    public sealed class ToonShaderGUI : ShaderGUI
    {
        public override void ValidateMaterial(Material material)
        {
            BaseShaderGUI.SetupMaterialBlendMode(material);
        }
    }
}
