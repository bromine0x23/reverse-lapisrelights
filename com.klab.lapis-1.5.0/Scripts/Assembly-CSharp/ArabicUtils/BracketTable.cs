// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.BracketTable
//  来源：Il2CppDumper 元数据 + libil2cpp.so（cctor 0x1CCC6A0、
//        CreateLeftBracketMap 0x1CCC6F8、CreateRightBracketMap 0x1CCCB40）
//  说明：左右括号映射表由 28 组硬编码字符对构成（左表 left→right，右表 right→left），
//        已按反汇编逐对列出。
// =============================================================================

using System.Collections.Generic;

namespace ArabicUtils
{
    public static class BracketTable
    {
        private static readonly int BracketCount;                 // 0x0
        private static Dictionary<char, char> leftBracketMap;     // 0x8
        private static Dictionary<char, char> rightBracketMap;    // 0x10

        // RVA: 0x1CCC4C0
        public static bool IsBracket(char character)
        {
            return leftBracketMap.ContainsKey(character) || rightBracketMap.ContainsKey(character);
        }

        // RVA: 0x1CCC598
        public static bool IsLeftBracket(char character)
        {
            return leftBracketMap.ContainsKey(character);
        }

        // RVA: 0x1CCC61C
        public static bool IsRightBracket(char character)
        {
            return rightBracketMap.ContainsKey(character);
        }

        // RVA: 0x1CCC30C：leftBracketMap(0x8) 查找左括号对应的右括号，未命中返回原字符
        public static char GetRightBracket(char bracket)
        {
            char result;
            return leftBracketMap.TryGetValue(bracket, out result) ? result : bracket;
        }

        // RVA: 0x1CCC3B0：rightBracketMap(0x10) 查找右括号对应的左括号，未命中返回原字符
        public static char GetLeftBracket(char bracket)
        {
            char result;
            return rightBracketMap.TryGetValue(bracket, out result) ? result : bracket;
        }

        // RVA: 0x1CCC6A0
        static BracketTable()
        {
            BracketCount = 28;
            leftBracketMap = new Dictionary<char, char>(BracketCount);
            rightBracketMap = new Dictionary<char, char>(BracketCount);
            CreateLeftBracketMap();
            CreateRightBracketMap();
        }

        // RVA: 0x1CCC6F8
        private static void CreateLeftBracketMap()
        {
            leftBracketMap.Add('(', ')');
            leftBracketMap.Add('\uFF08', '\uFF09');
            leftBracketMap.Add('\uFE59', '\uFE5A');
            leftBracketMap.Add('\u2768', '\u2769');
            leftBracketMap.Add('\u276A', '\u276B');
            leftBracketMap.Add('\u2985', '\u2986');
            leftBracketMap.Add('\uFF5F', '\uFF60');
            leftBracketMap.Add('\u300C', '\u300D');
            leftBracketMap.Add('\uFF62', '\uFF63');
            leftBracketMap.Add('\u300E', '\u300F');
            leftBracketMap.Add('[', ']');
            leftBracketMap.Add('\uFF3B', '\uFF3D');
            leftBracketMap.Add('\u301A', '\u301B');
            leftBracketMap.Add('{', '}');
            leftBracketMap.Add('\uFF5B', '\uFF5D');
            leftBracketMap.Add('\uFE5B', '\uFE5C');
            leftBracketMap.Add('\u2774', '\u2775');
            leftBracketMap.Add('\u3014', '\u3015');
            leftBracketMap.Add('\u2772', '\u2773');
            leftBracketMap.Add('\u3018', '\u3019');
            leftBracketMap.Add('\u3008', '\u3009');
            leftBracketMap.Add('\u2329', '\u232A');
            leftBracketMap.Add('\u276C', '\u276D');
            leftBracketMap.Add('\u2770', '\u2771');
            leftBracketMap.Add('\u300A', '\u300B');
            leftBracketMap.Add('\u00AB', '\u00BB');
            leftBracketMap.Add('\u2039', '\u203A');
            leftBracketMap.Add('\u3010', '\u3011');
        }

        // RVA: 0x1CCCB40
        private static void CreateRightBracketMap()
        {
            rightBracketMap.Add(')', '(');
            rightBracketMap.Add('\uFF09', '\uFF08');
            rightBracketMap.Add('\uFE5A', '\uFE59');
            rightBracketMap.Add('\u2769', '\u2768');
            rightBracketMap.Add('\u276B', '\u276A');
            rightBracketMap.Add('\u2986', '\u2985');
            rightBracketMap.Add('\uFF60', '\uFF5F');
            rightBracketMap.Add('\u300D', '\u300C');
            rightBracketMap.Add('\uFF63', '\uFF62');
            rightBracketMap.Add('\u300F', '\u300E');
            rightBracketMap.Add(']', '[');
            rightBracketMap.Add('\uFF3D', '\uFF3B');
            rightBracketMap.Add('\u301B', '\u301A');
            rightBracketMap.Add('}', '{');
            rightBracketMap.Add('\uFF5D', '\uFF5B');
            rightBracketMap.Add('\uFE5C', '\uFE5B');
            rightBracketMap.Add('\u2775', '\u2774');
            rightBracketMap.Add('\u3015', '\u3014');
            rightBracketMap.Add('\u2773', '\u2772');
            rightBracketMap.Add('\u3019', '\u3018');
            rightBracketMap.Add('\u3009', '\u3008');
            rightBracketMap.Add('\u232A', '\u2329');
            rightBracketMap.Add('\u276D', '\u276C');
            rightBracketMap.Add('\u2771', '\u2770');
            rightBracketMap.Add('\u300B', '\u300A');
            rightBracketMap.Add('\u00BB', '\u00AB');
            rightBracketMap.Add('\u203A', '\u2039');
            rightBracketMap.Add('\u3011', '\u3010');
        }
    }
}
