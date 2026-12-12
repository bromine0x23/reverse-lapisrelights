// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.Layout.ThaiLayoutGenerator
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：get_LayoutedUnits(0x1448338)、Generate(0x14483A0)、
//          Build(0x1448938)、cctor(0x1448E74)。
//  说明：Build 对每个字符按 CharacterType 计算 GlyphLayoutOffset；
//        偏移常量来自反汇编（-7 / +11 / -13 / U+0E4D 分解 / U+0E45 替换）。
// =============================================================================

using System.Collections.Generic;
using System.Text;
using ThaiUtils.UnitParser;

namespace ThaiUtils.Layout
{
    public static class ThaiLayoutGenerator
    {
        public static int BaseLayoutSize;                       // 0x0
        private static List<TextUnit> layoutedUnits;            // 0x8
        private static StringBuilder builder;                   // 0x10
        private static List<GlyphLayoutOffset> workspace;       // 0x18
        public static IThaiLayoutBuilder layoutBuilder;         // 0x20

        // RVA: 0x1448338
        public static List<TextUnit> LayoutedUnits
        {
            get { return layoutedUnits; }
        }

        // RVA: 0x14483A0
        public static void Generate(string text, int startIndex, List<CharacterType> characterTypes, List<ThaiUnit> units)
        {
            layoutedUnits.Clear();                              // 0x1448430

            if (units == null || units.Count < 1)               // 0x1448434–0x1448440
            {
                return;
            }

            int characterTypeIndex = 0;                         // w23

            for (int i = 0; i < units.Count; i++)               // 0x144844C–0x14488AC
            {
                ThaiUnit unit = units[i];                       // 0x1448464
                TextUnit textUnit;

                if (unit.length == 1)                           // 0x1448474
                {
                    // 0x144847C：单字符单位补一个全角空格作为基字
                    char[] data = new char[2];
                    data[0] = '\u3000';                         // 0x14484D0–0x14484D4
                    data[1] = text[startIndex + characterTypeIndex];

                    GlyphLayoutOffset[] offsets = new GlyphLayoutOffset[2];
                    offsets[0] = GlyphLayoutOffset.Zero;        // 0x1448544
                    offsets[1] = GlyphLayoutOffset.Zero;        // 0x1448574

                    textUnit = new TextUnit(data, offsets);
                }
                else if (layoutBuilder != null)                 // 0x144859C
                {
                    // 0x144875C：调用 IThaiLayoutBuilder
                    textUnit = layoutBuilder.Build(text, startIndex + characterTypeIndex, unit, characterTypes, characterTypeIndex);
                }
                else
                {
                    // 0x1448748
                    textUnit = Build(text, startIndex + characterTypeIndex, unit, characterTypes, characterTypeIndex);
                }

                if (i != 0)                                     // 0x1448780
                {
                    // 0x1448784：相邻的两个“纯辅音”单位合并为一个 span
                    ThaiUnit previousUnit = units[i - 1];

                    if (previousUnit.onlyConsonant && unit.onlyConsonant)
                    {
                        layoutedUnits[layoutedUnits.Count - 1].isEndSpan = false;   // 0x144882C
                        textUnit.isStartSpan = false;                               // 0x1448834
                    }
                }

                layoutedUnits.Add(textUnit);                    // 0x1448870
                characterTypeIndex += unit.length;              // 0x14488A8
            }
        }

