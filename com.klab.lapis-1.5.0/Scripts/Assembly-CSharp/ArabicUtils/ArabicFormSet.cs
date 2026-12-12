// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.ArabicFormSet
//  来源：Il2CppDumper 元数据 + libil2cpp.so（逐指令还原）
//  已还原：ctor(PresentationForms)(0x1CCA02C)、
//          ctor(PresentationForms, bool)(0x1CCA0D4)、
//          Create(0x1CCA1B8)、CreateIsolatedOnly(0x1CCA228)。
// =============================================================================

namespace ArabicUtils
{
    public sealed class ArabicFormSet
    {
        public readonly int isolated;             // 0x10
        public readonly int final;                // 0x14
        public readonly int initial;              // 0x18
        public readonly int medial;               // 0x1C
        public readonly bool hasInitialAndMedial; // 0x20
        public readonly bool hasFinal;            // 0x21

        // RVA: 0x1CCA02C
        private ArabicFormSet(ArabicLetter.PresentationForms isolated)
        {
            this.isolated = (int)isolated;                                   // 0x10
            final = ArabicLetter.InvalidUnicodeCharacter;                    // 0x14
            initial = ArabicLetter.InvalidUnicodeCharacter;                  // 0x18
            medial = ArabicLetter.InvalidUnicodeCharacter;                   // 0x1C
            hasInitialAndMedial = false;                                     // 0x20
            hasFinal = false;                                                // 0x21
        }

        // RVA: 0x1CCA0D4
        private ArabicFormSet(ArabicLetter.PresentationForms isolated, bool hasInitialAndMedial)
        {
            this.isolated = (int)isolated;                                   // 0x10
            final = this.isolated + 1;                                       // 0x14

            if (hasInitialAndMedial)
            {
                initial = this.isolated + 2;                                 // 0x18
                medial = this.isolated + 3;                                  // 0x1C
            }
            else
            {
                initial = ArabicLetter.InvalidUnicodeCharacter;              // 0x18
                medial = ArabicLetter.InvalidUnicodeCharacter;               // 0x1C
            }

            this.hasInitialAndMedial = hasInitialAndMedial;                  // 0x20
            hasFinal = true;                                                 // 0x21
        }

        // RVA: 0x1CCA1B8
        public static ArabicFormSet Create(ArabicLetter.PresentationForms isolated, bool hasInitialAndMedial = true)
        {
            return new ArabicFormSet(isolated, hasInitialAndMedial);
        }

        // RVA: 0x1CCA228
        public static ArabicFormSet CreateIsolatedOnly(ArabicLetter.PresentationForms isolated)
        {
            return new ArabicFormSet(isolated);
        }
    }
}
