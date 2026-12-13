// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.NativeTurnBasedMatch
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using NativeMatch = GooglePlayGames.Native.Cwrapper.TurnBasedMatch;
using Match = GooglePlayGames.BasicApi.Multiplayer.TurnBasedMatch;

namespace GooglePlayGames.Native.PInvoke
{
    // lambdas: 0x1C8112C Participants / 0x1C811B4 Description / 0x1C811E4 RematchId / 0x1C81214 Data / 0x1C81244 Id
    internal class NativeTurnBasedMatch : BaseReferenceHolder
    {
        // RVA: 0x1C80AC0
        internal NativeTurnBasedMatch(IntPtr selfPointer) : base(selfPointer) { }

        // RVA: 0x1C80B34
        internal uint AvailableAutomatchSlots()
        {
            return NativeMatch.TurnBasedMatch_AutomatchingSlotsAvailable(SelfPtr());
        }

        // RVA: 0x1C80B4C
        internal ulong CreationTime()
        {
            return NativeMatch.TurnBasedMatch_CreationTime(SelfPtr());
        }

        private UIntPtr ParticipantsLength()
        {
            return NativeMatch.TurnBasedMatch_Participants_Length(SelfPtr());
        }

        private MultiplayerParticipant ParticipantsElement(UIntPtr index)
        {
            return new MultiplayerParticipant(
                NativeMatch.TurnBasedMatch_Participants_GetElement(SelfPtr(), index));
        }

        // RVA: 0x1C80B64
        internal IEnumerable<MultiplayerParticipant> Participants()
        {
            return PInvokeUtilities.ToEnumerable(ParticipantsLength(), ParticipantsElement);
        }

        // RVA: 0x1C71A7C
        internal uint Version()
        {
            return NativeMatch.TurnBasedMatch_Version(SelfPtr());
        }

        // RVA: 0x1C80C2C
        internal uint Variant()
        {
            return NativeMatch.TurnBasedMatch_Variant(SelfPtr());
        }

        // RVA: 0x1C7243C
        internal ParticipantResults Results()
        {
            return new ParticipantResults(
                NativeMatch.TurnBasedMatch_ParticipantResults(SelfPtr()));
        }

        // RVA: 0x1C71DFC
        internal MultiplayerParticipant ParticipantWithId(string participantId)
        {
            foreach (MultiplayerParticipant participant in Participants())
            {
                if (participant.Id() == participantId) return participant;
            }
            return null;
        }

        // RVA: 0x1C80CB8
        internal MultiplayerParticipant PendingParticipant()
        {
            return new MultiplayerParticipant(
                NativeMatch.TurnBasedMatch_PendingParticipant(SelfPtr()));
        }

        // RVA: 0x1C80D58
        internal Types.MatchStatus MatchStatus()
        {
            return NativeMatch.TurnBasedMatch_Status(SelfPtr());
        }

        // RVA: 0x1C80D70
        internal string Description()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeMatch.TurnBasedMatch_Description(
                    SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C80E00
        internal bool HasRematchId()
        {
            return NativeMatch.TurnBasedMatch_HasRematchId(SelfPtr());
        }

        // RVA: 0x1C80E88
        internal string RematchId()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeMatch.TurnBasedMatch_RematchId(
                    SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C80F18
        internal byte[] Data()
        {
            return PInvokeUtilities.OutParamsToArray<byte>(
                (out_bytes, out_size) => NativeMatch.TurnBasedMatch_Data(
                    SelfPtr(), out_bytes, out_size));
        }

        // RVA: 0x1C81014
        internal string Id()
        {
            return PInvokeUtilities.OutParamsToString(
                (out_string, out_size) => NativeMatch.TurnBasedMatch_Id(
                    SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C810A4
        protected override void CallDispose(HandleRef selfPointer)
        {
            NativeMatch.TurnBasedMatch_Dispose(selfPointer);
        }

        // RVA: 0x1C70420
        internal Match AsTurnBasedMatch(string selfPlayerId)
        {
            List<Participant> participants = new List<Participant>();
            string selfParticipantId = null;

            foreach (MultiplayerParticipant nativeParticipant in Participants())
            {
                Participant participant = nativeParticipant.AsParticipant();
                participants.Add(participant);
                if (participant.ParticipantId == selfPlayerId) selfParticipantId = selfPlayerId;
            }

            MultiplayerParticipant pending = PendingParticipant();
            string pendingParticipantId = pending != null && pending.Valid()
                ? pending.Id()
                : null;

            Types.MatchStatus nativeStatus = MatchStatus();
            return new Match(Id(), Data(), HasRematchId(), selfParticipantId, participants,
                AvailableAutomatchSlots(), pendingParticipantId, ToTurnStatus(nativeStatus),
                ToMatchStatus(pendingParticipantId, nativeStatus), Variant(), Version());
        }

        // RVA: 0x1C810B4
        private static Match.MatchTurnStatus ToTurnStatus(Types.MatchStatus status)
        {
            switch (status)
            {
                case Types.MatchStatus.INVITED: return Match.MatchTurnStatus.Invited;
                case Types.MatchStatus.THEIR_TURN: return Match.MatchTurnStatus.TheirTurn;
                case Types.MatchStatus.MY_TURN: return Match.MatchTurnStatus.MyTurn;
                case Types.MatchStatus.PENDING_COMPLETION:
                case Types.MatchStatus.COMPLETED:
                case Types.MatchStatus.CANCELED:
                case Types.MatchStatus.EXPIRED: return Match.MatchTurnStatus.Complete;
                default: return Match.MatchTurnStatus.Unknown;
            }
        }

        // RVA: 0x1C810D8
        private static Match.MatchStatus ToMatchStatus(string pendingParticipantId,
            Types.MatchStatus status)
        {
            switch (status)
            {
                case Types.MatchStatus.INVITED:
                case Types.MatchStatus.THEIR_TURN:
                case Types.MatchStatus.MY_TURN: return Match.MatchStatus.Active;
                case Types.MatchStatus.PENDING_COMPLETION:
                case Types.MatchStatus.COMPLETED: return Match.MatchStatus.Complete;
                case Types.MatchStatus.CANCELED: return Match.MatchStatus.Cancelled;
                case Types.MatchStatus.EXPIRED: return Match.MatchStatus.Expired;
                default: return Match.MatchStatus.Unknown;
            }
        }

        // RVA: 0x1C79350
        internal static NativeTurnBasedMatch FromPointer(IntPtr selfPointer)
        {
            if (PInvokeUtilities.IsNull(selfPointer)) return null;
            return new NativeTurnBasedMatch(selfPointer);
        }
    }
}
