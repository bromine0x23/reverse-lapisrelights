// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.Tokenizer.TokenType / Token
//  来源：Il2CppDumper 元数据 + libil2cpp.so
// =============================================================================

namespace ThaiUtils.Tokenizer
{
    public enum TokenType
    {
        NeedLayout = 0,
        Plain = 1
    }

    public sealed class Token
    {
        public readonly int startIndex;   // 0x10
        public readonly int length;       // 0x14
        public readonly TokenType type;   // 0x18

        // RVA: 0x144BC98
        public Token(int startIndex, int length, TokenType type)
        {
            this.startIndex = startIndex;
            this.length = length;
            this.type = type;
        }
    }
}
