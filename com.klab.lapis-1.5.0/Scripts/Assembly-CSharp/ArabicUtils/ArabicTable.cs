// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.ArabicTable
//  来源：Il2CppDumper 元数据 + libil2cpp.so（cctor 0x1CCA784、
//        CreatePresentationFormMap 0x1CCA7EC、CreateConvertTable 0x1CCADB4）
//  说明：两张映射表由 IsilDump 反汇编中的常量自动提取（40 条 plain→presentation，
//        45 条 presentation→ArabicFormSet）。
// =============================================================================

using System.Collections.Generic;

namespace ArabicUtils
{
    public static class ArabicTable
    {
        private static readonly int MapCount;                                  // 0x0  = 41
        private static readonly int TableCount;                                // 0x4  = 45
        private static Dictionary<int, char> presentationFormMap;              // 0x8
        private static Dictionary<int, ArabicFormSet> formSetTable;            // 0x10

        // RVA: 0x1CCA784
        static ArabicTable()
        {
            MapCount = 41;
            TableCount = 45;
            presentationFormMap = new Dictionary<int, char>(MapCount);
            formSetTable = new Dictionary<int, ArabicFormSet>(TableCount);
            CreatePresentationFormMap();
            CreateConvertTable();
        }

        // RVA: 0x1CCA7EC
        private static void CreatePresentationFormMap()
        {
            presentationFormMap.Add(0x621, (char)0xFE80);
            presentationFormMap.Add(0x622, (char)0xFE81);
            presentationFormMap.Add(0x623, (char)0xFE83);
            presentationFormMap.Add(0x624, (char)0xFE85);
            presentationFormMap.Add(0x625, (char)0xFE87);
            presentationFormMap.Add(0x626, (char)0xFE89);
            presentationFormMap.Add(0x627, (char)0xFE8D);
            presentationFormMap.Add(0x628, (char)0xFE8F);
            presentationFormMap.Add(0x629, (char)0xFE93);
            presentationFormMap.Add(0x62A, (char)0xFE95);
            presentationFormMap.Add(0x62B, (char)0xFE99);
            presentationFormMap.Add(0x62C, (char)0xFE9D);
            presentationFormMap.Add(0x62D, (char)0xFEA1);
            presentationFormMap.Add(0x62E, (char)0xFEA5);
            presentationFormMap.Add(0x62F, (char)0xFEA9);
            presentationFormMap.Add(0x630, (char)0xFEAB);
            presentationFormMap.Add(0x631, (char)0xFEAD);
            presentationFormMap.Add(0x632, (char)0xFEAF);
            presentationFormMap.Add(0x633, (char)0xFEB1);
            presentationFormMap.Add(0x634, (char)0xFEB5);
            presentationFormMap.Add(0x635, (char)0xFEB9);
            presentationFormMap.Add(0x636, (char)0xFEBD);
            presentationFormMap.Add(0x637, (char)0xFEC1);
            presentationFormMap.Add(0x638, (char)0xFEC5);
            presentationFormMap.Add(0x639, (char)0xFEC9);
            presentationFormMap.Add(0x63A, (char)0xFECD);
            presentationFormMap.Add(0x641, (char)0xFED1);
            presentationFormMap.Add(0x642, (char)0xFED5);
            presentationFormMap.Add(0x643, (char)0xFED9);
            presentationFormMap.Add(0x644, (char)0xFEDD);
            presentationFormMap.Add(0x645, (char)0xFEE1);
            presentationFormMap.Add(0x646, (char)0xFEE5);
            presentationFormMap.Add(0x647, (char)0xFEE9);
            presentationFormMap.Add(0x648, (char)0xFEED);
            presentationFormMap.Add(0x649, (char)0xFEEF);
            presentationFormMap.Add(0x64A, (char)0xFEF1);
            presentationFormMap.Add(0x67E, (char)0xFB56);
            presentationFormMap.Add(0x686, (char)0xFB7A);
            presentationFormMap.Add(0x698, (char)0xFB8A);
            presentationFormMap.Add(0x6A9, (char)0xFB8E);
        }

        // RVA: 0x1CCADB4
        private static void CreateConvertTable()
        {
            formSetTable.Add(0xFE80, ArabicFormSet.CreateIsolatedOnly((ArabicLetter.PresentationForms)0xFE80));
            formSetTable.Add(0xFE81, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE81, false));
            formSetTable.Add(0xFE83, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE83, false));
            formSetTable.Add(0xFE85, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE85, false));
            formSetTable.Add(0xFE87, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE87, false));
            formSetTable.Add(0xFE89, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE89, true));
            formSetTable.Add(0xFE8D, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE8D, false));
            formSetTable.Add(0xFE8F, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE8F, true));
            formSetTable.Add(0xFE93, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE93, false));
            formSetTable.Add(0xFE95, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE95, true));
            formSetTable.Add(0xFE99, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE99, true));
            formSetTable.Add(0xFE9D, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFE9D, true));
            formSetTable.Add(0xFEA1, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEA1, true));
            formSetTable.Add(0xFEA5, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEA5, true));
            formSetTable.Add(0xFEA9, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEA9, false));
            formSetTable.Add(0xFEAB, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEAB, false));
            formSetTable.Add(0xFEAD, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEAD, false));
            formSetTable.Add(0xFEAF, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEAF, false));
            formSetTable.Add(0xFEB1, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEB1, true));
            formSetTable.Add(0xFEB5, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEB5, true));
            formSetTable.Add(0xFEB9, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEB9, true));
            formSetTable.Add(0xFEBD, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEBD, true));
            formSetTable.Add(0xFEC1, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEC1, true));
            formSetTable.Add(0xFEC5, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEC5, true));
            formSetTable.Add(0xFEC9, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEC9, true));
            formSetTable.Add(0xFECD, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFECD, true));
            formSetTable.Add(0xFED1, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFED1, true));
            formSetTable.Add(0xFED5, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFED5, true));
            formSetTable.Add(0xFED9, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFED9, true));
            formSetTable.Add(0xFEDD, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEDD, true));
            formSetTable.Add(0xFEE1, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEE1, true));
            formSetTable.Add(0xFEE5, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEE5, true));
            formSetTable.Add(0xFEE9, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEE9, true));
            formSetTable.Add(0xFEED, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEED, false));
            formSetTable.Add(0xFEEF, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEEF, false));
            formSetTable.Add(0xFEF1, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEF1, true));
            formSetTable.Add(0xFB56, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFB56, true));
            formSetTable.Add(0xFB7A, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFB7A, true));
            formSetTable.Add(0xFB8A, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFB8A, false));
            formSetTable.Add(0xFB8E, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFB8E, false));
            formSetTable.Add(0xFB92, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFB92, true));
            formSetTable.Add(0xFEF5, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEF5, false));
            formSetTable.Add(0xFEF7, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEF7, false));
            formSetTable.Add(0xFEF9, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEF9, false));
            formSetTable.Add(0xFEFB, ArabicFormSet.Create((ArabicLetter.PresentationForms)0xFEFB, false));
        }

        // RVA: 0x1CCA63C
        public static char GetPresentationForm(char character)
        {
            char value;
            return presentationFormMap.TryGetValue(character, out value) ? value : character;
        }

        // RVA: 0x1CCA6E0
        public static ArabicFormSet GetFormSet(char character)
        {
            ArabicFormSet value;
            return formSetTable.TryGetValue(character, out value) ? value : null;
        }
    }
}
