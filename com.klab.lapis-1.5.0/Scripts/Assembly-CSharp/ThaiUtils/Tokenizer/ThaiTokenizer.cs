// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.Tokenizer.ThaiTokenizer (+ 嵌套 TokenizeInfo)
//  来源：Il2CppDumper 元数据 + libil2cpp.so / IsilDump（逐指令还原）
//  已还原：Tokenize(0x144B348)、GetTokenTypeByCurrentCharacter(0x144BBA4)、
//          ctor(0x144BCD8)、TokenizeInfo.Init(0x144BB5C)/Next(0x144BC40)。
//  依赖：ThaiTable.IsLayoutNeeded（ThaiTable.CreateTable 尚未还原）。
// =============================================================================

using System.Collections.Generic;

namespace ThaiUtils.Tokenizer
{
    public static class ThaiTokenizer
    {
        private static TokenizeInfo tokenizeInfo;   // 0x0
        private static List<Token> tokens;          // 0x18

        // RVA: 0x144BAF4
        public static List<Token> Tokens
        {
            get { return tokens; }
        }

        // RVA: 0x144B348
        public static void Tokenize(string text)
        {
            tokens.Clear();                       // 0x144B3C8

            if (System.String.IsNullOrEmpty(text))   // 0x144B3D4
            {
                return;
            }

            tokenizeInfo.Init(text);              // 0x144B41C

            TokenType currentType = GetTokenTypeByCurrentCharacter();   // 0x144B420
            tokenizeInfo.Next();                  // 0x144B434

            int tokenStart = 0;                   // w25
            int tokenLength = 1;                  // w26

            while (!tokenizeInfo.IsEnd)           // 0x144B52C–0x144B530
            {
                TokenType type = GetTokenTypeByCurrentCharacter();   // 0x144B464

                if (type != currentType)          // 0x144B468
                {
                    tokens.Add(new Token(tokenStart, tokenLength, currentType));   // 0x144B4C4
                    tokenStart += tokenLength;    // 0x144B4C8
                    currentType = type;           // 0x144B4CC
                    tokenLength = 0;              // 0x144B4D0
                }

                tokenizeInfo.Next();              // 0x144B4F4
                tokenLength++;                    // 0x144B4F8
            }

            tokens.Add(new Token(tokenStart, tokenLength, currentType));   // 0x144B594（尾调用）
        }

        // RVA: 0x144BBA4
        private static TokenType GetTokenTypeByCurrentCharacter()
        {
            char character = tokenizeInfo.Character;   // 0x144BC08 (0x10)

            return ThaiTable.IsLayoutNeeded(character)
                ? TokenType.NeedLayout
                : TokenType.Plain;                     // 0x144BC28–0x144BC34
        }

        // RVA: 0x144BCD8
        static ThaiTokenizer()
        {
            tokenizeInfo = new TokenizeInfo();
            tokens = new List<Token>();
        }

        // ---------------------------------------------------------------------
        //  嵌套：分词游标
        // ---------------------------------------------------------------------
        private struct TokenizeInfo
        {
            private string text;               // 0x0
            private int length;                // 0x8
            public int Index { get; private set; }     // 0xC
            public char Character { get; private set; }// 0x10
            public bool IsEnd { get; private set; }    // 0x12

            // RVA: 0x144BB5C
            public void Init(string text)
            {
                this.text = text;
                length = text.Length;
                Index = 0;
                Character = text[0];
                IsEnd = false;
            }

            // RVA: 0x144BC40
            public void Next()
            {
                int next = Index + 1;      // 0x144BC54
                Index = next;              // 0x144BC5C

                if (next < length)         // 0x144BC58–0x144BC60
                {
                    Character = text[next];    // 0x144BC70
                }
                else
                {
                    Character = '\0';          // 0x144BC80
                    IsEnd = true;              // 0x144BC84
                }
            }
        }
    }
}
