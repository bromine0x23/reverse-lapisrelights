// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeContentController
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Components
{
    public class MarqueeContentController
    {
        private bool isCachedMarqueeContents; // 0x10
        private bool isCachedTotalMargin;     // 0x11
        protected List<IMarqueeContent> cachedMarqueeContents; // 0x18
        [System.Runtime.CompilerServices.CompilerGenerated]
        private int totalMargin; // 0x20（<TotalMargin>k__BackingField）

        public virtual int TotalMargin
        {
            // RVA: 0x1C1170C
            get { return totalMargin; }
            // RVA: 0x1C11714
            protected set { totalMargin = value; }
        }

        // RVA: 0x1C1171C
        public virtual void SetLayout(RectTransform.Axis axis, List<RectTransform> rectChildren)
        {
            if (rectChildren.Count < 1)
            {
                return;
            }

            IMarqueeContent frontContent = null;
            int offsetMargin = 0;

            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                IMarqueeContent content = cachedMarqueeContents[i];
                if (content == null)
                {
                    continue;
                }

                int margin = CalculateMargin(frontContent, content);
                Vector2 position = CalculatePosition(axis, offsetMargin, margin);
                child.anchoredPosition = child.anchoredPosition + position;

                offsetMargin += margin;
                frontContent = content;
            }
        }

        // RVA: 0x1C118B4
        public virtual void CacheMarqueeContents(List<RectTransform> rectChildren)
        {
            if (!isCachedMarqueeContents)
            {
                CatchUpMarqueeContents(rectChildren);
            }

            if (!isCachedTotalMargin)
            {
                CalculateTotalMargin();
            }

            isCachedMarqueeContents = true;
            isCachedTotalMargin = true;
        }

        // RVA: 0x1C1190C
        public virtual void ClearCache()
        {
            isCachedMarqueeContents = false;
            isCachedTotalMargin = false;
        }

        // RVA: 0x1C11914
        public virtual void ClearCachedTotalMargin()
        {
            isCachedTotalMargin = false;
        }

        // RVA: 0x1C1191C
        protected virtual Vector2 CalculatePosition(RectTransform.Axis axis, float offsetMargin, float frontMargin)
        {
            if (axis == RectTransform.Axis.Vertical)
            {
                return new Vector2(0f, -offsetMargin - frontMargin);
            }

            return new Vector2(offsetMargin + frontMargin, 0f);
        }

        // RVA: 0x1C11968
        protected virtual void CatchUpMarqueeContents(List<RectTransform> rectChildren)
        {
            cachedMarqueeContents.Clear();

            foreach (RectTransform child in rectChildren)
            {
                IMarqueeContent content = child.GetComponent<IMarqueeContent>();
                if (content == null)
                {
                    content = child.gameObject.AddComponent<MarqueeContent>();
                }

                content.OnMarginChanged = ClearCachedTotalMargin;
                cachedMarqueeContents.Add(content);
            }
        }

        // RVA: 0x1C11B24
        protected virtual void CalculateTotalMargin()
        {
            TotalMargin = 0;
            IMarqueeContent frontContent = null;

            foreach (IMarqueeContent content in cachedMarqueeContents)
            {
                TotalMargin = TotalMargin + CalculateMargin(frontContent, content);
                frontContent = content;
            }

            if (frontContent != null)
            {
                TotalMargin = TotalMargin + frontContent.MarginBack;
            }
        }

        // RVA: 0x1C11D14
        protected virtual int CalculateMargin(IMarqueeContent frontContent, IMarqueeContent backContent)
        {
            int front = frontContent != null ? frontContent.MarginBack : 0;
            int back = backContent != null ? backContent.MarginFront : 0;
            return front > back ? front : back;
        }

        // RVA: 0x1C11E70
        public MarqueeContentController()
        {
            cachedMarqueeContents = new List<IMarqueeContent>();
        }
    }
}
