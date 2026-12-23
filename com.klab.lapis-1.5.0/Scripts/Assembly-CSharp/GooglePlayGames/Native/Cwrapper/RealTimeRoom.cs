// <copyright file="RealTimeRoom.cs" company="Google Inc.">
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

    internal static class RealTimeRoom
    {
        // RVA: 0x2DE94C8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(RealTimeRoomStatus_t) */ Types.RealTimeRoomStatus RealTimeRoom_Status(HandleRef self);
        // RVA: 0x2DE9548
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr RealTimeRoom_Description(HandleRef self, [In, Out] /* from(char *) */ char[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE9698
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ uint RealTimeRoom_Variant(HandleRef self);
        // RVA: 0x2DE9718
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong RealTimeRoom_CreationTime(HandleRef self);
        // RVA: 0x2DE9798
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr RealTimeRoom_Participants_Length(HandleRef self);
        // RVA: 0x2DE9818
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(MultiplayerParticipant_t) */ IntPtr RealTimeRoom_Participants_GetElement(HandleRef self, /* from(size_t) */
        UIntPtr index);
        // RVA: 0x2DE98A8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool RealTimeRoom_Valid(HandleRef self);
        // RVA: 0x2DE9930
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ uint RealTimeRoom_RemainingAutomatchingSlots(HandleRef self);
        // RVA: 0x2DE99B0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong RealTimeRoom_AutomatchWaitEstimate(HandleRef self);
        // RVA: 0x2DE9A30
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(MultiplayerParticipant_t) */ IntPtr RealTimeRoom_CreatingParticipant(HandleRef self);
        // RVA: 0x2DE9AB0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr RealTimeRoom_Id(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DE9B50
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void RealTimeRoom_Dispose(HandleRef self);
    }
}
