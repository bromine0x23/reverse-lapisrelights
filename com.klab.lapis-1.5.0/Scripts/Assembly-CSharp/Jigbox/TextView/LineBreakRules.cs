// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.TextView 换行规则与 TextSourceBuilder
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System.Collections.Generic;
using System.Globalization;

namespace Jigbox.TextView
{
    public abstract class LineBreakRuleCJK : LineBreakRule
    {
        protected HashSet<char> notAllowedAtBeginOfLine; // 0x10
        protected HashSet<char> notAllowedAtEndOfLine;   // 0x18
        protected HashSet<char> notAllowedWrapPunctuation; // 0x20

        // RVA: 0x1819EBC
        protected LineBreakRuleCJK()
        {
            // StringLiteral_12227–12229
            notAllowedAtBeginOfLine = new HashSet<char>(")]>}’”");
            notAllowedAtEndOfLine = new HashSet<char>("([<{‘“");
            notAllowedWrapPunctuation = new HashSet<char>(".,;:!?'\"-/");
        }

        // RVA: 0x1819FAC
        public override bool IsNotAllowAtBeginOfLine(IGlyph g)
        {
            return g is Glyph glyph && notAllowedAtBeginOfLine.Contains(glyph.Character);
        }

        // RVA: 0x181A060
        public override bool IsNotAllowAtEndOfLine(IGlyph g)
        {
            return g is Glyph glyph && notAllowedAtEndOfLine.Contains(glyph.Character);
        }

        // RVA: 0x181A114
        public override bool CanWrap(IGlyph firstLineTailGlyph, IGlyph secondLineBeginGlyph)
        {
            return CanWrapInternal(firstLineTailGlyph) || CanWrapInternal(secondLineBeginGlyph);
        }

        // RVA: 0x181A164
        protected virtual bool CanWrapInternal(IGlyph g)
        {
            if (g is InlineImageGlyph) return true;
            char c = ((Glyph)g).Character;
            // 0x181A25C–0x181A274: 0x103 对应类别 0、1、8。
            switch (char.GetUnicodeCategory(c))
            {
                case UnicodeCategory.UppercaseLetter:
                case UnicodeCategory.LowercaseLetter:
                case UnicodeCategory.DecimalDigitNumber:
                    return false;
            }
            return !notAllowedWrapPunctuation.Contains(c) && !ArabicUtils.ArabicLetter.IsArabic(c);
        }
    }

    public class LineBreakRuleJapanese : LineBreakRuleCJK
    {
        private static readonly HashSet<char> canBurasageChars; // 0x0

        // RVA: 0x1819DB0
        public LineBreakRuleJapanese()
        {
            notAllowedAtBeginOfLine.UnionWith(")]｝）〕〉》」』】〙〗〟’”｠»ヽヾーァィゥェォッャュョヮヵヶぁぃぅぇぉっゃゅょゎゕゖㇰㇱㇲㇳㇴㇵㇶㇷㇸㇹㇺㇻㇼㇽㇾㇿ々〻‐゠–〜?!！？‼⁇⁈⁉、・:;,。.");
            notAllowedAtEndOfLine.UnionWith("([｛（〔〈《「『【〘〖〝‘“｟«");
        }

        // RVA: 0x181A328
        public override bool CanBurasage(IGlyph g)
        {
            return g is Glyph glyph && canBurasageChars.Contains(glyph.Character);
        }

        // RVA: 0x181A3FC
        static LineBreakRuleJapanese()
        {
            canBurasageChars = new HashSet<char>("、。");
        }
    }

    public class LineBreakRuleKorean : LineBreakRuleCJK
    {
        // RVA: 0x1819D0C
        public LineBreakRuleKorean()
        {
            notAllowedAtBeginOfLine.UnionWith("!%),.:;?]}¢°’\"†‡℃〆〈《「『〕！％），．：；？］｝’”");
            notAllowedAtEndOfLine.UnionWith("$([\\{£¥‘\"々〇〉》」〔＄（［｛｠￥￦ #‘“");
            notAllowedWrapPunctuation.UnionWith("…～");
        }
    }

    public class LineBreakRuleSimplifiedChinese : LineBreakRuleCJK
    {
        // RVA: 0x1819BFC
        public LineBreakRuleSimplifiedChinese()
        {
            notAllowedAtBeginOfLine.UnionWith("!%),.:;?]}¢°·’\"\"†‡›℃∶、。〃〆〕〗〞﹚﹜！＂％＇），．：；？！］｝～");
            notAllowedAtEndOfLine.UnionWith("$(£¥·‘\"〈《「『【〔〖〝﹙﹛＄（．［｛￡￥");
        }
    }

    public class LineBreakRuleTraditionalChinese : LineBreakRuleCJK
    {
        // RVA: 0x1819C84
        public LineBreakRuleTraditionalChinese()
        {
            notAllowedAtBeginOfLine.UnionWith("!),.:;?]}¢·–— ’\"•\" 、。〆〞〕〉》」︰︱︲︳﹐﹑﹒\uFE53﹔﹕﹖﹘﹚﹜！），．：；？︶︸︺︼︾﹀﹂﹗］｜｝､");
            notAllowedAtEndOfLine.UnionWith("([{£¥‘\"‵〈《「『〔〝︴﹙﹛（｛︵︷︹︻︽︿﹁﹃﹏");
        }
    }

    public class TextSourceBuilder
    {
        private List<TextRun> chunks; // 0x10

        // RVA: 0x1687578
        public TextSourceBuilder Add(TextRun chunk)
        {
            chunks.Add(chunk);
            return this;
        }

        // RVA: 0x16875E8
        public TextSource ToTextSource()
        {
            return new TextSource(chunks.ToArray(), string.Empty);
        }

        // RVA: 0x168768C
        public TextSourceBuilder()
        {
            chunks = new List<TextRun>();
        }
    }
}
