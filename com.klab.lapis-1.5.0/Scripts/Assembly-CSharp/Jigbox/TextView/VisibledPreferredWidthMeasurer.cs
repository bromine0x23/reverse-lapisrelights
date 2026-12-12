// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.VisibledPreferredWidthMeasurer
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  已还原：HasCache、Type、ctor、CalculateWidth(0x16891E8)、GetWidth(0x16892B8)。
//  GetWidth 说明：原函数内有一段仅作用于栈上缓冲区的状态记录（写入 0x83/0x97 后回读），
//  不参与 maxGlyphIndex / width / 返回值计算，本实现未复制该段无效代码。
// =============================================================================

using System;
using System.Collections.Generic;

using static Jigbox.TextView.MainRenderingElementPositionExtension;

namespace Jigbox.TextView
{
    public class VisibledPreferredWidthMeasurer : PreferredWidthMeasurer
    {
        protected static readonly MainRenderingElementPosition ElementPosition =
            MainRenderingElementPosition.LineHeadTail;

        protected int lastVisibleLength;

        public override bool HasCache
        {
            // RVA: 0x1689190
            get { return !IsCacheInvalid && property.VisibleLength == lastVisibleLength; }
        }

        public override PreferredWidthType Type
        {
            // RVA: 0x16891E0
            get { return PreferredWidthType.Visibled; }
        }

        // RVA: 0x1683940
        public VisibledPreferredWidthMeasurer(PreferredSizeMeasurer.PreferredSizeMeasurerProperty property)
            : base(property)
        {
            lastVisibleLength = property.VisibleLength;
        }

        // RVA: 0x16891E8
        public override void CalculateWidth(List<LineRenderingElements> renderingElements)
        {
            IsCacheInvalid = false;                          // 0x168922C
            lastVisibleLength = property.VisibleLength;      // 0x1689234–0x1689244（vtable slot 8）

            float width = 0f;                                // s8

            for (int i = 0; i < renderingElements.Count; i++)   // 0x168924C–0x1689298
            {
                float elementWidth = GetWidth(renderingElements[i]);   // 0x1689280
                if (elementWidth > width)                    // fcsel gt
                {
                    width = elementWidth;
                }
            }

            Value = width;                                   // 0x168929C (0x18)
        }

        // RVA: 0x16892B8
        protected float GetWidth(LineRenderingElements element)
        {
            int visibleLength = property.VisibleLength;      // 0x168931C

            if (visibleLength == -1)                         // 0x1689324
            {
                return element.Width;                        // 0x16893CC
            }

            int lastIndex = visibleLength - 1;               // w25
            int maxGlyphIndex = -1;                          // w26

            // 第一遍：扫描全部 zone/元素，取 GlyphIndex 最大且 <= visibleLength-1 的值
            foreach (ISplitDenyZone zone in element.Zones)   // 0x1689344–0x16893E8
            {
                foreach (MainRenderingElement renderingElement in zone.Elements)   // 0x16894D8–0x168962C
                {
                    int glyphIndex = renderingElement.GlyphIndex;   // 0x16895C8 (0x10)
                    if (glyphIndex > maxGlyphIndex && glyphIndex <= lastIndex)   // 0x16895CC–0x16895D4
                    {
                        maxGlyphIndex = glyphIndex;
                    }
                }
            }

            float width = 0f;                                // 0x1689814

            if (maxGlyphIndex == -1)                         // 0x1689810
            {
                return width;
            }

            int zonesCount = element.ZonesCount;             // 0x168981C (0x18)

            for (int zoneIndex = 0; zoneIndex < zonesCount; zoneIndex++)   // 0x168983C–0x1689A4C
            {
                ISplitDenyZone zone = element.ElementAt(zoneIndex);        // 0x1689848

                MainRenderingElementPosition zonePosition =
                    PositionAtIndex(ElementPosition, zoneIndex, zonesCount);   // 0x1689894

                int elementsCount = zone.ElementsCount;      // 0x1689974

                for (int elementIndex = 0; elementIndex < elementsCount; elementIndex++)   // 0x16898A8–0x1689A3C
                {
                    MainRenderingElement renderingElement = zone.ElementAt(elementIndex);   // 0x1689908

                    if (renderingElement.GlyphIndex > lastIndex)   // 0x1689994
                    {
                        continue;
                    }

                    MainRenderingElementPosition position =
                        PositionAtIndex(zonePosition, elementIndex, elementsCount);   // 0x1689988

                    if (renderingElement.GlyphIndex == maxGlyphIndex)   // 0x16899A4
                    {
                        // 0x16899B8：cinc w1, w27(=LineTail), ne
                        position = IsLineHead(position)
                            ? MainRenderingElementPosition.LineTail
                            : MainRenderingElementPosition.LineHeadTail;
                    }

                    width += renderingElement.Width(position);   // 0x16899C8
                }
            }

            return width;                                    // 0x1689A50
        }
    }
}
