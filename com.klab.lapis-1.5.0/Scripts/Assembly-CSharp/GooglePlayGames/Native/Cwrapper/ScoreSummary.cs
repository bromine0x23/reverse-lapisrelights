// <copyright file="ScoreSummary.cs" company="Google Inc.">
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

    internal static class ScoreSummary
    {
        // RVA: 0x2DEB2C8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong ScoreSummary_ApproximateNumberOfScores(HandleRef self);
        // RVA: 0x2DEB348
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(LeaderboardTimeSpan_t) */ Types.LeaderboardTimeSpan ScoreSummary_TimeSpan(HandleRef self);
        // RVA: 0x2DEB3C8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr ScoreSummary_LeaderboardId(HandleRef self, [In, Out] /* from(char *) */ char[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DEB51C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(LeaderboardCollection_t) */ Types.LeaderboardCollection ScoreSummary_Collection(HandleRef self);
        // RVA: 0x2DEB59C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool ScoreSummary_Valid(HandleRef self);
        // RVA: 0x2DEB624
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Score_t) */ IntPtr ScoreSummary_CurrentPlayerScore(HandleRef self);
        // RVA: 0x2DEB6A4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void ScoreSummary_Dispose(HandleRef self);
    }
}
