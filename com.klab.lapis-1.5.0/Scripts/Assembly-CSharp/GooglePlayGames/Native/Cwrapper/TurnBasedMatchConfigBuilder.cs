// <copyright file="TurnBasedMatchConfigBuilder.cs" company="Google Inc.">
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

namespace GooglePlayGames.Native.Cwrapper
{
    using System;
    using System.Runtime.InteropServices;

    internal static class TurnBasedMatchConfigBuilder
    {
        // RVA: 0x2DEFBCC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void TurnBasedMatchConfig_Builder_PopulateFromPlayerSelectUIResponse(HandleRef self, /* from(TurnBasedMultiplayerManager_PlayerSelectUIResponse_t) */
        IntPtr response);
        // RVA: 0x2DEFC5C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void TurnBasedMatchConfig_Builder_SetVariant(HandleRef self, /* from(uint32_t) */
        uint variant);
        // RVA: 0x2DEFCEC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void TurnBasedMatchConfig_Builder_AddPlayerToInvite(HandleRef self, /* from(char const *) */
        string player_id);
        // RVA: 0x2DEFD90
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(TurnBasedMatchConfig_Builder_t) */ IntPtr TurnBasedMatchConfig_Builder_Construct();
        // RVA: 0x2DEFE04
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void TurnBasedMatchConfig_Builder_SetExclusiveBitMask(HandleRef self, /* from(uint64_t) */
        ulong exclusive_bit_mask);
        // RVA: 0x2DEFE94
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void TurnBasedMatchConfig_Builder_SetMaximumAutomatchingPlayers(HandleRef self, /* from(uint32_t) */
        uint maximum_automatching_players);
        // RVA: 0x2DEFF24
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(TurnBasedMatchConfig_t) */ IntPtr TurnBasedMatchConfig_Builder_Create(HandleRef self);
        // RVA: 0x2DEFFA4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void TurnBasedMatchConfig_Builder_SetMinimumAutomatchingPlayers(HandleRef self, /* from(uint32_t) */
        uint minimum_automatching_players);
        // RVA: 0x2DF0034
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void TurnBasedMatchConfig_Builder_Dispose(HandleRef self);
    }
}
