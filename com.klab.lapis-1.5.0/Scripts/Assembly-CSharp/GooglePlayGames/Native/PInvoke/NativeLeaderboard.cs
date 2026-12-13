// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativeLeaderboard
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
    // lambda Title: 0x1C7E3CC
    internal class NativeLeaderboard : BaseReferenceHolder
    {
        // RVA: 0x1C7E348
        internal NativeLeaderboard(IntPtr selfPtr) : base(selfPtr) { }

        // RVA: 0x1C7E3BC
        protected override void CallDispose(HandleRef selfPointer)
        {
            Leaderboard.Leaderboard_Dispose(selfPointer);
        }

        // RVA: 0x1C7A924
        internal string Title()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => Leaderboard.Leaderboard_Name(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C77C40
        internal static NativeLeaderboard FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new NativeLeaderboard(pointer);
        }
    }
}
