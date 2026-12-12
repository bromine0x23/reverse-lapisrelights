// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.ShaklTable
//  来源：Il2CppDumper 元数据 + libil2cpp.so（IsShakl 0x288BCF0、cctor 0x288BD74）
//  说明：附标字符集合由 cctor 的 HashSet<char>.Add 常量逐项提取。
// =============================================================================

using System.Collections.Generic;

namespace ArabicUtils
{
    public static class ShaklTable
    {
        private static HashSet<char> shakleMap;   // 0x0

        // RVA: 0x288BCF0
        public static bool IsShakl(char character)
        {
            return shakleMap.Contains(character);
        }

        // RVA: 0x288BD74
        static ShaklTable()
        {
            shakleMap = new HashSet<char>();

            for (char c = '\u064B'; c <= '\u065F'; c++)
            {
                shakleMap.Add(c);
            }

            shakleMap.Add('\u0670');
            shakleMap.Add('\uFC5E');
            shakleMap.Add('\uFC5F');
            shakleMap.Add('\uFC60');
            shakleMap.Add('\uFC61');
            shakleMap.Add('\uFC62');
            shakleMap.Add('\uFC63');
        }
    }
}
