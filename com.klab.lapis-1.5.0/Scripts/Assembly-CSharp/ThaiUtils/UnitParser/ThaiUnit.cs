// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.UnitParser.ThaiUnit
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
// =============================================================================

namespace ThaiUtils.UnitParser
{
    public class ThaiUnit
    {
        public readonly int length;          // 0x10
        public readonly bool onlyConsonant;  // 0x14
        public readonly bool hasTopDouble;   // 0x15
        public readonly bool hasBottom;      // 0x16
        public readonly bool hasSaraAm;      // 0x17

        // RVA: 0x144BD90
        public ThaiUnit()
        {
            length = 1;
        }

        // RVA: 0x144BDA0
        public ThaiUnit(int length, bool onlyConsonant, bool hasTopDouble, bool hasBottom, bool hasSaraAm)
        {
            this.length = length;
            this.onlyConsonant = onlyConsonant;
            this.hasTopDouble = hasTopDouble;
            this.hasBottom = hasBottom;
            this.hasSaraAm = hasSaraAm;
        }
    }
}
