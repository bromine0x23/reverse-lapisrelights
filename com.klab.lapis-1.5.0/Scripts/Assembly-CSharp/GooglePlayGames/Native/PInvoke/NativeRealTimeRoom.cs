// <copyright file="NativeRealTimeRoom.cs" company="Google Inc.">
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
    using C = GooglePlayGames.Native.Cwrapper.RealTimeRoom;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;

    internal class NativeRealTimeRoom : BaseReferenceHolder
    {
        // RVA: 0x1C7F224
        internal NativeRealTimeRoom(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C7F298
        internal string Id()
        {
            return PInvokeUtilities.OutParamsToString((out_string, size) => C.RealTimeRoom_Id(SelfPtr(), out_string, size));
        }

        // RVA: 0x1C7F328
        internal IEnumerable<MultiplayerParticipant> Participants()
        {
            return PInvokeUtilities.ToEnumerable(C.RealTimeRoom_Participants_Length(SelfPtr()), (index) => new MultiplayerParticipant(C.RealTimeRoom_Participants_GetElement(SelfPtr(), index)));
        }

        // RVA: 0x1C7F3F0
        internal uint ParticipantCount()
        {
            return C.RealTimeRoom_Participants_Length(SelfPtr()).ToUInt32();
        }

        // RVA: 0x1C7F424
        internal Types.RealTimeRoomStatus Status()
        {
            return C.RealTimeRoom_Status(SelfPtr());
        }

        // RVA: 0x1C7F43C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.RealTimeRoom_Dispose(selfPointer);
        }

        // RVA: 0x1C7F44C
        internal static NativeRealTimeRoom FromPointer(IntPtr selfPointer)
        {
            if (selfPointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeRealTimeRoom(selfPointer);
        }
    }
}
