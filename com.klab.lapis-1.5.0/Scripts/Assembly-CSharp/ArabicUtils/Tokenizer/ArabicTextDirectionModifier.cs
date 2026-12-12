// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.Tokenizer.ArabicTextDirectionModifier
//  来源：Il2CppDumper 元数据 + libil2cpp.so / IsilDump（逐指令还原）
//  已还原：cctor(0x288CF60)、Modify(0x288C9E0)、ChangeDirection(0x288CB40)、
//          ModifyPairedBracketLTR(0x288CBDC)。
// =============================================================================

using System.Collections.Generic;

namespace ArabicUtils.Tokenizer
{
    public static class ArabicTextDirectionModifier
    {
        private static List<char> brackets;        // 0x0
        private static List<int> bracketIndices;   // 0x8

        // RVA: 0x288CF60
        static ArabicTextDirectionModifier()
        {
            brackets = new List<char>();
            bracketIndices = new List<int>();
        }

        // RVA: 0x288C9E0
        public static void Modify(string text, List<Token> tokens)
        {
            bool inLtrRun = false;   // w26
            int runStart = 0;        // w22

            for (int i = 0; i < tokens.Count; i++)   // 0x288CA24–0x288CAF8
            {
                Token token = tokens[i];             // 0x288CA6C

                switch (token.type)                  // 0x288CA74（跳转表 0x302EEE4）
                {
                    case TokenType.Arabic:           // 0x288CA8C
                        inLtrRun = false;
                        token.isRightToLeft = true;
                        break;

                    case TokenType.ArabicNumber:     // 0x288CAA8
                        inLtrRun = false;
                        token.isRightToLeft = false;
                        break;

                    case TokenType.Letter:           // 0x288CAB4
                        token.isRightToLeft = false;
                        if (inLtrRun)                // 0x288CAB8
                        {
                            ChangeDirection(tokens, i, runStart);   // 0x288CAE0
                        }

                        inLtrRun = true;             // 0x288CAE4
                        runStart = i;                // 0x288CAE8
                        break;

                    case TokenType.Number:           // 0x288CA98
                        token.isRightToLeft = false;
                        if (inLtrRun)                // 0x288CA9C
                        {
                            ChangeDirection(tokens, i, runStart);   // 0x288CAE0
                            runStart = i;            // 0x288CAE8
                        }

                        break;

                    default:                         // 0x288CA90（WhiteSpace/括号/Other）
                        token.isRightToLeft = true;
                        break;
                }
            }

            ModifyPairedBracketLTR(text, tokens);   // 0x288CB38
        }

        // RVA: 0x288CB40
        private static void ChangeDirection(List<Token> tokens, int currentIndex, int targetIndex)
        {
            if (currentIndex <= targetIndex)   // 0x288CB80
            {
                return;
            }

            for (int i = currentIndex; i > targetIndex; i--)   // 0x288CB94–0x288CBC4
            {
                tokens[i].isRightToLeft = false;               // 0x288CBC0
            }
        }

        // RVA: 0x288CBDC
        private static void ModifyPairedBracketLTR(string text, List<Token> tokens)
        {
            brackets.Clear();          // 0x288CC60
            bracketIndices.Clear();    // 0x288CC80

            for (int i = 0; i < tokens.Count; i++)   // 0x288CC88–0x288CF3C
            {
                Token token = tokens[i];             // 0x288CCB8
                TokenType type = token.type;         // 0x288CCC0

                if ((int)type < 2)                   // 0x288CCC4–0x288CCC8
                {
                    brackets.Clear();                // 0x288CE90
                    bracketIndices.Clear();          // 0x288CEA8
                    continue;
                }

                if (type == TokenType.LeftBracket)   // 0x288CCD0
                {
                    if (!token.isRightToLeft)        // 0x288CEB0
                    {
                        brackets.Add(text[token.startIndex]);   // 0x288CEE8
                        bracketIndices.Add(i);                  // 0x288CF2C
                    }

                    continue;
                }

                if (type != TokenType.RightBracket)  // 0x288CCD8
                {
                    continue;
                }

                char leftBracket = BracketTable.GetLeftBracket(text[token.startIndex]);   // 0x288CD18

                int index = 0;                       // w22
                int matched = -1;                    // 隐式：循环结束仍未匹配则 0x288CF30

                while (index < brackets.Count)       // 0x288CD2C–0x288CD58
                {
                    if (brackets[index] == leftBracket)   // 0x288CDA8
                    {
                        matched = index;
                        break;
                    }

                    index++;                         // 0x288CD28
                }

                if (matched < 0)                     // 0x288CD5C
                {
                    continue;
                }

                int leftTokenIndex = bracketIndices[matched];   // 0x288CE00

                ChangeDirection(tokens, i, leftTokenIndex);     // 0x288CE04

                brackets.RemoveRange(matched, brackets.Count - matched);           // 0x288CE34
                bracketIndices.RemoveRange(matched, bracketIndices.Count - matched); // 0x288CE5C
            }
        }
    }
}
