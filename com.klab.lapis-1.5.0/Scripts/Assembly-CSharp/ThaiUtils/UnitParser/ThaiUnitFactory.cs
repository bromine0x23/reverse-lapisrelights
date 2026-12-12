// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.UnitParser.ThaiUnitFactory
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：get_Length(0x144BE14)、Refresh(0x144BE7C)、Push(0x144BF38)、
//          Get(0x144C58C)、cctor(0x144C728)。
//  说明：Push 中的单位间合法转移由 cctor 构建的 unitRules 表控制；
//        表内容由反汇编的 HashSet<CharacterType>.Add 常量提取：
//          [Consonants]      -> {VagueConsonants, RightVowels, SaraAm, TopVowels, BottomVowels, ToneMarks}
//          [LeftVowels]      -> {Consonants, VagueConsonants}
//          [RightVowels]     -> {VagueConsonants, RightVowels}
//          [SaraAm]          -> {}（单位终止）
//          [TopVowels]       -> {VagueConsonants, RightVowels, BottomVowels, ToneMarks}
//          [BottomVowels]    -> {VagueConsonants, RightVowels, SaraAm, TopVowels, ToneMarks}
//          [ToneMarks]       -> {VagueConsonants, RightVowels, SaraAm, TopVowels, BottomVowels}
//          [Other]           -> {Consonants, VagueConsonants, LeftVowels}
//        VagueConsonants 不会成为 lastType（Push 内改记为 RightVowels），故无对应键。
// =============================================================================

using System.Collections.Generic;

namespace ThaiUtils.UnitParser
{
    public static class ThaiUnitFactory
    {
        private static int leftVowelCount;                                  // 0x0
        private static int consonantCount;                                  // 0x4
        private static int saraAmCount;                                     // 0x8
        private static int topVowelCount;                                   // 0xC
        private static int toneMarkCount;                                   // 0x10
        private static int rightVowelCount;                                 // 0x14
        private static int bottomVowelCount;                                // 0x18
        private static int length;                                          // 0x1C
        private static char lastCharacter;                                  // 0x20
        private static CharacterType lastType;                              // 0x24
        private static Dictionary<CharacterType, HashSet<CharacterType>> unitRules;   // 0x28

        // RVA: 0x144BE14
        public static int Length
        {
            get { return length; }
        }

        // RVA: 0x144BE7C
        public static void Refresh()
        {
            leftVowelCount = 0;
            consonantCount = 0;
            saraAmCount = 0;
            topVowelCount = 0;
            toneMarkCount = 0;
            rightVowelCount = 0;
            bottomVowelCount = 0;
            length = 0;
            lastCharacter = '\0';
            lastType = CharacterType.Other;
        }

        // RVA: 0x144BF38
        public static bool Push(char character, CharacterType type, char nextCharacter, CharacterType nextType)
        {
            // 0x144BFA4–0x144C050：双辅音合并（首辅音后直接跟 ร/ล/ว 及少量特例）
            if (type <= CharacterType.VagueConsonants && lastType == CharacterType.Consonants)
            {
                if (ThaiTable.IsDoubleConsonants(lastCharacter, character))
                {
                    consonantCount++;
                    length++;
                    lastType = CharacterType.Consonants;
                    return Finish(character);
                }
            }

            // 0x144C074–0x144C0A8：单位内类型转移合法性
            if (!unitRules[lastType].Contains(type))
            {
                return false;   // 0x144C3F4
            }

            switch (type)
            {
                case CharacterType.Consonants:          // 0x144C008
                    consonantCount++;
                    length++;
                    lastType = CharacterType.Consonants;
                    break;

                case CharacterType.VagueConsonants:     // 0x144C0CC
                    if (consonantCount == 0)
                    {
                        // 0x144C3FC：孤立 vague consonant 视为单辅音单位
                        consonantCount = 1;
                        length++;
                        lastType = CharacterType.Consonants;
                        break;
                    }

                    if (rightVowelCount == 2)
                    {
                        return false;                   // 0x144C3B4
                    }

                    if (nextType == CharacterType.VagueConsonants)
                    {
                        if (nextCharacter == '\u0E2D' && rightVowelCount > 0)
                        {
                            return false;               // 0x144C3F0
                        }
                    }
                    else if (nextType >= CharacterType.RightVowels && nextType <= CharacterType.ToneMarks)
                    {
                        return false;                   // 0x144C418
                    }

                    rightVowelCount++;                  // 0x144C41C
                    length++;                           // 0x144C444
                    lastType = CharacterType.RightVowels;
                    break;

                case CharacterType.LeftVowels:          // 0x144C0E0
                    leftVowelCount++;
                    length++;
                    lastType = CharacterType.LeftVowels;
                    break;

                case CharacterType.RightVowels:         // 0x144C12C
                    if (rightVowelCount == 2)
                    {
                        return false;                   // 0x144C154
                    }

                    rightVowelCount++;
                    length++;                           // 0x144C444
                    lastType = CharacterType.RightVowels;
                    break;

                case CharacterType.SaraAm:              // 0x144C184
                    if (topVowelCount > 0)
                    {
                        return false;                   // 0x144C1AC
                    }

                    saraAmCount++;
                    rightVowelCount++;
                    topVowelCount++;
                    length++;
                    lastType = CharacterType.SaraAm;
                    break;

                case CharacterType.TopVowels:           // 0x144C28C
                    if (rightVowelCount > 0)
                    {
                        return false;                   // 0x144C2B4
                    }

                    topVowelCount++;
                    length++;
                    lastType = CharacterType.TopVowels;
                    break;

                case CharacterType.BottomVowels:        // 0x144C2FC
                    if (rightVowelCount > 0)
                    {
                        return false;                   // 0x144C324
                    }

                    bottomVowelCount++;
                    length++;
                    lastType = CharacterType.BottomVowels;
                    break;

                case CharacterType.ToneMarks:           // 0x144C214
                    if (rightVowelCount > 0)
                    {
                        return false;                   // 0x144C23C
                    }

                    toneMarkCount++;
                    length++;
                    lastType = CharacterType.ToneMarks;
                    break;

                default:                                // 0x144C284
                    break;
            }

            return Finish(character);
        }

