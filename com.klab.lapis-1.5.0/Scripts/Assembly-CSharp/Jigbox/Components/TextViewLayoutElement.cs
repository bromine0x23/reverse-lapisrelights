// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.TextViewLayoutElement
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：全部属性 getter/setter、CalculateLayoutInputHorizontal/Vertical、ctor。
// =============================================================================

using UnityEngine;
using Jigbox.TextView;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public class TextViewLayoutElement : UIBehaviour, ILayoutElement, ILayoutIgnorer
    {
        [SerializeField] protected bool isIgnore;                 // 0x18
        [SerializeField] protected TextView textView;             // 0x20
        [SerializeField] protected PreferredWidthType preferredWidthType;   // 0x28
        [SerializeField] protected PreferredHeightType preferredHeightType; // 0x2C
        protected float cachedPreferredWidth;                     // 0x30
        protected float cachedPreferredHeight;                    // 0x34

        // RVA: 0x191CBD0
        public PreferredWidthType PreferredWidthType
        {
            get { return preferredWidthType; }
        }

        // RVA: 0x191CBD8
        public PreferredHeightType PreferredHeightType
        {
            get { return preferredHeightType; }
        }

        // RVA: 0x191CBE0
        public bool ignoreLayout
        {
            get { return isIgnore; }
            // RVA: 0x191CBE8
            set { isIgnore = value; }
        }

        // RVA: 0x191CBF4
        public virtual float flexibleWidth
        {
            get { return 0f; }
        }

        // RVA: 0x191CBFC
        public virtual float flexibleHeight
        {
            get { return 0f; }
        }

        // RVA: 0x191CC04
        public virtual float minWidth
        {
            get { return 0f; }
        }

        // RVA: 0x191CC0C
        public virtual float minHeight
        {
            get { return 0f; }
        }

        // RVA: 0x191CC14
        public virtual float preferredWidth
        {
            get { return cachedPreferredWidth; }
        }

        // RVA: 0x191CC1C
        public virtual float preferredHeight
        {
            get { return cachedPreferredHeight; }
        }

        // RVA: 0x191CC24
        public virtual int layoutPriority
        {
            get { return 0; }
        }

        // RVA: 0x191CC2C
        public virtual void CalculateLayoutInputHorizontal()
        {
            if (textView != null)
            {
                cachedPreferredWidth = textView.GetPreferredWidth(preferredWidthType);   // 0x191CCA4
            }
        }

        // RVA: 0x191CCBC
        public virtual void CalculateLayoutInputVertical()
        {
            if (textView != null)
            {
                cachedPreferredHeight = textView.GetPreferredHeight(preferredHeightType);   // 0x191CD34
            }
        }

        // RVA: 0x191CD4C
        public TextViewLayoutElement()
        {
        }
    }
}
