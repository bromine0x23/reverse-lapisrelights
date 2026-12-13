// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativeScorePageToken
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
    internal class NativeScorePageToken : BaseReferenceHolder
    {
        // RVA: 0x1C7A59C
        internal NativeScorePageToken(IntPtr selfPtr) : base(selfPtr) { }

        // RVA: 0x1C7FC2C
        protected override void CallDispose(HandleRef selfPointer)
        {
            ScorePage.ScorePage_ScorePageToken_Dispose(selfPointer);
        }
    }
}
