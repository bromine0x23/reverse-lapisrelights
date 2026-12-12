// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeViewVertical
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class MarqueeViewVertical : VerticalLayoutGroup, IMarqueeView, IMarqueeViewProperty
    {
        private MarqueeContentController contentController; // 0x68
        [System.Runtime.CompilerServices.CompilerGenerated]
        private Action completeLayoutCallback; // 0x70

        protected virtual MarqueeContentController ContentController
        {
            // RVA: 0x1C148BC
            get
            {
                if (contentController == null)
                {
                    contentController = new MarqueeContentController();
                }

                return contentController;
            }
        }

        public Action CompleteLayoutCallback
        {
            // RVA: 0x1C14924
            get { return completeLayoutCallback; }
            // RVA: 0x1C1492C
            set { completeLayoutCallback = value; }
        }

        public virtual float Length
        {
            // RVA: 0x1C14934
            get { return rectTransform.rect.size.y; }
        }

        public virtual RectTransform Container
        {
            // RVA: 0x1C14980
            get { return rectTransform; }
        }

        public override float minHeight
        {
            // RVA: 0x1C14988
            get { return base.minHeight + ContentController.TotalMargin; }
        }

        public override float preferredHeight
        {
            // RVA: 0x1C149E8
            get { return base.preferredHeight + ContentController.TotalMargin; }
        }

        public override float flexibleHeight
        {
            // RVA: 0x1C14A48
            get { return base.flexibleHeight + ContentController.TotalMargin; }
        }

        // RVA: 0x1C14AA8
        public virtual void MarkLayoutForRebuild()
        {
            SetDirty();
        }

        // RVA: 0x1C14AB0
        public virtual void AddContent(GameObject content)
        {
            content.transform.SetParent(transform, false);
        }

        // RVA: 0x1C14B04
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            ContentController.CacheMarqueeContents(rectChildren);
        }

        // RVA: 0x1C14B50
        public override void SetLayoutVertical()
        {
            base.SetLayoutVertical();
            ContentController.SetLayout(RectTransform.Axis.Vertical, rectChildren);

            if (completeLayoutCallback != null)
            {
                completeLayoutCallback();
            }
        }

        // RVA: 0x1C14BBC
        protected override void OnTransformChildrenChanged()
        {
            base.OnTransformChildrenChanged();
            ContentController.ClearCache();
        }

        // RVA: 0x1C14C04（仅调用 VerticalLayoutGroup..ctor）
        public MarqueeViewVertical()
        {
        }
    }
}
