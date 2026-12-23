// <copyright file="RealtimeManager.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc.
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
    using System.Linq;
    using GooglePlayGames.OurUtils;
    using GooglePlayGames.BasicApi.Multiplayer;
    using System.Collections.Generic;
    using C = GooglePlayGames.Native.Cwrapper.RealTimeMultiplayerManager;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using MultiplayerStatus = GooglePlayGames.Native.Cwrapper.CommonErrorStatus.MultiplayerStatus;
    using System.Runtime.InteropServices;

    internal class RealtimeManager
    {
        private readonly GameServices mGameServices;
        // RVA: 0x17F51C4
        internal RealtimeManager(GameServices gameServices)
        {
            this.mGameServices = Misc.CheckNotNull(gameServices);
        }

        // RVA: 0x17F5234
        internal void CreateRoom(RealtimeRoomConfig config, RealTimeEventListenerHelper helper, Action<RealTimeRoomResponse> callback)
        {
            C.RealTimeMultiplayerManager_CreateRealTimeRoom(mGameServices.AsHandle(), config.AsPointer(), helper.AsPointer(), InternalRealTimeRoomCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F53D0
        internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback)
        {
            C.RealTimeMultiplayerManager_ShowPlayerSelectUI(mGameServices.AsHandle(), minimumPlayers, maxiumPlayers, allowAutomatching, InternalPlayerSelectUIcallback, Callbacks.ToIntPtr(callback, PlayerSelectUIResponse.FromPointer));
        }

        // RVA: 0x17F4BE8
        [AOT.MonoPInvokeCallback(typeof(C.PlayerSelectUICallback))]
        internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("RealtimeManager#PlayerSelectUICallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F4C70
        [AOT.MonoPInvokeCallback(typeof(C.RealTimeRoomCallback))]
        internal static void InternalRealTimeRoomCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("RealtimeManager#InternalRealTimeRoomCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F4CF8
        [AOT.MonoPInvokeCallback(typeof(C.RoomInboxUICallback))]
        internal static void InternalRoomInboxUICallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("RealtimeManager#InternalRoomInboxUICallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F550C
        internal void ShowRoomInboxUI(Action<RoomInboxUIResponse> callback)
        {
            C.RealTimeMultiplayerManager_ShowRoomInboxUI(mGameServices.AsHandle(), InternalRoomInboxUICallback, Callbacks.ToIntPtr(callback, RoomInboxUIResponse.FromPointer));
        }

        // RVA: 0x17F5628
        internal void ShowWaitingRoomUI(NativeRealTimeRoom room, uint minimumParticipantsBeforeStarting, Action<WaitingRoomUIResponse> callback)
        {
            Misc.CheckNotNull(room);
            C.RealTimeMultiplayerManager_ShowWaitingRoomUI(mGameServices.AsHandle(), room.AsPointer(), minimumParticipantsBeforeStarting, InternalWaitingRoomUICallback, Callbacks.ToIntPtr(callback, WaitingRoomUIResponse.FromPointer));
        }

        // RVA: 0x17F4D80
        [AOT.MonoPInvokeCallback(typeof(C.WaitingRoomUICallback))]
        internal static void InternalWaitingRoomUICallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("RealtimeManager#InternalWaitingRoomUICallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F4E08
        [AOT.MonoPInvokeCallback(typeof(C.FetchInvitationsCallback))]
        internal static void InternalFetchInvitationsCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("RealtimeManager#InternalFetchInvitationsCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F5788
        internal void FetchInvitations(Action<FetchInvitationsResponse> callback)
        {
            C.RealTimeMultiplayerManager_FetchInvitations(mGameServices.AsHandle(), InternalFetchInvitationsCallback, Callbacks.ToIntPtr(callback, FetchInvitationsResponse.FromPointer));
        }

        // RVA: 0x17F4E90
        [AOT.MonoPInvokeCallback(typeof(C.LeaveRoomCallback))]
        internal static void InternalLeaveRoomCallback(Status.ResponseStatus response, IntPtr data)
        {
            Logger.d("Entering internal callback for InternalLeaveRoomCallback");
            Action<Status.ResponseStatus> callback = Callbacks.IntPtrToTempCallback<Action<Status.ResponseStatus>>(data);
            if (callback == null)
            {
                return;
            }

            try
            {
                callback(response);
            }
            catch (Exception e)
            {
                Logger.e("Error encountered executing InternalLeaveRoomCallback. " + "Smothering to avoid passing exception into Native: " + e);
            }
        }

        // RVA: 0x17F58A4
        internal void LeaveRoom(NativeRealTimeRoom room, Action<Status.ResponseStatus> callback)
        {
            C.RealTimeMultiplayerManager_LeaveRoom(mGameServices.AsHandle(), room.AsPointer(), InternalLeaveRoomCallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x17F59A0
        internal void AcceptInvitation(MultiplayerInvitation invitation, RealTimeEventListenerHelper listener, Action<RealTimeRoomResponse> callback)
        {
            C.RealTimeMultiplayerManager_AcceptInvitation(mGameServices.AsHandle(), invitation.AsPointer(), listener.AsPointer(), InternalRealTimeRoomCallback, ToCallbackPointer(callback));
        }

        // RVA: 0x17F5A94
        internal void DeclineInvitation(MultiplayerInvitation invitation)
        {
            C.RealTimeMultiplayerManager_DeclineInvitation(mGameServices.AsHandle(), invitation.AsPointer());
        }

        // RVA: 0x17F5AF4
        internal void SendReliableMessage(NativeRealTimeRoom room, MultiplayerParticipant participant, byte[] data, Action<Status.MultiplayerStatus> callback)
        {
            C.RealTimeMultiplayerManager_SendReliableMessage(mGameServices.AsHandle(), room.AsPointer(), participant.AsPointer(), data, PInvokeUtilities.ArrayToSizeT(data), InternalSendReliableMessageCallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x17F5010
        [AOT.MonoPInvokeCallback(typeof(C.SendReliableMessageCallback))]
        internal static void InternalSendReliableMessageCallback(Status.MultiplayerStatus response, IntPtr data)
        {
            Logger.d("Entering internal callback for InternalSendReliableMessageCallback " + response);
            Action<Status.MultiplayerStatus> callback = Callbacks.IntPtrToTempCallback<Action<Status.MultiplayerStatus>>(data);
            if (callback == null)
            {
                return;
            }

            try
            {
                callback(response);
            }
            catch (Exception e)
            {
                Logger.e("Error encountered executing InternalSendReliableMessageCallback. " + "Smothering to avoid passing exception into Native: " + e);
            }
        }

        // RVA: 0x17F5C68
        internal void SendUnreliableMessageToAll(NativeRealTimeRoom room, byte[] data)
        {
            C.RealTimeMultiplayerManager_SendUnreliableMessageToOthers(mGameServices.AsHandle(), room.AsPointer(), data, PInvokeUtilities.ArrayToSizeT(data));
        }

        // RVA: 0x17F5D38
        internal void SendUnreliableMessageToSpecificParticipants(NativeRealTimeRoom room, List<MultiplayerParticipant> recipients, byte[] data)
        {
            C.RealTimeMultiplayerManager_SendUnreliableMessage(mGameServices.AsHandle(), room.AsPointer(), recipients.Select(r => r.AsPointer()).ToArray(), new UIntPtr((ulong)recipients.LongCount()), data, PInvokeUtilities.ArrayToSizeT(data));
        }

        // RVA: 0x17F5328
        private static IntPtr ToCallbackPointer(Action<RealTimeRoomResponse> callback)
        {
            return Callbacks.ToIntPtr<RealTimeRoomResponse>(callback, RealTimeRoomResponse.FromPointer);
        }

        internal class RealTimeRoomResponse : BaseReferenceHolder
        {
            // RVA: 0x17F625C
            internal RealTimeRoomResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F62D4
            internal Status.MultiplayerStatus ResponseStatus()
            {
                return C.RealTimeMultiplayerManager_RealTimeRoomResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F62F0
            internal bool RequestSucceeded()
            {
                return ResponseStatus() > 0;
            }

            // RVA: 0x17F6318
            internal NativeRealTimeRoom Room()
            {
                if (!RequestSucceeded())
                {
                    return null;
                }

                return new NativeRealTimeRoom(C.RealTimeMultiplayerManager_RealTimeRoomResponse_GetRoom(SelfPtr()));
            }

            // RVA: 0x17F63BC
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.RealTimeMultiplayerManager_RealTimeRoomResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F63CC
            internal static RealTimeRoomResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new RealTimeRoomResponse(pointer);
            }
        }

        internal class RoomInboxUIResponse : BaseReferenceHolder
        {
            // RVA: 0x17F6468
            internal RoomInboxUIResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F64E0
            internal Status.UIStatus ResponseStatus()
            {
                return C.RealTimeMultiplayerManager_RoomInboxUIResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F64FC
            internal MultiplayerInvitation Invitation()
            {
                if (ResponseStatus() != Status.UIStatus.VALID)
                {
                    return null;
                }

                return new MultiplayerInvitation(C.RealTimeMultiplayerManager_RoomInboxUIResponse_GetInvitation(SelfPtr()));
            }

            // RVA: 0x17F659C
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.RealTimeMultiplayerManager_RoomInboxUIResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F65AC
            internal static RoomInboxUIResponse FromPointer(IntPtr pointer)
            {
                if (PInvokeUtilities.IsNull(pointer))
                {
                    return null;
                }

                return new RoomInboxUIResponse(pointer);
            }
        }

        internal class WaitingRoomUIResponse : BaseReferenceHolder
        {
            // RVA: 0x17F6640
            internal WaitingRoomUIResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F66B8
            internal Status.UIStatus ResponseStatus()
            {
                return C.RealTimeMultiplayerManager_WaitingRoomUIResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F66D4
            internal NativeRealTimeRoom Room()
            {
                if (ResponseStatus() != Status.UIStatus.VALID)
                {
                    return null;
                }

                return new NativeRealTimeRoom(C.RealTimeMultiplayerManager_WaitingRoomUIResponse_GetRoom(SelfPtr()));
            }

            // RVA: 0x17F6774
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.RealTimeMultiplayerManager_WaitingRoomUIResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F6784
            internal static WaitingRoomUIResponse FromPointer(IntPtr pointer)
            {
                if (PInvokeUtilities.IsNull(pointer))
                {
                    return null;
                }

                return new WaitingRoomUIResponse(pointer);
            }
        }

        internal class FetchInvitationsResponse : BaseReferenceHolder
        {
            // RVA: 0x17F5FA0
            internal FetchInvitationsResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F6018
            internal bool RequestSucceeded()
            {
                return ResponseStatus() > 0;
            }

            // RVA: 0x17F6040
            internal Status.ResponseStatus ResponseStatus()
            {
                return C.RealTimeMultiplayerManager_FetchInvitationsResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F605C
            internal IEnumerable<MultiplayerInvitation> Invitations()
            {
                return PInvokeUtilities.ToEnumerable(C.RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_Length(SelfPtr()), index => new MultiplayerInvitation(C.RealTimeMultiplayerManager_FetchInvitationsResponse_GetInvitations_GetElement(SelfPtr(), index)));
            }

            // RVA: 0x17F6128
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.RealTimeMultiplayerManager_FetchInvitationsResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F6138
            internal static FetchInvitationsResponse FromPointer(IntPtr pointer)
            {
                if (PInvokeUtilities.IsNull(pointer))
                {
                    return null;
                }

                return new FetchInvitationsResponse(pointer);
            }
        }
    }
}
