// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.MultiplayerParticipant
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using NativeParticipant = GooglePlayGames.Native.Cwrapper.MultiplayerParticipant;

namespace GooglePlayGames.Native.PInvoke
{
    // .cctor 0x1C7C0F8 / lambdas: 0x1C7C208 DisplayName, 0x1C7C238 Id
    internal class MultiplayerParticipant : BaseReferenceHolder
    {
        // RVA: 0x1C7B75C
        internal MultiplayerParticipant(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C7BD30
        internal Types.ParticipantStatus Status()
        {
            return NativeParticipant.MultiplayerParticipant_Status(SelfPtr());
        }

        // RVA: 0x1C7BD48
        internal bool IsConnectedToRoom()
        {
            return NativeParticipant.MultiplayerParticipant_IsConnectedToRoom(SelfPtr());
        }

        // RVA: 0x1C7BD94
        internal string DisplayName()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeParticipant.MultiplayerParticipant_DisplayName(
                    SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7BE24
        internal NativePlayer Player()
        {
            return new NativePlayer(NativeParticipant.MultiplayerParticipant_Player(SelfPtr()));
        }

        // RVA: 0x1C7BF28
        internal string Id()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeParticipant.MultiplayerParticipant_Id(
                    SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7B7D0
        internal bool Valid()
        {
            return NativeParticipant.MultiplayerParticipant_Valid(SelfPtr());
        }

        // RVA: 0x1C7BFB8
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeParticipant.MultiplayerParticipant_Dispose(selfPointer);
        }

        // RVA: 0x1C7BB60
        internal Participant AsParticipant()
        {
            Participant.ParticipantStatus status;
            switch (Status())
            {
                case Types.ParticipantStatus.NOT_INVITED_YET: status = Participant.ParticipantStatus.NotInvitedYet; break;
                case Types.ParticipantStatus.INVITED: status = Participant.ParticipantStatus.Invited; break;
                case Types.ParticipantStatus.JOINED: status = Participant.ParticipantStatus.Joined; break;
                case Types.ParticipantStatus.DECLINED: status = Participant.ParticipantStatus.Declined; break;
                case Types.ParticipantStatus.LEFT: status = Participant.ParticipantStatus.Left; break;
                case Types.ParticipantStatus.FINISHED: status = Participant.ParticipantStatus.Finished; break;
                case Types.ParticipantStatus.UNRESPONSIVE: status = Participant.ParticipantStatus.Unresponsive; break;
                default: status = Participant.ParticipantStatus.Unknown; break;
            }

            return new Participant(DisplayName(), Id(), status, Player()?.AsPlayer(),
                IsConnectedToRoom());
        }

        // RVA: 0x1C7C064
        internal static MultiplayerParticipant FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer)) return null;
            return new MultiplayerParticipant(pointer);
        }

        // RVA: 0x1C71D90
        internal static MultiplayerParticipant AutomatchingSentinel()
        {
            return new MultiplayerParticipant(Sentinels.Sentinels_AutomatchingParticipant());
        }
    }
}
