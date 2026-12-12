// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.PresentationFormConverter
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：GetPresentationFormText(0x1CCBF68)、LigatureLamAlef(0x1CCCF88)、
//          IsFinal(0x1CCCFE8)、IsInitial(0x1CCD038)、IsMediall(0x1CCD090)、
//          cctor(0x1CCD0C8)。
//  已还原：ModifyForm(0x1CCC200)。
// =============================================================================

using System.Text;
using ArabicUtils.Tokenizer;

namespace ArabicUtils
{
    public static class PresentationFormConverter
    {
        private static StringBuilder arabicBuilder;   // 0x0

        // RVA: 0x1CCD0C8
        static PresentationFormConverter()
        {
            arabicBuilder = new StringBuilder();
        }

        // RVA: 0x1CCBF68
        public static string GetPresentationFormText(string source, Token token)
        {
            arabicBuilder.Length = 0;                       // 0x1CCBFE8

            int start = token.startIndex;                   // 0x1CCBFF8 (0x10)
            int end = start + token.length;                 // 0x1CCBFFC (0x14)
            char previous = ArabicLetter.InvalidUnicodeCharacter;   // 0x1CCC044

            for (int i = start; i < end; i++)               // 0x1CCC018–0x1CCC1AC
            {
                char character = source[i];                 // 0x1CCC054

                if (ShaklTable.IsShakl(character))          // 0x1CCC080
                {
                    continue;
                }

                char form = ArabicTable.GetPresentationForm(character);   // 0x1CCC0A4
                char converted = form;

                if (previous == '\uFEDD')                   // 0x1CCC0AC（Lam）
                {
                    char ligature = LigatureLamAlef(form);  // 0x1CCC0D0–0x1CCC120（内联 switch）

                    if (ligature != form)                   // 0x1CCC124
                    {
                        arabicBuilder.Remove(arabicBuilder.Length - 1, 1);   // 0x1CCC168
                        converted = ligature;
                    }
                }

                arabicBuilder.Append(converted);            // 0x1CCC19C
                previous = converted;                       // 0x1CCC1A0
            }

            return arabicBuilder.ToString();                // 0x1CCC1F8
        }

        // RVA: 0x1CCCF88
        public static char LigatureLamAlef(char character)
        {
            switch (character)
            {
                case '\uFE81': return '\uFEF5';
                case '\uFE83': return '\uFEF7';
                case '\uFE87': return '\uFEF9';
                case '\uFE8D': return '\uFEFB';
                default: return character;
            }
        }

        // RVA: 0x1CCCFE8
        public static bool IsFinal(ArabicFormSet prev, ArabicFormSet current, ArabicFormSet next)
        {
            if (prev == null)                    // 0x1CCCFEC
            {
                return false;
            }

            if (!current.hasFinal)               // 0x1CCCFF8
            {
                return false;
            }

            if (!prev.hasInitialAndMedial)       // 0x1CCD000
            {
                return false;
            }

            if (next == null)                    // 0x1CCD008
            {
                return true;
            }

            if (!current.hasInitialAndMedial)    // 0x1CCD00C
            {
                return true;
            }

            return !next.hasFinal;               // 0x1CCD014
        }

        // RVA: 0x1CCD038
        public static bool IsInitial(ArabicFormSet prev, ArabicFormSet current, ArabicFormSet next)
        {
            if (!current.hasInitialAndMedial)    // 0x1CCD03C
            {
                return false;
            }

            if (prev != null && prev.hasInitialAndMedial)   // 0x1CCD054
            {
                return false;
            }

            if (next == null)                    // 0x1CCD050 / 0x1CCD060
            {
                return false;
            }

            return next.hasInitialAndMedial || next.hasFinal;   // 0x1CCD064–0x1CCD070
        }

        // RVA: 0x1CCD090
        public static bool IsMediall(ArabicFormSet prev, ArabicFormSet current, ArabicFormSet next)
        {
            if (prev == null)                    // 0x1CCD094
            {
                return false;
            }

            if (!current.hasInitialAndMedial)    // 0x1CCD098
            {
                return false;
            }

            if (next == null)                    // 0x1CCD0A0
            {
                return false;
            }

            if (!prev.hasInitialAndMedial)       // 0x1CCD0A4
            {
                return false;
            }

            return next.hasFinal;                // 0x1CCD0AC
        }

        // RVA: 0x1CCC200
        public static char ModifyForm(ArabicFormSet prev, ArabicFormSet current, ArabicFormSet next)
        {
            if (IsFinal(prev, current, next))       // 0x1CCC26C
            {
                return (char)current.final;         // +0x14
            }

            if (IsInitial(prev, current, next))     // 0x1CCC2A4
            {
                return (char)current.initial;       // +0x18
            }

            if (IsMediall(prev, current, next))     // 0x1CCD2DC
            {
                return (char)current.medial;        // +0x1C
            }

            return (char)current.isolated;          // +0x10
        }
    }
}
