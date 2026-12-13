// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  EditorPlus.RichTextHelper
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using UnityEngine;

namespace EditorPlus
{
    public class RichTextHelper
    {
        // RVA: 0x1746E8C
        public static string Bold(string str) => "<b>" + str + "</b>";

        // RVA: 0x1746EEC
        public static string Italics(string str) => "<i>" + str + "</i>";

        // RVA: 0x1746F4C
        public static string Size(string str, int size = 20)
            => "<size=" + size + ">" + str + "</size>";

        // RVA: 0x17470E8
        public static string Color(string str, string colorText = "white")
            => "<color=" + colorText + ">" + str + "</color>";

        // RVA: 0x174725C
        public static string Color(string str, Color color)
        {
            int r = Mathf.Clamp(Mathf.RoundToInt(color.r * 255f), 0, 255);
            int g = Mathf.Clamp(Mathf.RoundToInt(color.g * 255f), 0, 255);
            int b = Mathf.Clamp(Mathf.RoundToInt(color.b * 255f), 0, 255);
            int a = Mathf.Clamp(Mathf.RoundToInt(color.a * 255f), 0, 255);
            return "<color=#" + r.ToString("X2") + g.ToString("X2")
                   + b.ToString("X2") + a.ToString("X2") + ">" + str + "</color>";
        }

        // RVA: 0x1747688
        public RichTextHelper() { }
    }
}