        // 0x144C460：Push 的公共收尾校验
        private static bool Finish(char character)
        {
            if (rightVowelCount > 2 || topVowelCount > 1 || bottomVowelCount > 1 || toneMarkCount >= 2)
            {
                length--;               // 0x144C54C：仅回退 length，计数器不回退（与反汇编一致）
                return false;
            }

            lastCharacter = character;  // 0x144C51C
            return true;
        }

        // RVA: 0x144C58C
        public static ThaiUnit Get()
        {
            int unitLength = length;    // 0x144C5F0

            if (unitLength <= 0)
            {
                return new ThaiUnit();  // 0x144C664：length = 1
            }

            bool onlyConsonant =
                leftVowelCount + topVowelCount + bottomVowelCount + rightVowelCount == 0
                && consonantCount == 1;                                     // 0x144C630–0x144C65C

            bool hasTopDouble = toneMarkCount + topVowelCount == 2;         // 0x144C6C8–0x144C6D0
            bool hasBottom = bottomVowelCount > 0;                          // 0x144C6D4–0x144C6DC
            bool hasSaraAm = saraAmCount > 0;                               // 0x144C6E0–0x144C6E8

            return new ThaiUnit(unitLength, onlyConsonant, hasTopDouble, hasBottom, hasSaraAm);
        }

        // RVA: 0x144C728
        static ThaiUnitFactory()
        {
            unitRules = new Dictionary<CharacterType, HashSet<CharacterType>>();

            unitRules.Add(CharacterType.Consonants, new HashSet<CharacterType>
            {
                CharacterType.VagueConsonants,
                CharacterType.RightVowels,
                CharacterType.SaraAm,
                CharacterType.TopVowels,
                CharacterType.BottomVowels,
                CharacterType.ToneMarks,
            });

            unitRules.Add(CharacterType.LeftVowels, new HashSet<CharacterType>
            {
                CharacterType.Consonants,
                CharacterType.VagueConsonants,
            });

            unitRules.Add(CharacterType.RightVowels, new HashSet<CharacterType>
            {
                CharacterType.VagueConsonants,
                CharacterType.RightVowels,
            });

            unitRules.Add(CharacterType.SaraAm, new HashSet<CharacterType>());

            unitRules.Add(CharacterType.TopVowels, new HashSet<CharacterType>
            {
                CharacterType.VagueConsonants,
                CharacterType.RightVowels,
                CharacterType.BottomVowels,
                CharacterType.ToneMarks,
            });

            unitRules.Add(CharacterType.BottomVowels, new HashSet<CharacterType>
            {
                CharacterType.VagueConsonants,
                CharacterType.RightVowels,
                CharacterType.SaraAm,
                CharacterType.TopVowels,
                CharacterType.ToneMarks,
            });

            unitRules.Add(CharacterType.ToneMarks, new HashSet<CharacterType>
            {
                CharacterType.VagueConsonants,
                CharacterType.RightVowels,
                CharacterType.SaraAm,
                CharacterType.TopVowels,
                CharacterType.BottomVowels,
            });

            unitRules.Add(CharacterType.Other, new HashSet<CharacterType>
            {
                CharacterType.Consonants,
                CharacterType.VagueConsonants,
                CharacterType.LeftVowels,
            });
        }
    }
}
