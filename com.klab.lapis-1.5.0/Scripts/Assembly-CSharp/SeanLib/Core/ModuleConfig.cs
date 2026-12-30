// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ModuleConfig（模块配置，SeanLib.Core）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;

namespace SeanLib.Core
{
    [Serializable]
    public class ModuleConfig
    {
        public string ModuleName;              // 0x10
        public string ModuleVersion;           // 0x18
        public List<string> RefrencesModule;   // 0x20

        // RVA: 0x1951604
        public ModuleConfig()
        {
            RefrencesModule = new List<string>();
        }

        // RVA: -1（常量，无方法）
        public struct ModuleKeys
        {
            public const string ModuleName = "ModuleName";
            public const string ModuleVersion = "ModuleVersion";
        }
    }
}
