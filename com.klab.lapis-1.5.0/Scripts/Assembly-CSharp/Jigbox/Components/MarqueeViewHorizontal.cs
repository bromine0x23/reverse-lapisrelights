// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeViewHorizontal
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class MarqueeViewHorizontal : HorizontalLayoutGroup, IMarqueeView, IMarqueeViewProperty
    {
        private MarqueeContentController contentController; // 0x68
        [System.Runtime.CompilerServices.CompilerGenerated]
        private Action completeLayoutCallback; // 0x70

        protected virtual MarqueeContentController ContentController
        {
            // RVA: 0x1C14570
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
            // RVA: 0x1C145D8
            get { return completeLayoutCallback; }
            // RVA: 0x1C145E0
            set { completeLayoutCallback = value; }
        }

        public virtual float Length
        {
            // RVA: 0x1C145E8
            get { return rectTransform.rect.size.x; }
        }

        public virtual RectTransform Container
        {
            // RVA: 0x1C14630
            get { return rectTransform; }
        }

        public override float minWidth
        {
            // RVA: 0x1C14638
            get { return base.minWidth + ContentController.TotalMargin; }
        }

        public override float preferredWidth
        {
            // RVA: 0x1C14698
            get { return base.preferredWidth + ContentController.TotalMargin; }
        }

        public override float flexibleWidth
        {
            // RVA: 0x1C146F8
            get { return base.flexibleWidth + ContentController.TotalMargin; }
        }

        // RVA: 0x1C14758
        public virtual void MarkLayoutForRebuild()
        {
            SetDirty();
        }

        // RVA: 0x1C14760
        public virtual void AddContent(GameObject content)
        {
            content.transform.SetParent(transform, false);
        }

        // RVA: 0x1C147B4
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            ContentController.CacheMarqueeContents(rectChildren);
        }

        // RVA: 0x1C14800
        public override void SetLayoutHorizontal()
        {
            base.SetLayoutHorizontal();
            ContentController.SetLayout(RectTransform.Axis.Horizontal, rectChildren);

            if (completeLayoutCallback != null)
            {
                completeLayoutCallback();
            }
        }

        // RVA: 0x1C1486C
        protected override void OnTransformChildrenChanged()
        {
            base.OnTransformChildrenChanged();
            ContentController.ClearCache();
        }

        // RVA: 0x1C148B4（仅调用 HorizontalLayoutGroup..ctor）
        public MarqueeViewHorizontal()
        {
        }
    }
}
