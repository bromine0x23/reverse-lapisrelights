// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView.HorizontalAlignmentCalculator
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（逐指令还原）
//  已还原：Apply(0x1813408)、ZeroFillGlyphCalculator(0x1813A64)、
//          SelectLineCalculator(0x18135DC)、SelectGlyphCalculator(0x1813894)、
//          GetGlyphType(0x1813AD0)、AutoSplitter(0x1813C14)、
//          InterWordSplitter(0x18140A4)、InterCharacterSplitter(0x18144A0)。
//  JustifyGlyphCalculatorGenerator(0x1813944) 及其 lambda(0x1814888) 已还原。
//  GlyphType 枚举成员名按 dump 修正为 Space/AlphaNum/Other。
// =============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Jigbox.TextView
{
    public class HorizontalAlignmentCalculator
    {
        protected enum GlyphType
        {
            Space = 0,
            AlphaNum = 1,
            Other = 2
        }

        // RVA: 0x1813408
        public static void Apply(List<TextLine> textLines, TextAlign align, TextJustify justify, float width)
        {
            Action<TextLine, float> lineCalculator = SelectLineCalculator(align);          // 0x1813464
            Action<TextLine, float> glyphCalculator = SelectGlyphCalculator(align, justify); // 0x1813474

            foreach (TextLine line in textLines)
            {
                float free = Math.Max(width - line.LineWidth(), 0f);   // 0x18134E0–0x181350C
                lineCalculator(line, free);                            // 0x1813524
                glyphCalculator(line, free);                           // 0x181353C
            }
        }

        // RVA: 0x1813A64
        protected static void ZeroFillGlyphCalculator(TextLine input, float width)
        {
            GlyphPlacement[] glyphs = input.PlacedGlyphs;   // 0x1813A70

            for (int i = 0; i < glyphs.Length; i++)
            {
                glyphs[i].JustifyShiftOffsetX = 0f;         // 0x1813A9C (GlyphPlacement+0x30)
            }
        }

        // RVA: 0x18135DC
        // 委托目标：<>c.<SelectLineCalculator>b__1_0/b__1_1/b__1_2/b__1_3
        // （0x1814820 / 0x1814838 / 0x1814858 / 0x1814870，均为 "textLine.LineX = …"）
        protected static Action<TextLine, float> SelectLineCalculator(TextAlign align)
        {
            switch (align)
            {
                case TextAlign.Center:                        // case 1 → b__1_1
                    return (textLine, remainingWidth) => textLine.LineX = remainingWidth * 0.5f;

                case TextAlign.Right:                         // case 2 → b__1_2
                    return (textLine, remainingWidth) => textLine.LineX = remainingWidth;

                case TextAlign.Left:                          // case 0 → b__1_0
                case TextAlign.Justify:                       // case 3 → b__1_0
                case TextAlign.JustifyAll:                    // case 4 → b__1_0
                    return (textLine, remainingWidth) => textLine.LineX = 0f;

                default:                                      // default → b__1_3
                    return (textLine, remainingWidth) => textLine.LineX = 0f;
            }
        }

        // RVA: 0x1813894
        protected static Action<TextLine, float> SelectGlyphCalculator(TextAlign align, TextJustify justify)
        {
            if (align < TextAlign.Justify)          // 0x18138D0: subs w8, w20, #3 / b.lo
            {
                return ZeroFillGlyphCalculator;     // 0x18138E0 分支（静态方法委托）
            }

            // 0x18138D8–0x1813940：Justify / JustifyAll → 生成分布对齐计算器
            return JustifyGlyphCalculatorGenerator(align == TextAlign.JustifyAll, justify);
        }

        // RVA: 0x1813AD0
        protected static GlyphType GetGlyphType(IGlyph glyph)
        {
            if (glyph.IsWhiteSpaceOrControl)          // 0x1813B70（IGlyph 槽 6）
            {
                return GlyphType.Space;
            }

            if (glyph is Glyph textGlyph)             // 0x1813BC4
            {
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(textGlyph.Character); // 0x1813BF0

                if (category < UnicodeCategory.TitlecaseLetter)   // 0x1813BFC cmp #2 / b.lo
                {
                    return GlyphType.AlphaNum;
                }

                // 0x1813C04/0x1813C08：DecimalDigitNumber → Word，否则 Other
                return category == UnicodeCategory.DecimalDigitNumber ? GlyphType.AlphaNum : GlyphType.Other;
            }

            return GlyphType.Other;                   // 0x1813BB4
        }

        // RVA: 0x1813944（lambda：<>c__DisplayClass4_0.<JustifyGlyphCalculatorGenerator>b__0，0x1814888）
        protected static Action<TextLine, float> JustifyGlyphCalculatorGenerator(bool isJusfifyAll, TextJustify justify)
        {
            // 0x18139B0–0x18139F8：按 justify 选择 splitter
            Func<IEnumerable<GlyphPlacement>, IList<IList<GlyphPlacement>>> splitter;
            switch (justify)
            {
                case TextJustify.InterWord:      // 0x18139D4
                    splitter = InterWordSplitter;
                    break;
                case TextJustify.InterCharacter: // 0x18139E8
                    splitter = InterCharacterSplitter;
                    break;
                default:                         // 0x18139C0
                    splitter = AutoSplitter;
                    break;
            }

            // 0x1813A10–0x1813A5C：new Action<TextLine,float>(闭包方法)
            return (input, width) =>
            {
                if (!isJusfifyAll && input.IsLastLine)   // 0x18148E4–0x181496C（0x20 = IsLastLine）
                {
                    ZeroFillGlyphCalculator(input, width);   // 0x18149E4
                    return;
                }

                IList<IList<GlyphPlacement>> groups = splitter(input.PlacedGlyphs);   // 0x18148F0–0x1814908

                if (groups.Count <= 1)                   // 0x181498C
                {
                    ZeroFillGlyphCalculator(input, width);
                    return;
                }

                float step = width / (groups.Count - 1);  // 0x1814A3C–0x1814A4C

                for (int i = 0; i < groups.Count; i++)    // 0x1814A54–0x1814AC4
                {
                    float shift = step * i;               // 0x1814BB0
                    foreach (GlyphPlacement placement in groups[i])   // 0x1814C14–0x1814C74
                    {
                        placement.JustifyShiftOffsetX = shift;        // 0x1814C7C (0x30)

                        foreach (GlyphPlacement sub in placement.SubGlyphPlacements)  // 0x1814C80–0x1814D00
                        {
                            sub.JustifyShiftOffsetX = shift;          // 0x1814CFC
                        }
                    }
                }
            };
        }

        // RVA: 0x1813C14
        protected static IList<IList<GlyphPlacement>> AutoSplitter(IEnumerable<GlyphPlacement> glyphPlacements)
        {
            IList<IList<GlyphPlacement>> result = new List<IList<GlyphPlacement>>();   // 0x1813C78
            List<GlyphPlacement> current = new List<GlyphPlacement>();                 // 0x1813C9C
            bool flagA = true;    // w28
            bool flagB = true;    // w24

            foreach (GlyphPlacement placement in glyphPlacements)
            {
                if (!placement.IsMainGlyph)        // 0x1813DF8 (0x24)
                {
                    continue;
                }

                switch (GetGlyphType(placement.Glyph))     // 0x1813E04
                {
                    case GlyphType.Space:                  // 0x1813E3C
                        current.Add(placement);            // 0x1813E48 / 0x1813EE4
                        if (!flagA)
                        {
                            flagB = false;                 // 0x1813EE8–0x1813EEC
                        }
                        break;

                    case GlyphType.AlphaNum:               // 0x1813E2C
                        if (!flagB)
                        {
                            result.Add(current);           // 0x1813E80
                            current = new List<GlyphPlacement>();
                            current.Add(placement);        // 0x1813EBC
                        }
                        else
                        {
                            current.Add(placement);        // 0x1813EA4
                        }

                        flagA = false;                     // 0x1813EC0
                        flagB = true;
                        break;

                    default:                               // GlyphType.Other, 0x1813E1C
                        if (flagA)
                        {
                            current.Add(placement);        // 0x1813F30–0x1813F44
                        }
                        else
                        {
                            result.Add(current);           // 0x1813F0C
                            current = new List<GlyphPlacement>();
                            current.Add(placement);        // 0x1813F44
                        }

                        flagA = false;                     // 0x1813F48
                        flagB = false;                     // 0x1813F4C
                        break;
                }
            }

            result.Add(current);      // 0x1813FE4
            return result;            // 0x1813FE8
        }

        // RVA: 0x18140A4
        protected static IList<IList<GlyphPlacement>> InterWordSplitter(IEnumerable<GlyphPlacement> glyphPlacements)
        {
            IList<IList<GlyphPlacement>> result = new List<IList<GlyphPlacement>>();   // 0x1814108
            List<GlyphPlacement> current = new List<GlyphPlacement>();                 // 0x181412C
            bool flagA = true;   // w27
            bool flagB = true;   // w24

            foreach (GlyphPlacement placement in glyphPlacements)
            {
                if (!placement.IsMainGlyph)     // 0x1814294
                {
                    continue;
                }

                switch (GetGlyphType(placement.Glyph))     // 0x18142A0
                {
                    case GlyphType.Space:                  // 0x18142B8
                        current.Add(placement);
                        if (!flagA)
                        {
                            flagB = false;                 // 0x18142F0–0x18142F4
                        }
                        break;

                    default:                               // AlphaNum / Other，0x18142FC
                        if (flagB)
                        {
                            current.Add(placement);        // 0x1814350–0x181435C
                        }
                        else
                        {
                            result.Add(current);           // 0x1814324
                            current = new List<GlyphPlacement>();
                            current.Add(placement);        // 0x181435C
                        }

                        flagA = false;                     // 0x1814360
                        break;
                }
            }

            result.Add(current);      // 0x18143F8
            return result;
        }

        // RVA: 0x18144A0
        protected static IList<IList<GlyphPlacement>> InterCharacterSplitter(IEnumerable<GlyphPlacement> glyphPlacements)
        {
            IList<IList<GlyphPlacement>> result = new List<IList<GlyphPlacement>>();   // 0x18144F8–0x1814504

            foreach (GlyphPlacement placement in glyphPlacements)
            {
                if (!placement.IsMainGlyph)      // 0x1814678
                {
                    continue;
                }

                // 0x1814680–0x18146B8：每个主字形单独一组
                List<GlyphPlacement> group = new List<GlyphPlacement>();
                group.Add(placement);
                result.Add(group);
            }

            return result;      // 0x18146F4
        }

        // RVA: 0x18147AC
        public HorizontalAlignmentCalculator()
        {
        }
    }
}
