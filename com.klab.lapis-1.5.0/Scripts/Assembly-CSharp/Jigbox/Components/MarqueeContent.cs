// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeContent
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class MarqueeContent : MonoBehaviour, IMarqueeContent
    {
        [SerializeField]
        private int marginFront; // 0x18
        [SerializeField]
        private int marginBack;  // 0x1C
        protected RectTransform rectTransform; // 0x20
        [System.Runtime.CompilerServices.CompilerGenerated]
        private Action onMarginChanged; // 0x28（<OnMarginChanged>k__BackingField）

        protected virtual RectTransform RectTrans
        {
            // RVA: 0x1C114AC
            get
            {
                if ((UnityEngine.Object)rectTransform == null)
                {
                    rectTransform = transform as RectTransform;
                }

                return rectTransform;
            }
        }

        public Action OnMarginChanged
        {
            // RVA: 0x1C11558
            get { return onMarginChanged; }
            // RVA: 0x1C11560
            set { onMarginChanged = value; }
        }

        public int MarginFront
        {
            // RVA: 0x1C11568
            get { return marginFront; }
            // RVA: 0x1C11570
            set
            {
                if (marginFront == value)
                {
                    return;
                }

                marginFront = value;
                NotifyMarginChanged();
                LayoutRebuilder.MarkLayoutForRebuild(RectTrans);
            }
        }

        public int MarginBack
        {
            // RVA: 0x1C1162C
            get { return marginBack; }
            // RVA: 0x1C11634
            set
            {
                if (marginBack == value)
                {
                    return;
                }

                marginBack = value;
                NotifyMarginChanged();
                LayoutRebuilder.MarkLayoutForRebuild(RectTrans);
            }
        }

        // RVA: 0x1C116F0
        protected virtual void NotifyMarginChanged()
        {
            onMarginChanged?.Invoke();
        }

        // RVA: 0x1C11704（仅调用 MonoBehaviour..ctor）
        public MarqueeContent()
        {
        }
    }
}
