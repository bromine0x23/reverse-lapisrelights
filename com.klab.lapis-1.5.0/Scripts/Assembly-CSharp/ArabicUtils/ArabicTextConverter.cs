// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.ArabicTextConverter
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：Convert(0x1CCB6C8)、ConvertMirrorLTR(0x1CCBE38)、
//          AppendArabic(0x1CCB948)、AppendBracket(0x1CCBB50)、
//          Append(0x1CCBC98)、Insert(0x1CCBD64)、cctor(0x1CCC454)。
// =============================================================================

using System.Text;
using ArabicUtils.Tokenizer;

namespace ArabicUtils
{
    public static class ArabicTextConverter
    {
        private static StringBuilder builder;   // 0x0

        // RVA: 0x1CCC454
        static ArabicTextConverter()
        {
            builder = new StringBuilder();
        }

        // RVA: 0x1CCB6C8
        public static string Convert(string source)
        {
            if (string.IsNullOrEmpty(source))     // 0x1CCB70C
            {
                return source;                    // 0x1CCB728
            }

            ArabicTextTokenizer.Tokenize(source); // 0x1CCB754

            builder.Length = 0;                   // 0x1CCB7DC

            int lastLength = 0;                   // w21
            var tokens = ArabicTextTokenizer.Tokens;   // 0x1CCB7A8

            for (int i = 0; i < tokens.Count; i++)     // 0x1CCB7E8–0x1CCB8FC
            {
                Token token = tokens[i];               // 0x1CCB810

                if (token.type == TokenType.LeftBracket || token.type == TokenType.RightBracket)   // 0x1CCB81C–0x1CCB824
                {
                    if (token.isRightToLeft)           // 0x1CCB82C
                    {
                        AppendBracket(source, token);  // 0x1CCB850
                    }
                    else
                    {
                        Insert(source, token, lastLength);   // 0x1CCB8EC
                    }
                }
                else if (token.type == TokenType.Arabic)   // 0x1CCB858
                {
                    AppendArabic(source, token);       // 0x1CCB87C
                }
                else if (token.isRightToLeft)          // 0x1CCB888
                {
                    Append(source, token);             // 0x1CCB8AC
                }
                else
                {
                    Insert(source, token, lastLength); // 0x1CCB8EC
                }

                lastLength = builder.Length;           // 0x1CCB8C8
            }

            return builder.ToString();                 // 0x1CCB940
        }

        // RVA: 0x1CCBE38
        public static string ConvertMirrorLTR(string source)
        {
            builder.Length = 0;                        // 0x1CCBEA8

            for (int i = 0; i < source.Length; i++)    // 0x1CCBEB0–0x1CCBF28
            {
                builder.Insert(0, source[i]);          // 0x1CCBF0C
            }

            return builder.ToString();                 // 0x1CCBF60
        }

        // RVA: 0x1CCB948
        private static void AppendArabic(string source, Token token)
        {
            string text = PresentationFormConverter.GetPresentationFormText(source, token);   // 0x1CCB9B8
            int length = text.Length;                  // 0x1CCB9C0

            if (length == 0)
            {
                return;
            }

            ArabicFormSet current = ArabicTable.GetFormSet(text[0]);   // 0x1CCBA08
            ArabicFormSet previous = null;             // x23

            for (int i = 0; i < length; i++)           // 0x1CCBA28–0x1CCBB2C
            {
                int nextIndex = i + 1;
                ArabicFormSet next = nextIndex < length
                    ? ArabicTable.GetFormSet(text[nextIndex])   // 0x1CCBA68
                    : null;

                if (current != null)                   // 0x1CCBA80
                {
                    char form = PresentationFormConverter.ModifyForm(previous, current, next);   // 0x1CCBAC8
                    builder.Append(form);              // 0x1CCBB18
                }
                else
                {
                    builder.Append(text[i]);           // 0x1CCBB18（原字符路径）
                }

                previous = current;
                current = next;
            }
        }

        // RVA: 0x1CCBB50
        private static void AppendBracket(string source, Token token)
        {
            if (token.type == TokenType.LeftBracket)   // 0x1CCBBA0
            {
                builder.Append(BracketTable.GetRightBracket(source[token.startIndex]));   // 0x1CCBC08/0x1CCBC90
            }
            else
            {
                builder.Append(BracketTable.GetLeftBracket(source[token.startIndex]));    // 0x1CCBC70/0x1CCBC90
            }
        }

        // RVA: 0x1CCBC98
        private static void Append(string source, Token token)
        {
            int start = token.startIndex;              // 0x1CCBDDC
            int end = start + token.length;            // 0x1CCBDE0

            for (int i = start; i < end; i++)          // 0x1CCBCE4–0x1CCBD48
            {
                builder.Append(source[i]);             // 0x1CCBD3C
            }
        }

        // RVA: 0x1CCBD64
        private static void Insert(string source, Token token, int insertIndex)
        {
            int start = token.startIndex;              // 0x1CCBDAC
            int end = start + token.length;            // 0x1CCBDB0

            for (int i = start; i < end; i++)          // 0x1CCBDB4–0x1CCBE1C
            {
                builder.Insert(insertIndex, source[i]);   // 0x1CCBE10
            }
        }
    }
}
