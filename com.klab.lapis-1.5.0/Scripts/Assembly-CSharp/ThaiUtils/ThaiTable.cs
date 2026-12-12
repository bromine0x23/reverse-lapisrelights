// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.ThaiTable
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：IsLayoutNeeded(char)(0x1448F90)、IsLayoutNeeded(string)(0x1449014)、
//          GetType(0x14490D4)、IsDoubleConsonants(0x1449334)、
//          cctor(0x14493FC)、CreateTable(0x1449688)。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace ThaiUtils
{
    public static class ThaiTable
    {
        private static HashSet<int> thaiCharacters;                              // 0x0
        private static HashSet<int> consonants;                                  // 0x8
        private static HashSet<int> vagueConsonants;                             // 0x10
        private static HashSet<int> leftVowels;                                  // 0x18
        private static HashSet<int> rightVowels;                                 // 0x20
        private static HashSet<int> saraAm;                                      // 0x28
        private static HashSet<int> topVowels;                                   // 0x30
        private static HashSet<int> bottomVowels;                                // 0x38
        private static HashSet<int> toneMarks;                                   // 0x40
        private static Dictionary<int, HashSet<int>> doubleConsonants;           // 0x48

        // RVA: 0x1448F90
        public static bool IsLayoutNeeded(char character)
        {
            return thaiCharacters.Contains(character);
        }

        // RVA: 0x1449014
        public static bool IsLayoutNeeded(string str)
        {
            for (int i = 0; i < str.Length; i++)
            {
                if (IsLayoutNeeded(str[i]))
                {
                    return true;
                }
            }

            return false;
        }

        // RVA: 0x14490D4
        public static CharacterType GetType(char character)
        {
            if (consonants.Contains(character))       return CharacterType.Consonants;        // 0x8
            if (vagueConsonants.Contains(character))  return CharacterType.VagueConsonants;   // 0x10
            if (leftVowels.Contains(character))       return CharacterType.LeftVowels;        // 0x18
            if (rightVowels.Contains(character))      return CharacterType.RightVowels;       // 0x20
            if (saraAm.Contains(character))           return CharacterType.SaraAm;            // 0x28
            if (topVowels.Contains(character))        return CharacterType.TopVowels;         // 0x30
            if (bottomVowels.Contains(character))     return CharacterType.BottomVowels;      // 0x38
            if (toneMarks.Contains(character))        return CharacterType.ToneMarks;         // 0x40

            return CharacterType.Other;
        }

        // RVA: 0x1449334
        public static bool IsDoubleConsonants(char first, char second)
        {
            HashSet<int> secondCharacters;

            return doubleConsonants.TryGetValue(first, out secondCharacters)
                && secondCharacters.Contains(second);
        }

        // RVA: 0x14493FC
        static ThaiTable()
        {
            thaiCharacters = new HashSet<int>();
            consonants = new HashSet<int>();
            vagueConsonants = new HashSet<int>();
            leftVowels = new HashSet<int>();
            rightVowels = new HashSet<int>();
            saraAm = new HashSet<int>();
            topVowels = new HashSet<int>();
            bottomVowels = new HashSet<int>();
            toneMarks = new HashSet<int>();
            doubleConsonants = new Dictionary<int, HashSet<int>>();

            CreateTable();

            // 0x1449598–0x1449680：校验分类集合计数之和等于 thaiCharacters 总数
            if (consonants.Count + vagueConsonants.Count + leftVowels.Count + rightVowels.Count
                + saraAm.Count + topVowels.Count + bottomVowels.Count + toneMarks.Count
                != thaiCharacters.Count)
            {
                Debug.Log("error");
            }
        }

        // RVA: 0x1449688
        // 每个分类枚举先加入自身集合，再加入 thaiCharacters（顺序见反汇编）。
        private static void CreateTable()
        {
            foreach (ThaiLetter.Consonants value in Enum.GetValues(typeof(ThaiLetter.Consonants)))
            {
                consonants.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            foreach (ThaiLetter.VagueConsonants value in Enum.GetValues(typeof(ThaiLetter.VagueConsonants)))
            {
                vagueConsonants.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            foreach (ThaiLetter.LeftVowels value in Enum.GetValues(typeof(ThaiLetter.LeftVowels)))
            {
                leftVowels.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            foreach (ThaiLetter.RightVowels value in Enum.GetValues(typeof(ThaiLetter.RightVowels)))
            {
                rightVowels.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            foreach (ThaiLetter.SaraAm value in Enum.GetValues(typeof(ThaiLetter.SaraAm)))
            {
                saraAm.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            foreach (ThaiLetter.TopVowels value in Enum.GetValues(typeof(ThaiLetter.TopVowels)))
            {
                topVowels.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            foreach (ThaiLetter.BottomVowels value in Enum.GetValues(typeof(ThaiLetter.BottomVowels)))
            {
                bottomVowels.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            foreach (ThaiLetter.ToneMarks value in Enum.GetValues(typeof(ThaiLetter.ToneMarks)))
            {
                toneMarks.Add((int)value);
                thaiCharacters.Add((int)value);
            }

            // 0x144AA84–0x144AF44：双辅音表（首字母 → 可与其搭配的后继字母）
            HashSet<int> roruaLowlingWowaen = new HashSet<int>
            {
                (int)ThaiLetter.Consonants.RoRua,          // 0x0E23
                (int)ThaiLetter.Consonants.LoLing,         // 0x0E25
                (int)ThaiLetter.VagueConsonants.WoWaen,    // 0x0E27
            };
            HashSet<int> roruaLowling = new HashSet<int>
            {
                (int)ThaiLetter.Consonants.RoRua,          // 0x0E23
                (int)ThaiLetter.Consonants.LoLing,         // 0x0E25
            };
            HashSet<int> rorua = new HashSet<int>
            {
                (int)ThaiLetter.Consonants.RoRua,          // 0x0E23
            };

            doubleConsonants.Add((int)ThaiLetter.Consonants.KoKai, roruaLowlingWowaen);    // 0x0E01
            doubleConsonants.Add((int)ThaiLetter.Consonants.KhoKhai, roruaLowlingWowaen);  // 0x0E02
            doubleConsonants.Add((int)ThaiLetter.Consonants.KhoKhwai, roruaLowlingWowaen); // 0x0E04
            doubleConsonants.Add((int)ThaiLetter.Consonants.PoPla, roruaLowling);          // 0x0E1B
            doubleConsonants.Add((int)ThaiLetter.Consonants.PhoPhung, roruaLowling);       // 0x0E1C
            doubleConsonants.Add((int)ThaiLetter.Consonants.PhoPhan, roruaLowling);        // 0x0E1E
            doubleConsonants.Add((int)ThaiLetter.Consonants.ToTao, rorua);                 // 0x0E15
        }
    }
}
