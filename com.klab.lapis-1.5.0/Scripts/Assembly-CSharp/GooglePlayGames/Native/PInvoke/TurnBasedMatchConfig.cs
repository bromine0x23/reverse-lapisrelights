// <copyright file="TurnBasedMatchConfig.cs" company="Google Inc.">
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
    using C = GooglePlayGames.Native.Cwrapper.TurnBasedMatchConfig;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;

    internal class TurnBasedMatchConfig : BaseReferenceHolder
    {
        // RVA: 0x17FAF48
        internal TurnBasedMatchConfig(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x17FAFC0
        private string PlayerIdAtIndex(UIntPtr index)
        {
            return PInvokeUtilities.OutParamsToString((out_string, size) => C.TurnBasedMatchConfig_PlayerIdsToInvite_GetElement(SelfPtr(), index, out_string, size));
        }

        // RVA: 0x17FB090
        internal IEnumerator<string> PlayerIdsToInvite()
        {
            return PInvokeUtilities.ToEnumerator<string>(C.TurnBasedMatchConfig_PlayerIdsToInvite_Length(SelfPtr()), PlayerIdAtIndex);
        }

        // RVA: 0x17FB15C
        internal uint Variant()
        {
            return C.TurnBasedMatchConfig_Variant(SelfPtr());
        }

        // RVA: 0x17FB178
        internal long ExclusiveBitMask()
        {
            return C.TurnBasedMatchConfig_ExclusiveBitMask(SelfPtr());
        }

        // RVA: 0x17FB194
        internal uint MinimumAutomatchingPlayers()
        {
            return C.TurnBasedMatchConfig_MinimumAutomatchingPlayers(SelfPtr());
        }

        // RVA: 0x17FB1B0
        internal uint MaximumAutomatchingPlayers()
        {
            return C.TurnBasedMatchConfig_MaximumAutomatchingPlayers(SelfPtr());
        }

        // RVA: 0x17FB1CC
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.TurnBasedMatchConfig_Dispose(selfPointer);
        }
    }
}
