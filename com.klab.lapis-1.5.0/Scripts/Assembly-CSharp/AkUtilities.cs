// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkUtilities（Wwise 工具函数，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：FixSlashes ×2、ctor，以及嵌套 ShortIDGenerator（FNV-1a 短 ID）。
// =============================================================================

using System.IO;
using System.Text;

public class AkUtilities
{
    // RVA: 0x1CBD7E0
    public static void FixSlashes(ref string path, char separatorChar, char badChar, bool addTrailingSlash)
    {
        if (string.IsNullOrEmpty(path))            // 0x1CBD834
        {
            return;
        }

        path = path.Trim();                        // 0x1CBD848
        path = path.Replace(badChar, separatorChar);   // 0x1CBD85C
        path = path.TrimStart('\\');               // 0x1CBD8A0

        if (addTrailingSlash && !path.EndsWith(separatorChar.ToString()))   // 0x1CBD8CC
        {
            path = path + separatorChar.ToString();   // 0x1CBD8F0
        }
    }

    // RVA: 0x1CBD91C
    public static void FixSlashes(ref string path)
    {
        char separatorChar = Path.DirectorySeparatorChar;              // 0x1CBD984
        char badChar = separatorChar == '\\' ? '/' : '\\';             // 0x1CBD994
        FixSlashes(ref path, separatorChar, badChar, true);            // 0x1CBD99C
    }

    // RVA: 0x1CBD9A0
    public AkUtilities()
    {
    }

    // -------------------------------------------------------------------------
    //  嵌套：短 ID 生成器
    // -------------------------------------------------------------------------
    public class ShortIDGenerator
    {
        private const uint s_prime32 = 16777619;          // 0x01000193
        private const uint s_offsetBasis32 = 2166136261;  // 0x811C9DC5
        private static byte s_hashSize;                   // 0x0
        private static uint s_mask;                       // 0x4

        // RVA: 0x1CBD9A8（HashSize = 32）
        static ShortIDGenerator()
        {
            HashSize = 32;
        }

        // RVA: 0x1CBDA38
        public static byte HashSize
        {
            get { return s_hashSize; }
            // RVA: 0x1CBD9B0
            set
            {
                s_hashSize = value;                            // 0x1CBDA10
                s_mask = ~(0xFFFFFFFFu << s_hashSize);         // 0x1CBDA28
            }
        }

        // RVA: 0x1CBC028
        public static uint Compute(string in_name)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(in_name.ToLower());   // 0x1CBC090

            uint hash = s_offsetBasis32;                                // 0x1CBC09C
            for (int i = 0; i < bytes.Length; i++)                      // 0x1CBC0C4
            {
                hash = (hash * s_prime32) ^ bytes[i];                   // 0x1CBC0D0
            }

            if (s_hashSize != 32)                                       // 0x1CBC110
            {
                hash = (hash >> s_hashSize) ^ (s_mask & hash);          // 0x1CBC144
            }

            return hash;
        }

        // RVA: 0x1CBDAA0
        public ShortIDGenerator()
        {
        }
    }
}
