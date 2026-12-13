// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativePlayer
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using NativePlayerHandle = GooglePlayGames.Native.Cwrapper.Player;
using Player = GooglePlayGames.BasicApi.Multiplayer.Player;

namespace GooglePlayGames.Native.PInvoke
{
    // lambdas: 0x1C7EE7C Id / 0x1C7EEAC Name / 0x1C7EEDC AvatarURL
    internal class NativePlayer : BaseReferenceHolder
    {
        // RVA: 0x1C7BEB4
        internal NativePlayer(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C7ECBC
        internal string Id()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativePlayerHandle.Player_Id(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7ED4C
        internal string Name()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativePlayerHandle.Player_Name(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7EDDC
        internal string AvatarURL()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativePlayerHandle.Player_AvatarUrl(SelfPtr(),
                    Types.ImageResolution.ICON, out_string, out_size));
        }

        // RVA: 0x1C7EE6C
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativePlayerHandle.Player_Dispose(selfPointer);
        }

        // RVA: 0x1C7BFC8
        internal Player AsPlayer()
        {
            return new Player(Name(), Id(), AvatarURL());
        }
    }
}
