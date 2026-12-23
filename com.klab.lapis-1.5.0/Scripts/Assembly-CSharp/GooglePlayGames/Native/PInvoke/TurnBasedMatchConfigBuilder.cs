// <copyright file="TurnBasedMatchConfigBuilder.cs" company="Google Inc.">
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
    using C = GooglePlayGames.Native.Cwrapper.TurnBasedMatchConfigBuilder;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;

    internal class TurnBasedMatchConfigBuilder : BaseReferenceHolder
    {
        // RVA: 0x17FB22C
        private TurnBasedMatchConfigBuilder(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x17FB2A4
        internal TurnBasedMatchConfigBuilder PopulateFromUIResponse(PlayerSelectUIResponse response)
        {
            C.TurnBasedMatchConfig_Builder_PopulateFromPlayerSelectUIResponse(SelfPtr(), response.AsPointer());
            return this;
        }

        // RVA: 0x17FB308
        internal TurnBasedMatchConfigBuilder SetVariant(uint variant)
        {
            C.TurnBasedMatchConfig_Builder_SetVariant(SelfPtr(), variant);
            return this;
        }

        // RVA: 0x17FB340
        internal TurnBasedMatchConfigBuilder AddInvitedPlayer(string playerId)
        {
            C.TurnBasedMatchConfig_Builder_AddPlayerToInvite(SelfPtr(), playerId);
            return this;
        }

        // RVA: 0x17FB378
        internal TurnBasedMatchConfigBuilder SetExclusiveBitMask(ulong bitmask)
        {
            C.TurnBasedMatchConfig_Builder_SetExclusiveBitMask(SelfPtr(), bitmask);
            return this;
        }

        // RVA: 0x17FB3B0
        internal TurnBasedMatchConfigBuilder SetMinimumAutomatchingPlayers(uint minimum)
        {
            C.TurnBasedMatchConfig_Builder_SetMinimumAutomatchingPlayers(SelfPtr(), minimum);
            return this;
        }

        // RVA: 0x17FB3E8
        internal TurnBasedMatchConfigBuilder SetMaximumAutomatchingPlayers(uint maximum)
        {
            C.TurnBasedMatchConfig_Builder_SetMaximumAutomatchingPlayers(SelfPtr(), maximum);
            return this;
        }

        // RVA: 0x17FB420
        internal TurnBasedMatchConfig Build()
        {
            return new TurnBasedMatchConfig(C.TurnBasedMatchConfig_Builder_Create(SelfPtr()));
        }

        // RVA: 0x17FB49C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.TurnBasedMatchConfig_Builder_Dispose(selfPointer);
        }

        // RVA: 0x17FB4AC
        internal static TurnBasedMatchConfigBuilder Create()
        {
            return new TurnBasedMatchConfigBuilder(C.TurnBasedMatchConfig_Builder_Construct());
        }
    }
}
