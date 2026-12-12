// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.Tokenizer 的 8 个具体分词器
//  来源：Il2CppDumper 元数据 + libil2cpp.so / IsilDump（逐指令还原）
//  说明：为便于阅读，本文件集中放置 8 个精简子类（每个仅 Type/IsValid/ctor）。
//        IsValid 对应 RVA：Arabic 0x288DA8C、ArabicNumber 0x288C8C8、Letter 0x288DB94、
//        Number 0x288DC44、WhiteSpace 0x288DEC0、LeftBracket 0x288DAFC、
//        RightBracket 0x288DE28、Other 0x288DCF4。
// =============================================================================

namespace ArabicUtils.Tokenizer
{
    public sealed class ArabicTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288DA84（0）
            get { return TokenType.Arabic; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288DADC
            return ArabicLetter.IsArabicWithoutNumber(character);
        }

        // RVA: 0x288D778
        public ArabicTokenizer()
        {
        }
    }

    public sealed class ArabicNumberTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288C8C0（1）
            get { return TokenType.ArabicNumber; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288C928–0x288C95C
            return character >= ArabicLetter.ArabicDigitZero
                && character <= ArabicLetter.ArabicDigitNine;
        }

        // RVA: 0x288C970
        public ArabicNumberTokenizer()
        {
        }
    }

    public sealed class LetterTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288DB8C（2）
            get { return TokenType.Letter; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288DBF0–0x288DC2C：!IsArabic && Char.IsLetter
            return !ArabicLetter.IsArabic(character) && char.IsLetter(character);
        }

        // RVA: 0x288D7E0
        public LetterTokenizer()
        {
        }
    }

    public sealed class NumberTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288DC3C（3）
            get { return TokenType.Number; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288DCA0–0x288DCDC：!IsArabic && Char.IsNumber
            return !ArabicLetter.IsArabic(character) && char.IsNumber(character);
        }

        // RVA: 0x288D848
        public NumberTokenizer()
        {
        }
    }

    public sealed class WhiteSpaceTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288DEB8（4）
            get { return TokenType.WhiteSpace; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288DF10
            return char.IsWhiteSpace(character);
        }

        // RVA: 0x288D8B0
        public WhiteSpaceTokenizer()
        {
        }
    }

    public sealed class LeftBracketTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288DAF4（5）
            get { return TokenType.LeftBracket; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288DB60
            return BracketTable.IsLeftBracket(character);
        }

        // RVA: 0x288D918
        public LeftBracketTokenizer()
        {
        }
    }

    public sealed class RightBracketTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288DE20（6）
            get { return TokenType.RightBracket; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288DE8C
            return BracketTable.IsRightBracket(character);
        }

        // RVA: 0x288D980
        public RightBracketTokenizer()
        {
        }
    }

    public sealed class OtherTextTokenizer : ArabicTextTokenizer
    {
        protected override TokenType Type
        {
            // RVA: 0x288DCEC（7）
            get { return TokenType.Other; }
        }

        protected override bool IsValid(char character)
        {
            // 0x288DCF4–0x288DE18
            if (ArabicLetter.IsArabic(character)) return false;
            if (char.IsLetter(character)) return false;
            if (char.IsNumber(character)) return false;
            if (char.IsWhiteSpace(character)) return false;
            return !BracketTable.IsBracket(character);
        }

        // RVA: 0x288D9E8
        public OtherTextTokenizer()
        {
        }
    }
}
