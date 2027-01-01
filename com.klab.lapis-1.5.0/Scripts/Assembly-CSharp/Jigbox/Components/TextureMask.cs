using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class TextureMask : BlendMask
    {
        protected static readonly string ClipTexturePropertyName; // 0x0

        [UnityEngine.SerializeField] protected Texture texture;                                // 0x110

        // RVA: 0x191FAE4
        protected override string DefaultTargetMaterial => "TextureMask";

        // RVA: 0x191FB2C / 0x191FBD8
        public virtual Texture Texture
        {
            get
            {
                if (texture == null) return s_WhiteTexture;
                return texture;
            }
            set
            {
                if (texture != value)
                {
                    texture = value;
                    UpdateMaskMaterial();
                }
            }
        }

        // RVA: 0x191FC80
        public sealed override Texture mainTexture => Texture;

        // RVA: 0x191FC90
        public override void UpdateMaskMaterial()
        {
            MaskMaterial.SetTexture(ClipTexturePropertyName, texture);
            foreach (var material in UpdateTogetherMaterials)
            {
                if (material == null) continue;
                material.SetTexture(ClipTexturePropertyName, texture);
            }
        }

        // RVA: 0x191FE70
        protected override void OnPopulateMesh(VertexHelper vh) => base.OnPopulateMesh(vh);

        // RVA: 0x191FE78
        public TextureMask() { }

        // RVA: 0x191FEE0
        static TextureMask()
        {
            ClipTexturePropertyName = "_ClipTex";
        }
    }
}
