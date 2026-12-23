// <copyright file="PlayerSelectUIResponse.cs" company="Google Inc.">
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
    using C = GooglePlayGames.Native.Cwrapper.TurnBasedMultiplayerManager;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using MultiplayerStatus = GooglePlayGames.Native.Cwrapper.CommonErrorStatus.MultiplayerStatus;
    using System.Collections.Generic;
    using System.Runtime.InteropServices;

    internal class PlayerSelectUIResponse : BaseReferenceHolder, IEnumerable<string>
    {
        // RVA: 0x1C84008
        internal PlayerSelectUIResponse(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C73048
        internal Status.UIStatus Status()
        {
            return C.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C8407C
        private string PlayerIdAtIndex(UIntPtr index)
        {
            return PInvokeUtilities.OutParamsToString((out_string, size) => C.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_GetElement(SelfPtr(), index, out_string, size));
        }

        // RVA: 0x1C84140
        public IEnumerator<string> GetEnumerator()
        {
            return PInvokeUtilities.ToEnumerator<string>(C.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetPlayerIds_Length(SelfPtr()), PlayerIdAtIndex);
        }

        // RVA: 0x1C84208
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // RVA: 0x1C8420C
        internal uint MinimumAutomatchingPlayers()
        {
            return C.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMinimumAutomatchingPlayers(SelfPtr());
        }

        // RVA: 0x1C84224
        internal uint MaximumAutomatchingPlayers()
        {
            return C.TurnBasedMultiplayerManager_PlayerSelectUIResponse_GetMaximumAutomatchingPlayers(SelfPtr());
        }

        // RVA: 0x1C8423C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.TurnBasedMultiplayerManager_PlayerSelectUIResponse_Dispose(selfPointer);
        }

        // RVA: 0x1C8424C
        internal static PlayerSelectUIResponse FromPointer(IntPtr pointer)
        {
            if (PInvokeUtilities.IsNull(pointer))
            {
                return null;
            }

            return new PlayerSelectUIResponse(pointer);
        }
    }
}