        // RVA: 0x1448938
        private static TextUnit Build(string text, int textIndex, ThaiUnit unit, List<CharacterType> characterTypes, int characterTypeIndex)
        {
            builder.Length = 0;                                 // 0x14489CC
            workspace.Clear();                                  // 0x14489EC

            // 以下三个状态量由反汇编确认；名称语义为推断：
            // [sp+4] 记录上一个辅音字符（供 ฤ/ฦ + า 判定使用）
            int previousCharacter = 0;
            // [sp+8] 置位后底部元音 y 偏移 +11
            int bottomShape = 0;
            // [sp+0xC] 置位后顶部元音/声调 x 偏移 -7，并触发 SaraAm 分解
            int flag = 0;

            for (int i = 0; i < unit.length; i++)               // 0x1448D94–0x1448DA0
            {
                char character = text[textIndex + i];           // 0x1448A30
                CharacterType type = characterTypes[characterTypeIndex + i];

                int dx = 0;                                     // w27
                int dy = 0;                                     // w26
                char output = character;                        // w22

                switch (type)
                {
                    case CharacterType.Consonants:              // 0x1448A88
                        if (unit.hasBottom && character <= '\u0E1A')
                        {
                            // 0x1448CC4：有底部元音时替换为扩展字形
                            if (character == '\u0E0D')          // YoYing
                            {
                                output = '\uE001';
                                previousCharacter = 0xE001;
                                break;
                            }

                            if (character == '\u0E10')          // ThoThan
                            {
                                output = '\uE002';
                                previousCharacter = 0xE002;
                                break;
                            }
                        }
                        else if (unit.hasBottom)
                        {
                            // 0x1448C7C：PoPla / FoFa / FoFan 需要顶部元音左移
                            if (character == '\u0E1B' || character == '\u0E1D' || character == '\u0E1F')
                            {
                                flag = 1;
                            }
                        }
                        else
                        {
                            // 0x1448C58：0x0E1B/0x0E1D/0x0E1F 同样置位
                            int k = character - 0x0E1B;
                            if (k >= 0 && k <= 4 && ((1 << k) & 0x15) != 0)
                            {
                                flag = 1;
                            }
                        }

                        // 0x1448C84：DoChada / ToPatak / SoSala / SoSua 后底部元音下移
                        {
                            int k = character - 0x0E0E;
                            if (k >= 0 && k <= 0x18 && ((1 << k) & 0x1400003) != 0)
                            {
                                previousCharacter = character;
                                bottomShape = 1;
                            }
                            else
                            {
                                previousCharacter = character;
                            }
                        }
                        break;

                    case CharacterType.VagueConsonants:         // 0x1448D18（无偏移）
                    case CharacterType.LeftVowels:              // 0x1448D18（无偏移）
                        break;

                    case CharacterType.RightVowels:             // 0x1448B74
                        if (character == '\u0E32' && ((previousCharacter | 2) & 0xFFFF) == 0x0E26)
                        {
                            // 0x1448BBC：ฤ/ฦ + า → 空格 + ฯ
                            builder.Append(' ');
                            workspace.Add(GlyphLayoutOffset.Zero);
                            output = '\u0E45';
                        }
                        break;

                    case CharacterType.SaraAm:                  // 0x1448AB8
                        if ((flag & 1) != 0)
                        {
                            // 0x1448AE8：分解为 ํ (NIKHAHIT, x-7) + า
                            builder.Append('\u0E4D');
                            workspace.Add(new GlyphLayoutOffset(-7, 0));
                            flag = 1;
                            output = '\u0E32';
                        }
                        else
                        {
                            flag = 0;                           // 0x1448C34
                        }
                        break;

                    case CharacterType.TopVowels:               // 0x1448C04
                        dx = (flag & 1) != 0 ? -7 : 0;
                        break;

                    case CharacterType.BottomVowels:            // 0x1448C1C
                        dy = (bottomShape & 1) != 0 ? 11 : 0;
                        break;

                    case CharacterType.ToneMarks:               // 0x1448B50
                        dx = (flag & 1) != 0 ? -7 : 0;
                        dy = unit.hasTopDouble ? -13 : 0;
                        break;

                    default:                                    // 0x1448C44
                        break;
                }

                builder.Append(output);                                     // 0x1448D48
                workspace.Add(new GlyphLayoutOffset(dx, dy));               // 0x1448D74–0x1448D90
            }

            // 0x1448DA4–0x1448E6C
            char[] data = builder.ToString().ToCharArray();
            GlyphLayoutOffset[] offsets = workspace.ToArray();
            return new TextUnit(data, offsets);
        }

        // RVA: 0x1448E74
        static ThaiLayoutGenerator()
        {
            BaseLayoutSize = 36;                    // 0x24
            layoutedUnits = new List<TextUnit>();
            builder = new StringBuilder();
            workspace = new List<GlyphLayoutOffset>();
            layoutBuilder = null;
        }
    }
}
