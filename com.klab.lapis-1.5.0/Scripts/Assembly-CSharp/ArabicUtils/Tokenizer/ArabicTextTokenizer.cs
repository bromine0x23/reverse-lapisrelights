// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.Tokenizer.ArabicTextTokenizer (+ 嵌套 TokenizeInfo)
//  来源：Il2CppDumper 元数据 + libil2cpp.so / IsilDump（逐指令还原）
//  已还原：Tokenize(0x288D06C，含“重复 8 个 Read 直到 IsEnd”的外层循环)、
//          Read(0x288D33C)、ctor(0x288C9D8)、TokenizeInfo.Init(0x288D2F4)/Next(0x288D4EC)。
//  说明：Tokenize 末尾调用 ArabicTextDirectionModifier.Modify（已还原）。
// =============================================================================

using System.Collections.Generic;

namespace ArabicUtils.Tokenizer
{
    public abstract class ArabicTextTokenizer
    {
        private static TokenizeInfo tokenizeInfo;                                // 0x0
        private static List<Token> tokens;                                       // 0x18
        private static ArabicTokenizer arabicTokenizer;                          // 0x20
        private static ArabicNumberTokenizer arabicNumberTokenizer;              // 0x28
        private static LetterTokenizer letterTokenizer;                          // 0x30
        private static NumberTokenizer numberTokenizer;                          // 0x38
        private static WhiteSpaceTokenizer whiteSpaceTokenizer;                  // 0x40
        private static LeftBracketTokenizer leftBracketTokenizer;                // 0x48
        private static RightBracketTokenizer rightBracketTokenizer;              // 0x50
        private static OtherTextTokenizer otherTokeniezr;                        // 0x58

        protected int startIndex;   // 0x10
        protected int length;       // 0x14

        // RVA: 0x288D004
        public static List<Token> Tokens
        {
            get { return tokens; }
        }

        protected abstract TokenType Type { get; }

        protected abstract bool IsValid(char character);

        // RVA: 0x288D06C
        public static void Tokenize(string text)
        {
            tokenizeInfo.Init(text);      // 0x288D0CC
            tokens.Clear();               // 0x288D0EC

            // 0x288D0F4–0x288D29C：重复 8 次 Read，直到 tokenizeInfo.IsEnd
            while (!tokenizeInfo.IsEnd)
            {
                arabicTokenizer.Read();          // 0x288D114
                arabicNumberTokenizer.Read();    // 0x288D144
                letterTokenizer.Read();          // 0x288D174
                numberTokenizer.Read();          // 0x288D1A4
                whiteSpaceTokenizer.Read();      // 0x288D1D4
                leftBracketTokenizer.Read();     // 0x288D204
                rightBracketTokenizer.Read();    // 0x288D234
                otherTokeniezr.Read();           // 0x288D264
            }

            ArabicTextDirectionModifier.Modify(text, tokens);   // 0x288D2D8
        }

        // RVA: 0x288D33C
        protected bool Read()
        {
            startIndex = tokenizeInfo.Index;   // 0x288D3A0
            length = 0;                        // 0x288D3A4

            while (!tokenizeInfo.IsEnd)        // 0x288D414（IsEnd 0x12）
            {
                if (!IsValid(tokenizeInfo.Character))   // 0x288D3D8
                {
                    break;
                }

                length++;                      // 0x288D3E0–0x288D3E8
                tokenizeInfo.Next();           // 0x288D40C
            }

            if (length >= 1)                   // 0x288D43C
            {
                Token token = new Token(startIndex, length, Type);   // 0x288D4A4
                tokens.Add(token);             // 0x288D4C4
                return true;                   // 0x288D4C8
            }

            return false;                      // 0x288D4D0
        }

        // RVA: 0x288C9D8
        protected ArabicTextTokenizer()
        {
        }

        // RVA: 0x288D5D4
        static ArabicTextTokenizer()
        {
            tokenizeInfo = new TokenizeInfo();
            tokens = new List<Token>();
            arabicTokenizer = new ArabicTokenizer();
            arabicNumberTokenizer = new ArabicNumberTokenizer();
            letterTokenizer = new LetterTokenizer();
            numberTokenizer = new NumberTokenizer();
            whiteSpaceTokenizer = new WhiteSpaceTokenizer();
            leftBracketTokenizer = new LeftBracketTokenizer();
            rightBracketTokenizer = new RightBracketTokenizer();
            otherTokeniezr = new OtherTextTokenizer();
        }

        // ---------------------------------------------------------------------
        //  嵌套：分词游标
        // ---------------------------------------------------------------------
        protected struct TokenizeInfo
        {
            private string text;              // 0x0
            private int length;               // 0x8
            public int Index { get; private set; }    // 0xC
            public char Character { get; private set; } // 0x10
            public bool IsEnd { get; private set; }   // 0x12

            // RVA: 0x288D2F4
            public void Init(string text)
            {
                this.text = text;                        // 0x288D300
                length = text.Length;                    // 0x288D308–0x288D314
                Index = 0;                               // 0x288D314
                Character = text[0];                     // 0x288D320
                IsEnd = false;                           // 0x288D328
            }

            // RVA: 0x288D4EC
            public void Next()
            {
                int next = Index + 1;                    // 0x288D524
                Index = next;                            // 0x288D52C

                if (next < length)                       // 0x288D528–0x288D530
                {
                    Character = text[next];              // 0x288D540
                }
                else
                {
                    IsEnd = true;                        // 0x288D57C
                    Character = ArabicUtils.ArabicLetter.InvalidUnicodeCharacter;   // 0x288D580
                }
            }
        }
    }
}
