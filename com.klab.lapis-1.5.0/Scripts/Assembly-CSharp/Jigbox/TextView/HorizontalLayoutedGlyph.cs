// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.HorizontalLayout.HorizontalLayoutedGlyph
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  已还原：字段、自动属性、OffsetX/OffsetY、xMin/xMax/yMin/yMax、
//          yMinOffsetSpecialAdjusted/yMaxOffsetSpecialAdjusted、构造、
//          GetVertices(0x18166BC)、GetMirrorVertices(0x18167AC)。
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.TextView.HorizontalLayout
{
    public class HorizontalLayoutedGlyph : IHorizontalLayoutedElement
    {
        // RVA: 0x1816300 / 0x1816308
        public GlyphPlacement GlyphPlacement { get; private set; } // 0x10
        // RVA: 0x1816328 / 0x1816330
        public float TextLineOffsetX { get; set; }                   // 0x18
        // RVA: 0x1816338 / 0x1816340
        public float TextLineOffsetY { get; set; }                   // 0x1C
        // RVA: 0x1816348 / 0x1816350
        public float JustifyShiftOffsetX { get; set; }               // 0x20

        public float OffsetX
        {
            // RVA: 0x1816310
            get { return TextLineOffsetX + JustifyShiftOffsetX; }
        }

        public float OffsetY
        {
            // RVA: 0x1816320
            get { return TextLineOffsetY; }
        }

        public float xMin
        {
            // RVA: 0x1816358
            get { return GlyphPlacement.Glyph.xMin + TextLineOffsetX + JustifyShiftOffsetX; }
        }

        public float xMax
        {
            // RVA: 0x1816428
            get { return GlyphPlacement.Glyph.xMax + TextLineOffsetX + JustifyShiftOffsetX; }
        }

        public float yMin
        {
            // RVA: 0x18164F8
            get { return GlyphPlacement.Glyph.yMin + TextLineOffsetY; }
        }

        public float yMax
        {
            // RVA: 0x18165C0
            get { return GlyphPlacement.Glyph.yMax + TextLineOffsetY; }
        }

        public float yMinOffsetSpecialAdjusted
        {
            // RVA: 0x1816688
            get { return yMin; }
        }

        public float yMaxOffsetSpecialAdjusted
        {
            // RVA: 0x181668C
            get { return yMax; }
        }

        // RVA: 0x1816690
        public HorizontalLayoutedGlyph(GlyphPlacement glyphPlacement)
        {
            GlyphPlacement = glyphPlacement;
        }

        // RVA: 0x18166BC
        public void GetVertices(ref UIVertex[] vertices, float offsetY, Color color)
        {
            Glyph glyph = (Glyph)GlyphPlacement.Glyph;     // 0x1816718–0x1816758

            glyph.GetVertices(
                ref vertices,
                TextLineOffsetX + JustifyShiftOffsetX + GlyphPlacement.X,   // 0x181675C–0x1816778
                TextLineOffsetY + offsetY - GlyphPlacement.Y,               // 0x181675C–0x181677C
                color);                                                     // 0x18167A4（尾调用）
        }

        // RVA: 0x18167AC
        public void GetMirrorVertices(ref UIVertex[] vertices, float offsetY, Color color, float mirrorOffsetX)
        {
            Glyph glyph = (Glyph)GlyphPlacement.Glyph;     // 0x181680C–0x181684C

            glyph.GetMirrorVertices(
                ref vertices,
                TextLineOffsetX + JustifyShiftOffsetX + GlyphPlacement.X,   // 0x1816850–0x181686C
                TextLineOffsetY + offsetY - GlyphPlacement.Y,               // 0x1816850–0x1816870
                color,
                mirrorOffsetX);                                             // 0x181689C（尾调用）
        }
    }
}
