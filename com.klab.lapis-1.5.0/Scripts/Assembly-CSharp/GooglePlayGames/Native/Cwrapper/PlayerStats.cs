// <copyright file="PlayerStats.cs" company="Google Inc.">
// Copyright (C) 2015 Google Inc.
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

    internal static class PlayerStats
    {
        // RVA: 0x2DE4D5C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_Valid(HandleRef self);
        // RVA: 0x2DE4DE4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void PlayerStats_Dispose(HandleRef self);
        // RVA: 0x2DE4E64
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_HasAverageSessionLength(HandleRef self);
        // RVA: 0x2DE4EEC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(float) */ float PlayerStats_AverageSessionLength(HandleRef self);
        // RVA: 0x2DE4F6C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_HasChurnProbability(HandleRef self);
        // RVA: 0x2DE4FF4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(float) */ float PlayerStats_ChurnProbability(HandleRef self);
        // RVA: 0x2DE5074
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_HasDaysSinceLastPlayed(HandleRef self);
        // RVA: 0x2DE50FC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ int PlayerStats_DaysSinceLastPlayed(HandleRef self);
        // RVA: 0x2DE517C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_HasNumberOfPurchases(HandleRef self);
        // RVA: 0x2DE5204
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ int PlayerStats_NumberOfPurchases(HandleRef self);
        // RVA: 0x2DE5284
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_HasNumberOfSessions(HandleRef self);
        // RVA: 0x2DE530C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint32_t) */ int PlayerStats_NumberOfSessions(HandleRef self);
        // RVA: 0x2DE538C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_HasSessionPercentile(HandleRef self);
        // RVA: 0x2DE5414
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(float) */ float PlayerStats_SessionPercentile(HandleRef self);
        // RVA: 0x2DE5494
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool PlayerStats_HasSpendPercentile(HandleRef self);
        // RVA: 0x2DE551C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(float) */ float PlayerStats_SpendPercentile(HandleRef self);
    }
}
