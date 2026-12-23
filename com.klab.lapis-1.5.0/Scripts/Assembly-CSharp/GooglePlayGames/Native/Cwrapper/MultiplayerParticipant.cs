// <copyright file="MultiplayerParticipant.cs" company="Google Inc.">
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
    using System.Text;

    internal static class MultiplayerParticipant
    {
        // RVA: 0x2DE0268
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ParticipantStatus_t) */ Types.ParticipantStatus MultiplayerParticipant_Status(HandleRef self);
        // RVA: 0x2DE02E8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ uint MultiplayerParticipant_MatchRank(HandleRef self);
        // RVA: 0x2DE0368
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool MultiplayerParticipant_IsConnectedToRoom(HandleRef self);
        // RVA: 0x2DE03F0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr MultiplayerParticipant_DisplayName(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE0490
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool MultiplayerParticipant_HasPlayer(HandleRef self);
        // RVA: 0x2DE0518
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr MultiplayerParticipant_AvatarUrl(HandleRef self, /* from(ImageResolution_t) */
        Types.ImageResolution resolution, [In, Out] /* from(char *) */ char[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE0684
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(MatchResult_t) */ Types.MatchResult MultiplayerParticipant_MatchResult(HandleRef self);
        // RVA: 0x2DE0704
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Player_t) */ IntPtr MultiplayerParticipant_Player(HandleRef self);
        // RVA: 0x2DE0784
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void MultiplayerParticipant_Dispose(HandleRef self);
        // RVA: 0x2DE0804
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool MultiplayerParticipant_Valid(HandleRef self);
        // RVA: 0x2DE088C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool MultiplayerParticipant_HasMatchResult(HandleRef self);
        // RVA: 0x2DE0914
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr MultiplayerParticipant_Id(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
    }
}
