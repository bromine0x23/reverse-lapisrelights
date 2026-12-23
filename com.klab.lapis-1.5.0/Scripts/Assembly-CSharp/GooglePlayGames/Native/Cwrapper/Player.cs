// <copyright file="Player.cs" company="Google Inc.">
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

    internal static class Player
    {
        // RVA: 0x2DE3500
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(PlayerLevel_t) */ IntPtr Player_CurrentLevel(HandleRef self);
        // RVA: 0x2DE3580
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Player_Name(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE3620
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void Player_Dispose(HandleRef self);
        // RVA: 0x2DE36A0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Player_AvatarUrl(HandleRef self, /* from(ImageResolution_t) */
        Types.ImageResolution resolution, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE3750
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong Player_LastLevelUpTime(HandleRef self);
        // RVA: 0x2DE37D0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Player_Title(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE3870
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong Player_CurrentXP(HandleRef self);
        // RVA: 0x2DE38F0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool Player_Valid(HandleRef self);
        // RVA: 0x2DE3978
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool Player_HasLevelInfo(HandleRef self);
        // RVA: 0x2DE3A00
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(PlayerLevel_t) */ IntPtr Player_NextLevel(HandleRef self);
        // RVA: 0x2DE3A80
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Player_Id(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
    }
}
