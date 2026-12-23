// <copyright file="TurnBasedManager.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc. All Rights Reserved.
//
//  Licensed under the Apache License, Version 2.0 (the "License");
//  you may not use this file except in compliance with the License.
//  You may obtain a copy of the License at
//
//  http://www.apache.org/licenses/LICENSE-2.0
//
//  Unless required by applicable law or agreed to in writing, software
//  distributed under the License is distributed on an "AS IS" BASIS,
//  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//  See the License for the specific language governing permissions and
//    limitations under the License.
// </copyright>
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using System.Collections.Generic;
    using GooglePlayGames.OurUtils;
    using GooglePlayGames.Native.Cwrapper;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using MultiplayerStatus = GooglePlayGames.Native.Cwrapper.CommonErrorStatus.MultiplayerStatus;

    internal class TurnBasedManager
    {
        private readonly GameServices mGameServices;
        // RVA: 0x17F9114
        internal TurnBasedManager(GameServices services)
        {
            this.mGameServices = services;
        }

        internal delegate void TurnBasedMatchCallback(TurnBasedMatchResponse response);
        // RVA: 0x17F9140
        internal void GetMatch(string matchId, Action<TurnBasedMatchResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_FetchMatch(mGameServices.AsHandle(), matchId, InternalTurnBasedMatchCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F8D3C
        [AOT.MonoPInvokeCallback(typeof(TurnBasedMultiplayerManager.TurnBasedMatchCallback))]
        internal static void InternalTurnBasedMatchCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("TurnBasedManager#InternalTurnBasedMatchCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F92A8
        internal void CreateMatch(TurnBasedMatchConfig config, Action<TurnBasedMatchResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_CreateTurnBasedMatch(mGameServices.AsHandle(), config.AsPointer(), InternalTurnBasedMatchCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F9380
        internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_ShowPlayerSelectUI(mGameServices.AsHandle(), minimumPlayers, maxiumPlayers, allowAutomatching, InternalPlayerSelectUIcallback, Callbacks.ToIntPtr(callback, PlayerSelectUIResponse.FromPointer));
        }

        // RVA: 0x17F8DC4
        [AOT.MonoPInvokeCallback(typeof(TurnBasedMultiplayerManager.PlayerSelectUICallback))]
        internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("TurnBasedManager#PlayerSelectUICallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F94BC
        internal void GetAllTurnbasedMatches(Action<TurnBasedMatchesResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_FetchMatches(mGameServices.AsHandle(), InternalTurnBasedMatchesCallback, Callbacks.ToIntPtr<TurnBasedMatchesResponse>(callback, TurnBasedMatchesResponse.FromPointer));
        }

        // RVA: 0x17F8E4C
        [AOT.MonoPInvokeCallback(typeof(TurnBasedMultiplayerManager.TurnBasedMatchesCallback))]
        internal static void InternalTurnBasedMatchesCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("TurnBasedManager#TurnBasedMatchesCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F95D8
        internal void AcceptInvitation(MultiplayerInvitation invitation, Action<TurnBasedMatchResponse> callback)
        {
            Logger.d("Accepting invitation: " + invitation.AsPointer().ToInt64());
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_AcceptInvitation(mGameServices.AsHandle(), invitation.AsPointer(), InternalTurnBasedMatchCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F9744
        internal void DeclineInvitation(MultiplayerInvitation invitation)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_DeclineInvitation(mGameServices.AsHandle(), invitation.AsPointer());
        }

        // RVA: 0x17F97A4
        internal void TakeTurn(NativeTurnBasedMatch match, byte[] data, MultiplayerParticipant nextParticipant, Action<TurnBasedMatchResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TakeMyTurn(mGameServices.AsHandle(), match.AsPointer(), data, new UIntPtr((uint)data.Length), // Just pass along the old results. Technically the API allows updates here, but
            // we never need them.
            match.Results().AsPointer(), nextParticipant.AsPointer(), InternalTurnBasedMatchCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F8ED4
        [AOT.MonoPInvokeCallback(typeof(TurnBasedMultiplayerManager.MatchInboxUICallback))]
        internal static void InternalMatchInboxUICallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("TurnBasedManager#MatchInboxUICallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F98EC
        internal void ShowInboxUI(Action<MatchInboxUIResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_ShowMatchInboxUI(mGameServices.AsHandle(), InternalMatchInboxUICallback, Callbacks.ToIntPtr<MatchInboxUIResponse>(callback, MatchInboxUIResponse.FromPointer));
        }

        // RVA: 0x17F8F5C
        [AOT.MonoPInvokeCallback(typeof(TurnBasedMultiplayerManager.MultiplayerStatusCallback))]
        internal static void InternalMultiplayerStatusCallback(MultiplayerStatus status, IntPtr data)
        {
            Logger.d("InternalMultiplayerStatusCallback: " + status);
            var callback = Callbacks.IntPtrToTempCallback<Action<MultiplayerStatus>>(data);
            try
            {
                callback(status);
            }
            catch (Exception e)
            {
                Logger.e("Error encountered executing InternalMultiplayerStatusCallback. " + "Smothering to avoid passing exception into Native: " + e);
            }
        }

        // RVA: 0x17F9A08
        internal void LeaveDuringMyTurn(NativeTurnBasedMatch match, MultiplayerParticipant nextParticipant, Action<MultiplayerStatus> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_LeaveMatchDuringMyTurn(mGameServices.AsHandle(), match.AsPointer(), nextParticipant.AsPointer(), InternalMultiplayerStatusCallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x17F9B20
        internal void FinishMatchDuringMyTurn(NativeTurnBasedMatch match, byte[] data, ParticipantResults results, Action<TurnBasedMatchResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_FinishMatchDuringMyTurn(mGameServices.AsHandle(), match.AsPointer(), data, new UIntPtr((uint)data.Length), results.AsPointer(), InternalTurnBasedMatchCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F9C4C
        internal void ConfirmPendingCompletion(NativeTurnBasedMatch match, Action<TurnBasedMatchResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_ConfirmPendingCompletion(mGameServices.AsHandle(), match.AsPointer(), InternalTurnBasedMatchCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F9D24
        internal void LeaveMatchDuringTheirTurn(NativeTurnBasedMatch match, Action<MultiplayerStatus> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_LeaveMatchDuringTheirTurn(mGameServices.AsHandle(), match.AsPointer(), InternalMultiplayerStatusCallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x17F9E20
        internal void CancelMatch(NativeTurnBasedMatch match, Action<MultiplayerStatus> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_CancelMatch(mGameServices.AsHandle(), match.AsPointer(), InternalMultiplayerStatusCallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x17F9F1C
        internal void Rematch(NativeTurnBasedMatch match, Action<TurnBasedMatchResponse> callback)
        {
            TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_Rematch(mGameServices.AsHandle(), match.AsPointer(), InternalTurnBasedMatchCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F9200
        private static IntPtr ToCallbackPointer(Action<TurnBasedMatchResponse> callback)
        {
            return Callbacks.ToIntPtr<TurnBasedMatchResponse>(callback, TurnBasedMatchResponse.FromPointer);
        }

        internal class MatchInboxUIResponse : BaseReferenceHolder
        {
            // RVA: 0x17F9FF4
            internal MatchInboxUIResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17FA06C
            internal CommonErrorStatus.UIStatus UiStatus()
            {
                return TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_MatchInboxUIResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17FA088
            internal NativeTurnBasedMatch Match()
            {
                if (UiStatus() != CommonErrorStatus.UIStatus.VALID)
                {
                    return null;
                }

                return new NativeTurnBasedMatch(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_MatchInboxUIResponse_GetMatch(SelfPtr()));
            }

            // RVA: 0x17FA128
            protected override void CallDispose(HandleRef selfPointer)
            {
                TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_MatchInboxUIResponse_Dispose(selfPointer);
            }

            // RVA: 0x17FA138
            internal static MatchInboxUIResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new MatchInboxUIResponse(pointer);
            }
        }

        internal class TurnBasedMatchResponse : BaseReferenceHolder
        {
            // RVA: 0x17FA5A8
            internal TurnBasedMatchResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17FA620
            internal CommonErrorStatus.MultiplayerStatus ResponseStatus()
            {
                return TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17FA63C
            internal bool RequestSucceeded()
            {
                return ResponseStatus() > 0;
            }

            // RVA: 0x17FA664
            internal NativeTurnBasedMatch Match()
            {
                if (!RequestSucceeded())
                {
                    return null;
                }

                return new NativeTurnBasedMatch(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchResponse_GetMatch(SelfPtr()));
            }

            // RVA: 0x17FA708
            protected override void CallDispose(HandleRef selfPointer)
            {
                TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchResponse_Dispose(selfPointer);
            }

            // RVA: 0x17FA718
            internal static TurnBasedMatchResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new TurnBasedMatchResponse(pointer);
            }
        }

        internal class TurnBasedMatchesResponse : BaseReferenceHolder
        {
            // RVA: 0x17FA7B4
            internal TurnBasedMatchesResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17FA82C
            protected override void CallDispose(HandleRef selfPointer)
            {
                TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_Dispose(SelfPtr());
            }

            // RVA: 0x17FA848
            internal CommonErrorStatus.MultiplayerStatus Status()
            {
                return TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17FA864
            internal IEnumerable<MultiplayerInvitation> Invitations()
            {
                return PInvokeUtilities.ToEnumerable(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_Length(SelfPtr()), index => new MultiplayerInvitation(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_GetElement(SelfPtr(), index)));
            }

            // RVA: 0x17FA930
            internal int InvitationCount()
            {
                UIntPtr ptr = TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetInvitations_Length(SelfPtr());
                return (int)ptr.ToUInt32();
            }

            // RVA: 0x17FA968
            internal IEnumerable<NativeTurnBasedMatch> MyTurnMatches()
            {
                return PInvokeUtilities.ToEnumerable(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_Length(SelfPtr()), index => new NativeTurnBasedMatch(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_GetElement(SelfPtr(), index)));
            }

            // RVA: 0x17FAA34
            internal int MyTurnMatchesCount()
            {
                UIntPtr ptr = TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetMyTurnMatches_Length(SelfPtr());
                return (int)ptr.ToUInt32();
            }

            // RVA: 0x17FAA6C
            internal IEnumerable<NativeTurnBasedMatch> TheirTurnMatches()
            {
                return PInvokeUtilities.ToEnumerable(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_Length(SelfPtr()), index => new NativeTurnBasedMatch(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_GetElement(SelfPtr(), index)));
            }

            // RVA: 0x17FAB38
            internal int TheirTurnMatchesCount()
            {
                UIntPtr ptr = TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetTheirTurnMatches_Length(SelfPtr());
                return (int)ptr.ToUInt32();
            }

            // RVA: 0x17FAB70
            internal IEnumerable<NativeTurnBasedMatch> CompletedMatches()
            {
                return PInvokeUtilities.ToEnumerable(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_Length(SelfPtr()), index => new NativeTurnBasedMatch(TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_GetElement(SelfPtr(), index)));
            }

            // RVA: 0x17FAC3C
            internal int CompletedMatchesCount()
            {
                UIntPtr ptr = TurnBasedMultiplayerManager.TurnBasedMultiplayerManager_TurnBasedMatchesResponse_GetCompletedMatches_Length(SelfPtr());
                return (int)ptr.ToUInt32();
            }

            // RVA: 0x17FAC74
            internal static TurnBasedMatchesResponse FromPointer(IntPtr pointer)
            {
                if (PInvokeUtilities.IsNull(pointer))
                {
                    return null;
                }

                return new TurnBasedMatchesResponse(pointer);
            }
        }
    }
}
