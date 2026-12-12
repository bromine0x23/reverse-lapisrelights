// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ArabicUtils.ArabicLetter
//  来源：Il2CppDumper 元数据 + libil2cpp.so / IsilDump（逐指令还原）
//  已还原：cctor(0x1CCA598)、IsArabic(0x1CCA348)、IsArabicWithoutNumber(0x1CCA448)、
//          IsExistArabic(0x1CCA288)。
// =============================================================================

namespace ArabicUtils
{
    public static class ArabicLetter
    {
        public static readonly int BlockBegin;                 // 0x0  = 0x600
        public static readonly int BlockEnd;                   // 0x4  = 0x6FF
        public static readonly int PresentationBlockBegin;     // 0x8  = 0xFB50
        public static readonly int PresentationBlockEnd;       // 0xC  = 0xFEFF
        public static char InvalidUnicodeCharacter;            // 0x10 = '\uFFFF'
        public static int ArabicDigitZero;                     // 0x14 = 0x660
        public static int ArabicDigitNine;                     // 0x18 = 0x669

        // RVA: 0x1CCA598
        static ArabicLetter()
        {
            BlockBegin = 0x600;
            BlockEnd = 0x6FF;
            PresentationBlockBegin = 0xFB50;
            PresentationBlockEnd = 0xFEFF;
            InvalidUnicodeCharacter = '\uFFFF';
            ArabicDigitZero = 0x660;
            ArabicDigitNine = 0x669;
        }

        // RVA: 0x1CCA348
        public static bool IsArabic(char character)
        {
            if (character >= BlockBegin && character <= BlockEnd)
            {
                return true;
            }

            return character >= PresentationBlockBegin && character <= PresentationBlockEnd;
        }

        // RVA: 0x1CCA448
        public static bool IsArabicWithoutNumber(char character)
        {
            if (character >= BlockBegin && character <= BlockEnd)
            {
                if (character >= ArabicDigitZero && character <= ArabicDigitNine)
                {
                    return false;
                }

                return true;
            }

            return character >= PresentationBlockBegin && character <= PresentationBlockEnd;
        }

        // RVA: 0x1CCA288
        public static bool IsExistArabic(string str)
        {
            for (int i = 0; i < str.Length; i++)
            {
                if (IsArabic(str[i]))
                {
                    return true;
                }
            }

            return false;
        }

        public enum Plain
        {
            Hamza = 1569,
            AlefMaddaAbove = 1570,
            AlefHamzaAbove = 1571,
            WawHamzaAbove = 1572,
            AlefHamzaBelow = 1573,
            YehHamzaAboove = 1574,
            Alef = 1575,
            Beh = 1576,
            TehMarbuta = 1577,
            Teh = 1578,
            Theh = 1579,
            Jeem = 1580,
            Hah = 1581,
            Khah = 1582,
            Dal = 1583,
            Thal = 1584,
            Reh = 1585,
            Zain = 1586,
            Seen = 1587,
            Sheen = 1588,
            Sad = 1589,
            Dad = 1590,
            Tah = 1591,
            Zah = 1592,
            Ain = 1593,
            Ghain = 1594,
            Feh = 1601,
            Qaf = 1602,
            Kaf = 1603,
            Lam = 1604,
            Meem = 1605,
            Noon = 1606,
            Heh = 1607,
            Waw = 1608,
            AlefMaksura = 1609,
            Yeh = 1610,
            Peh = 1662,
            Tcheh = 1670,
            Jeh = 1688,
            Keheh = 1705,
            Gaf = 1711,
        }

        public enum PresentationForms
        {
            Hamza = 65152,
            AlefMaddaAbove = 65153,
            AlefHamzaAbove = 65155,
            WawHamzaAbove = 65157,
            AlefHamzaBelow = 65159,
            YehHamzaAboove = 65161,
            Alef = 65165,
            Beh = 65167,
            TehMarbuta = 65171,
            Teh = 65173,
            Theh = 65177,
            Jeem = 65181,
            Hah = 65185,
            Khah = 65189,
            Dal = 65193,
            Thal = 65195,
            Reh = 65197,
            Zain = 65199,
            Seen = 65201,
            Sheen = 65205,
            Sad = 65209,
            Dad = 65213,
            Tah = 65217,
            Zah = 65221,
            Ain = 65225,
            Ghain = 65229,
            Feh = 65233,
            Qaf = 65237,
            Kaf = 65241,
            Lam = 65245,
            Meem = 65249,
            Noon = 65253,
            Heh = 65257,
            Waw = 65261,
            AlefMaksura = 65263,
            Yeh = 65265,
            Peh = 64342,
            Tcheh = 64378,
            Jeh = 64394,
            Keheh = 64398,
            Gaf = 64402,
            LamAlefMaddaAbove = 65269,
            LamAlefHamzaAbove = 65271,
            LamAlefHamzaBelow = 65273,
            LamAlef = 65275,
        }

        public enum Shakl
        {
            Fathatan = 1611,
            Dammatan = 1612,
            Kasratan = 1613,
            Fatha = 1614,
            Damma = 1615,
            Kasra = 1616,
            Shadda = 1617,
            Sukun = 1618,
            MaddahAbove = 1619,
            HamzaAbove = 1620,
            HamzaBelow = 1621,
            SubscriptAlef = 1622,
            InvertedDamma = 1623,
            MarkNoonGhunna = 1624,
            Zwarakay = 1625,
            VowelSignSmallVAbove = 1626,
            VowelSignInvertedSmallVAbove = 1627,
            VowelSignDotBelow = 1628,
            ReversedDamma = 1629,
            FathaTwoDots = 1630,
            WavyHamzaBelow = 1631,
            SuperscriptAlef = 1648,
            ShaddaDammatan = 64606,
            ShaddaKasratan = 64607,
            ShaddaFatha = 64608,
            ShaddaDamma = 64609,
            ShaddaKasra = 64610,
            ShaddaSuperscriptAlef = 64611,
        }
    }
}
