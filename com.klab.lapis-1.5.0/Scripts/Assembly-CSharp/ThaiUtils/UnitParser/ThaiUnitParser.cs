// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.UnitParser.ThaiUnitParser
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：get_CharacterTypes(0x144CB48)、get_Units(0x144CBB0)、
//          Parse(0x144B59C)、cctor(0x144CC18)。
//  依赖：ThaiTable.GetType、ThaiUnitFactory。
// =============================================================================

using System.Collections.Generic;

namespace ThaiUtils.UnitParser
{
    public static class ThaiUnitParser
    {
        private static List<CharacterType> characterTypes;   // 0x0
        private static List<ThaiUnit> units;                 // 0x8

        // RVA: 0x144CB48
        public static List<CharacterType> CharacterTypes
        {
            get { return characterTypes; }
        }

        // RVA: 0x144CBB0
        public static List<ThaiUnit> Units
        {
            get { return units; }
        }

        // RVA: 0x144B59C
        public static void Parse(string text, int startIndex, int length)
        {
            characterTypes.Clear();     // 0x144B628
            units.Clear();              // 0x144B648

            ThaiUnitFactory.Refresh();  // 0x144B66C

            // 第一阶段：为 token 范围内每个字符记录 CharacterType（0x144B670–0x144B714）
            int lastIndex = startIndex + length;    // 0x144B678
            for (int i = startIndex; i < lastIndex; i++)
            {
                characterTypes.Add(ThaiTable.GetType(text[i]));
            }

            // 第二阶段：按 unitRules 切分 ThaiUnit（0x144B718–0x144BA58）
            int unitStart = 0;          // w20，相对 token 的偏移
            int consumed = 0;           // [sp+0x10]，已计入单位的字符数

            while (true)
            {
                int i = 0;

                while (true)
                {
                    int index = unitStart + i;

                    if (index >= characterTypes.Count)
                    {
                        goto Finish;    // 0x144B9CC
                    }

                    char current = text[startIndex + unitStart + i];
                    CharacterType type = characterTypes[index];

                    char nextCharacter;
                    CharacterType nextType;

                    if (index + 1 == characterTypes.Count)
                    {
                        // 0x144B8C0：token 末尾，next = ('\0', Other)
                        nextCharacter = '\0';
                        nextType = CharacterType.Other;
                    }
                    else
                    {
                        nextCharacter = text[startIndex + unitStart + i + 1];
                        nextType = characterTypes[index + 1];
                    }

                    bool pushed = ThaiUnitFactory.Push(current, type, nextCharacter, nextType);
                    i++;

                    if (pushed)
                    {
                        continue;       // 0x144B970
                    }

                    // 0x144B994：单位结束
                    ThaiUnit unit = ThaiUnitFactory.Get();
                    units.Add(unit);                // 0x144B734
                    consumed += unit.length;        // 0x144B7B8

                    // 0x144B7C0：长度 > 0 时回退 1，让失败的字符成为下一单位的首字符
                    int back = ThaiUnitFactory.Length > 0 ? -1 : 0;

                    ThaiUnitFactory.Refresh();      // 0x144B7D8
                    unitStart = unitStart + i + back;
                    break;
                }
            }

        Finish:
            if (length - consumed >= 1)             // 0x144B9CC–0x144B9D8
            {
                units.Add(ThaiUnitFactory.Get());   // 0x144BA1C–0x144BA38
            }

            ThaiUnitFactory.Refresh();              // 0x144BA58（尾调用）
        }

        // RVA: 0x144CC18
        static ThaiUnitParser()
        {
            characterTypes = new List<CharacterType>();
            units = new List<ThaiUnit>();
        }
    }
}
