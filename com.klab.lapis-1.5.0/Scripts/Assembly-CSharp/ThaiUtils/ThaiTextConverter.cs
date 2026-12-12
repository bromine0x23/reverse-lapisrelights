// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.ThaiTextConverter
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：get_Texts(0x144AF44)、Convert(0x144AFAC)、cctor(0x144BA80)。
//  依赖：ThaiTokenizer（已还原）、ThaiUnitParser.Parse / ThaiLayoutGenerator.Generate
//        （尚未还原；仅 NeedLayout 分支会调用）。
// =============================================================================

using System.Collections.Generic;
using ThaiUtils.Layout;
using ThaiUtils.Tokenizer;
using ThaiUtils.UnitParser;

namespace ThaiUtils
{
    public static class ThaiTextConverter
    {
        private static List<TextUnit> texts;   // 0x0

        // RVA: 0x144AF44
        public static List<TextUnit> Texts
        {
            get { return texts; }
        }

        // RVA: 0x144AFAC
        public static void Convert(string source)
        {
            texts.Clear();                          // 0x144B030

            ThaiTokenizer.Tokenize(source);         // 0x144B058

            List<Token> tokens = ThaiTokenizer.Tokens;   // 0x144B0A0

            for (int i = 0; i < tokens.Count; i++)       // 0x144B0AC–0x144B320
            {
                Token token = tokens[i];                 // 0x144B118

                if (token.type != TokenType.NeedLayout)  // 0x144B120
                {
                    // 0x144B148–0x144B1A8：new TextUnit(char[])（isStartSpan/isEndSpan = true）
                    texts.Add(new TextUnit(source.ToCharArray(token.startIndex, token.length)));
                }
                else
                {
                    ThaiUnitParser.Parse(source, token.startIndex, token.length);                                   // 0x144B1D4
                    ThaiLayoutGenerator.Generate(source, token.startIndex,
                        ThaiUnitParser.CharacterTypes, ThaiUnitParser.Units);                                      // 0x144B290
                    texts.AddRange(ThaiLayoutGenerator.LayoutedUnits);                                              // 0x144B310
                }
            }
        }

        // RVA: 0x144BA80
        static ThaiTextConverter()
        {
            texts = new List<TextUnit>();
        }
    }
}
