using UnityEngine;

namespace Jigbox.Components
{
    public class SoftnessRectMask : BlendMask
    {
        protected static readonly string SoftnessPropertyName; // 0x0
        protected static readonly Vector2 DefaultSoftness;     // 0x8
        protected static readonly float SoftnessInvalidation;  // 0x10

        [UnityEngine.SerializeField] protected Vector2 softness = DefaultSoftness;          // 0x110

        // RVA: 0x1912C18
        protected override string DefaultTargetMaterial => "SoftnessMask";

        // RVA: 0x1912C60 / 0x1912C6C
        public Vector2 Softness
        {
            get => softness;
            set
            {
                if (softness != value)
                {
                    softness = value;
                    if (isEnable) UpdateMaskMaterial();
                }
            }
        }

        // RVA: 0x1912D3C
        public override void UpdateMaskMaterial()
        {
            Vector2 half = rectTransform.rect.size * 0.5f;
            var value = Vector2.one;
            value.x = softness.x > 0f ? half.x / softness.x : SoftnessInvalidation;
            value.y = softness.y > 0f ? half.y / softness.y : SoftnessInvalidation;

            MaskMaterial.SetVector(SoftnessPropertyName, value);
            foreach (var material in UpdateTogetherMaterials)
            {
                if (material == null) continue;
                material.SetVector(SoftnessPropertyName, value);
            }
        }

        // RVA: 0x1913090
        protected override void UpdateClipRange()
        {
            base.UpdateClipRange();
            UpdateMaskMaterial();
        }

        // RVA: 0x19130C4
        public SoftnessRectMask() { }

        // RVA: 0x191315C
        static SoftnessRectMask()
        {
            SoftnessPropertyName = "_Softness";
            DefaultSoftness = new Vector2(4f, 4f);
            SoftnessInvalidation = 10000f;
        }
    }
}
