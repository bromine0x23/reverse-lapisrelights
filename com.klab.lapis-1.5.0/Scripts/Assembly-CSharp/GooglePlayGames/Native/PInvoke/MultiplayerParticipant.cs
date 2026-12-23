// <copyright file="MultiplayerParticipant.cs" company="Google Inc.">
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
    using GooglePlayGames.Native.Cwrapper;
    using C = GooglePlayGames.Native.Cwrapper.MultiplayerParticipant;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using GooglePlayGames.BasicApi.Multiplayer;

    internal class MultiplayerParticipant : BaseReferenceHolder
    {
        private static readonly Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus> StatusConversion = new Dictionary<Types.ParticipantStatus, Participant.ParticipantStatus>
        {
            {
                Types.ParticipantStatus.INVITED,
                Participant.ParticipantStatus.Invited
            },
            {
                Types.ParticipantStatus.JOINED,
                Participant.ParticipantStatus.Joined
            },
            {
                Types.ParticipantStatus.DECLINED,
                Participant.ParticipantStatus.Declined
            },
            {
                Types.ParticipantStatus.LEFT,
                Participant.ParticipantStatus.Left
            },
            {
                Types.ParticipantStatus.NOT_INVITED_YET,
                Participant.ParticipantStatus.NotInvitedYet
            },
            {
                Types.ParticipantStatus.FINISHED,
                Participant.ParticipantStatus.Finished
            },
            {
                Types.ParticipantStatus.UNRESPONSIVE,
                Participant.ParticipantStatus.Unresponsive
            },
        };
        // RVA: 0x1C7B75C
        internal MultiplayerParticipant(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C7BD30
        internal Types.ParticipantStatus Status()
        {
            return C.MultiplayerParticipant_Status(SelfPtr());
        }

        // RVA: 0x1C7BD48
        internal bool IsConnectedToRoom()
        {
            // Check the method, and the status to work around a bug found in Feb 2016
            return C.MultiplayerParticipant_IsConnectedToRoom(SelfPtr()) || Status() == Types.ParticipantStatus.JOINED;
        }

        // RVA: 0x1C7BD94
        internal string DisplayName()
        {
            return PInvokeUtilities.OutParamsToString((out_string, size) => C.MultiplayerParticipant_DisplayName(SelfPtr(), out_string, size));
        }

        // RVA: 0x1C7BE24
        internal NativePlayer Player()
        {
            if (!C.MultiplayerParticipant_HasPlayer(SelfPtr()))
            {
                return null;
            }

            return new NativePlayer(C.MultiplayerParticipant_Player(SelfPtr()));
        }

        // RVA: 0x1C7BF28
        internal string Id()
        {
            return PInvokeUtilities.OutParamsToString((out_string, size) => C.MultiplayerParticipant_Id(SelfPtr(), out_string, size));
        }

        // RVA: 0x1C7B7D0
        internal bool Valid()
        {
            return C.MultiplayerParticipant_Valid(SelfPtr());
        }

        // RVA: 0x1C7BFB8
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.MultiplayerParticipant_Dispose(selfPointer);
        }

        // RVA: 0x1C7BB60
        internal Participant AsParticipant()
        {
            NativePlayer nativePlayer = Player();
            return new Participant(DisplayName(), Id(), StatusConversion[Status()], nativePlayer == null ? null : nativePlayer.AsPlayer(), IsConnectedToRoom());
        }

        // RVA: 0x1C7C064
        internal static MultiplayerParticipant FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer))
            {
                return null;
            }

            return new MultiplayerParticipant(pointer);
        }

        // RVA: 0x1C71D90
        internal static MultiplayerParticipant AutomatchingSentinel()
        {
            return new MultiplayerParticipant(Sentinels.Sentinels_AutomatchingParticipant());
        }
    }
}
