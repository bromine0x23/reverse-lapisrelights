// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.RadialGaugeView
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class RadialGaugeView : GaugeViewBase
    {
        protected Image target; // 0x10

        // RVA: 0x1C1A08C
        public override void InitView(Object fillTarget, int fillMethod, int fillOrigin)
        {
            Image image = fillTarget as Image;
            if (image != null)
            {
                target = image;
                image.type = Image.Type.Filled;
                image.fillMethod = (Image.FillMethod)fillMethod;
                image.fillOrigin = fillOrigin;
            }
            else
            {
                target = null;
            }
        }

        // RVA: 0x1C1A160
        public override void UpdateView(float value)
        {
            target.fillAmount = value;
        }

        // RVA: 0x1C1A17C
        public RadialGaugeView()
        {
        }
    }
}
