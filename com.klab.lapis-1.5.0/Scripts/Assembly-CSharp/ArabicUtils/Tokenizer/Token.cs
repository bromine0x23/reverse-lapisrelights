// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.Tokenizer.Token
//  来源：Il2CppDumper 元数据 + libil2cpp.so（ctor 0x288D594）
// =============================================================================

namespace ArabicUtils.Tokenizer
{
    public sealed class Token
    {
        public readonly int startIndex;   // 0x10
        public readonly int length;       // 0x14
        public readonly TokenType type;   // 0x18
        public bool isRightToLeft;        // 0x1C

        // RVA: 0x288D594
        public Token(int startIndex, int length, TokenType type)
        {
            this.startIndex = startIndex;
            this.length = length;
            this.type = type;
        }
    }
}
