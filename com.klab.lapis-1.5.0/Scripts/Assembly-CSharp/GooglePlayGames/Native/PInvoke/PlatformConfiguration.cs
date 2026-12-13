// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.PlatformConfiguration
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
    internal abstract class PlatformConfiguration : BaseReferenceHolder
    {
        protected PlatformConfiguration() { }

        // RVA: 0x1C75ECC
        protected PlatformConfiguration(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C79728
        internal HandleRef AsHandle()
        {
            return SelfPtr();
        }
    }
}
