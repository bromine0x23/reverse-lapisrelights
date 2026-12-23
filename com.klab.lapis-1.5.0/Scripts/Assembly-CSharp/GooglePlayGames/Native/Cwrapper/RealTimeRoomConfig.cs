// <copyright file="RealTimeRoomConfig.cs" company="Google Inc.">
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

    internal static class RealTimeRoomConfig
    {
        // RVA: 0x2DE9BD0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_Length(HandleRef self);
        // RVA: 0x2DE9C50
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr RealTimeRoomConfig_PlayerIdsToInvite_GetElement(HandleRef self, /* from(size_t) */
        UIntPtr index, [In, Out] /* from(char *) */ char[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE9DBC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ uint RealTimeRoomConfig_Variant(HandleRef self);
        // RVA: 0x2DE9E3C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(int64_t) */ long RealTimeRoomConfig_ExclusiveBitMask(HandleRef self);
        // RVA: 0x2DE9EBC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool RealTimeRoomConfig_Valid(HandleRef self);
        // RVA: 0x2DE9F44
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ uint RealTimeRoomConfig_MaximumAutomatchingPlayers(HandleRef self);
        // RVA: 0x2DE9FC4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ uint RealTimeRoomConfig_MinimumAutomatchingPlayers(HandleRef self);
        // RVA: 0x2DEA044
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void RealTimeRoomConfig_Dispose(HandleRef self);
    }
}
