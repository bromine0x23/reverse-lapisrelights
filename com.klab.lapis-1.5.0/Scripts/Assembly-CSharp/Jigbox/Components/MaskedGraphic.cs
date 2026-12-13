using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class MaskedGraphic
    {
        protected Graphic graphic;          // 0x10
        protected Material defaultMaterial; // 0x18

        // RVA: 0x1C14C0C
        public Graphic Graphic => graphic;

        // RVA: 0x1C14C14
        public MaskedGraphic(Graphic graphic)
        {
            this.graphic = graphic;
            Material material = graphic.material;
            if (material != graphic.defaultMaterial) defaultMaterial = material;
        }

        // RVA: 0x1C14CE4
        public void SetMaterial(Material material)
        {
            if (graphic == null) return;
            try
            {
                graphic.material = material;
            }
            catch (MissingReferenceException)
            {
                graphic = null;
            }
        }

        // RVA: 0x1C14DFC
        public void SetDefault()
        {
            if (graphic == null) return;
            try
            {
                graphic.material = defaultMaterial;
            }
            catch (MissingReferenceException)
            {
                graphic = null;
            }
        }
    }
}
