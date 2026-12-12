// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.RaycastArea
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：不可见 Graphic，用于撑出按钮的射线区域。
// =============================================================================

using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class RaycastArea : Graphic
    {
        private RectTransform rectTrs; // 0x90

        public RectTransform RectTransform
        {
            // RVA: 0x1C1A184
            get
            {
                if ((Object)rectTrs == null)
                {
                    rectTrs = rectTransform;
                }

                return rectTrs;
            }
        }

        public Vector2 Size
        {
            // RVA: 0x1C1A214
            get { return RectTransform.rect.size; }
            // RVA: 0x1C1A258
            set
            {
                if (RectTransform.rect.size == value)
                {
                    return;
                }

                Vector2 oldSizeDelta = RectTransform.sizeDelta;
                RectTransform rt = RectTransform;
                Vector2 newSizeDelta = value - new Vector2(
                    rt.rect.width - rt.sizeDelta.x,
                    rt.rect.height - rt.sizeDelta.y);
                rt.sizeDelta = newSizeDelta;

                Vector2 delta = oldSizeDelta - newSizeDelta;
                Vector3 localPosition = RectTransform.localPosition;
                Vector2 pivot = RectTransform.pivot;
                localPosition.x -= delta.x * (pivot.x - 0.5f);

                pivot = RectTransform.pivot;
                localPosition.y -= delta.y * (pivot.y - 0.5f);

                RectTransform.localPosition = localPosition;
            }
        }

        // RVA: 0x1C1A4F0
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
        }

        // RVA: 0x1C1A50C
        protected override void Awake()
        {
            base.Awake();

            if (color.a == 0f)
            {
                return;
            }

            color = Color.clear;
        }

        // RVA: 0x1C1A570（仅调用 Graphic..ctor）
        public RaycastArea()
        {
        }
    }
}
