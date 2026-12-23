// <copyright file="ScorePage.cs" company="Google Inc.">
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

    internal static class ScorePage
    {
        // RVA: 0x2DEA854
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void ScorePage_Dispose(HandleRef self);
        // RVA: 0x2DEA8D4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(LeaderboardTimeSpan_t) */ Types.LeaderboardTimeSpan ScorePage_TimeSpan(HandleRef self);
        // RVA: 0x2DEA954
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr ScorePage_LeaderboardId(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DEA9F4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(LeaderboardCollection_t) */ Types.LeaderboardCollection ScorePage_Collection(HandleRef self);
        // RVA: 0x2DEAA74
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(LeaderboardStart_t) */ Types.LeaderboardStart ScorePage_Start(HandleRef self);
        // RVA: 0x2DEAAF4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool ScorePage_Valid(HandleRef self);
        // RVA: 0x2DEAB7C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool ScorePage_HasPreviousScorePage(HandleRef self);
        // RVA: 0x2DEAC04
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool ScorePage_HasNextScorePage(HandleRef self);
        // RVA: 0x2DEAC8C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ScorePage_ScorePageToken_t) */ IntPtr ScorePage_PreviousScorePageToken(HandleRef self);
        // RVA: 0x2DEAD0C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ScorePage_ScorePageToken_t) */ IntPtr ScorePage_NextScorePageToken(HandleRef self);
        // RVA: 0x2DEAD8C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr ScorePage_Entries_Length(HandleRef self);
        // RVA: 0x2DEAE0C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ScorePage_Entry_t) */ IntPtr ScorePage_Entries_GetElement(HandleRef self, /* from(size_t) */
        UIntPtr index);
        // RVA: 0x2DEAE9C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void ScorePage_Entry_Dispose(HandleRef self);
        // RVA: 0x2DEAF1C
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr ScorePage_Entry_PlayerId(HandleRef self, [In, Out] /* from(char *) */ byte[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DEAFB8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong ScorePage_Entry_LastModified(HandleRef self);
        // RVA: 0x2DEB038
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Score_t) */ IntPtr ScorePage_Entry_Score(HandleRef self);
        // RVA: 0x2DEB0B8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool ScorePage_Entry_Valid(HandleRef self);
        // RVA: 0x2DEB140
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong ScorePage_Entry_LastModifiedTime(HandleRef self);
        // RVA: 0x2DEB1C0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool ScorePage_ScorePageToken_Valid(HandleRef self);
        // RVA: 0x2DEB248
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void ScorePage_ScorePageToken_Dispose(HandleRef self);
    }
}
