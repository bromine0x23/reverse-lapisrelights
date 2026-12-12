// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ThaiUtils.ThaiLetter
//  来源：Il2CppDumper 元数据（嵌套枚举，命名空间为 ThaiUtils）
//  说明：ThaiTable.CreateTable 通过 Enum.GetValues(typeof(...)) 遍历这些枚举
//        填充字符集合；枚举值即 Unicode 码点。
// =============================================================================

namespace ThaiUtils
{
    public static class ThaiLetter
    {
        public enum Consonants
        {
            KoKai = 0x0E01,
            KhoKhai = 0x0E02,
            KhoKhuat = 0x0E03,
            KhoKhwai = 0x0E04,
            KhoKhon = 0x0E05,
            KhoRankhang = 0x0E06,
            NgoNgu = 0x0E07,
            ChoChan = 0x0E08,
            ChoChing = 0x0E09,
            ChoChang = 0x0E0A,
            SoSo = 0x0E0B,
            ChoChoe = 0x0E0C,
            YoYing = 0x0E0D,
            DoChada = 0x0E0E,
            ToPatak = 0x0E0F,
            ThoThan = 0x0E10,
            ThoNangmontho = 0x0E11,
            ThoPhuthao = 0x0E12,
            NoNen = 0x0E13,
            DoDek = 0x0E14,
            ToTao = 0x0E15,
            ThoThung = 0x0E16,
            ThoThahan = 0x0E17,
            ThoThong = 0x0E18,
            NoNu = 0x0E19,
            BoBaimai = 0x0E1A,
            PoPla = 0x0E1B,
            PhoPhung = 0x0E1C,
            FoFa = 0x0E1D,
            PhoPhan = 0x0E1E,
            FoFan = 0x0E1F,
            PhoSamphao = 0x0E20,
            MoMa = 0x0E21,
            RoRua = 0x0E23,
            Ru = 0x0E24,
            LoLing = 0x0E25,
            Lu = 0x0E26,
            SoSala = 0x0E28,
            SoRusi = 0x0E29,
            SoSua = 0x0E2A,
            HoHip = 0x0E2B,
            LoChula = 0x0E2C,
            HoNokhuk = 0x0E2E
        }

        public enum VagueConsonants
        {
            YoYak = 0x0E22,
            WoWaen = 0x0E27,
            OAng = 0x0E2D
        }

        public enum LeftVowels
        {
            SaraE = 0x0E40,
            SaraAe = 0x0E41,
            SaraO = 0x0E42,
            SaraAiMaimuan = 0x0E43,
            SaraAiMaimulai = 0x0E44
        }

        public enum RightVowels
        {
            SaraA = 0x0E30,
            SaraAa = 0x0E32,
            Lakkhangyao = 0x0E45
        }

        public enum SaraAm
        {
            SaraAm = 0x0E33
        }

        public enum TopVowels
        {
            MaiHanAkat = 0x0E31,
            SaraI = 0x0E34,
            SaraIi = 0x0E35,
            SaraUe = 0x0E36,
            SaraUee = 0x0E37,
            Maitaikhu = 0x0E47,
            Nikhahit = 0x0E4D,
            Yamakkan = 0x0E4E
        }

        public enum BottomVowels
        {
            SaraU = 0x0E38,
            SaraUu = 0x0E39,
            Phinthu = 0x0E3A
        }

        public enum ToneMarks
        {
            MaiEk = 0x0E48,
            MaiTho = 0x0E49,
            MaiTri = 0x0E4A,
            MaiChattawa = 0x0E4B,
            Thanthakhat = 0x0E4C
        }

        // 游戏自定义扩展字符（CreateTable 未使用，由 ThaiTextConverter 引用）
        public enum ExConstants
        {
            YoYing = 0xE001,
            ThoThan = 0xE002
        }
    }
}
