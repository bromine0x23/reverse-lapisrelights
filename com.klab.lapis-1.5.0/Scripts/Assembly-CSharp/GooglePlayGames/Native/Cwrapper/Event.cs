// <copyright file="Event.cs" company="Google Inc.">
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

    internal static class Event
    {
        // RVA: 0x2DDB1CC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong Event_Count(HandleRef self);
        // RVA: 0x2DDB24C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Event_Description(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DDB2EC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Event_ImageUrl(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DDB38C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(EventVisibility_t) */ Types.EventVisibility Event_Visibility(HandleRef self);
        // RVA: 0x2DDB40C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Event_Id(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DDB4AC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool Event_Valid(HandleRef self);
        // RVA: 0x2DDB534
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void Event_Dispose(HandleRef self);
        // RVA: 0x2DDB5B4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Event_t) */ IntPtr Event_Copy(HandleRef self);
        // RVA: 0x2DDB634
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr Event_Name(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
    }
}
