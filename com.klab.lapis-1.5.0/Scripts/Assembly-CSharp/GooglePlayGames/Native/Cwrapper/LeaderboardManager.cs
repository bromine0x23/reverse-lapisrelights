// <copyright file="LeaderboardManager.cs" company="Google Inc.">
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

    internal static class LeaderboardManager
    {
        internal delegate void FetchCallback(/* from(LeaderboardManager_FetchResponse_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void FetchAllCallback(/* from(LeaderboardManager_FetchAllResponse_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void FetchScorePageCallback(/* from(LeaderboardManager_FetchScorePageResponse_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void FetchScoreSummaryCallback(/* from(LeaderboardManager_FetchScoreSummaryResponse_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void FetchAllScoreSummariesCallback(/* from(LeaderboardManager_FetchAllScoreSummariesResponse_t) */
        IntPtr arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void ShowAllUICallback(/* from(UIStatus_t) */
        CommonErrorStatus.UIStatus arg0, /* from(void *) */
        IntPtr arg1);
        internal delegate void ShowUICallback(/* from(UIStatus_t) */
        CommonErrorStatus.UIStatus arg0, /* from(void *) */
        IntPtr arg1);
        // RVA: 0x2DDCD18
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchAll(HandleRef self, /* from(DataSource_t) */
        Types.DataSource data_source, /* from(LeaderboardManager_FetchAllCallback_t) */
        FetchAllCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DDCDC8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchScoreSummary(HandleRef self, /* from(DataSource_t) */
        Types.DataSource data_source, /* from(char const *) */
        string leaderboard_id, /* from(LeaderboardTimeSpan_t) */
        Types.LeaderboardTimeSpan time_span, /* from(LeaderboardCollection_t) */
        Types.LeaderboardCollection collection, /* from(LeaderboardManager_FetchScoreSummaryCallback_t) */
        FetchScoreSummaryCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DDCEAC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ScorePage_ScorePageToken_t) */ IntPtr LeaderboardManager_ScorePageToken(HandleRef self, /* from(char const *) */
        string leaderboard_id, /* from(LeaderboardStart_t) */
        Types.LeaderboardStart start, /* from(LeaderboardTimeSpan_t) */
        Types.LeaderboardTimeSpan time_span, /* from(LeaderboardCollection_t) */
        Types.LeaderboardCollection collection);
        // RVA: 0x2DDCF78
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_ShowAllUI(HandleRef self, /* from(LeaderboardManager_ShowAllUICallback_t) */
        ShowAllUICallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DDD018
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchScorePage(HandleRef self, /* from(DataSource_t) */
        Types.DataSource data_source, /* from(ScorePage_ScorePageToken_t) */
        IntPtr token, /* from(uint32_t) */
        uint max_results, /* from(LeaderboardManager_FetchScorePageCallback_t) */
        FetchScorePageCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DDD0E0
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchAllScoreSummaries(HandleRef self, /* from(DataSource_t) */
        Types.DataSource data_source, /* from(char const *) */
        string leaderboard_id, /* from(LeaderboardManager_FetchAllScoreSummariesCallback_t) */
        FetchAllScoreSummariesCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DDD1AC
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_ShowUI(HandleRef self, /* from(char const *) */
        string leaderboard_id, /* from(LeaderboardTimeSpan_t) */
        Types.LeaderboardTimeSpan time_span, /* from(LeaderboardManager_ShowUICallback_t) */
        ShowUICallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DDD278
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_Fetch(HandleRef self, /* from(DataSource_t) */
        Types.DataSource data_source, /* from(char const *) */
        string leaderboard_id, /* from(LeaderboardManager_FetchCallback_t) */
        FetchCallback callback, /* from(void *) */
        IntPtr callback_arg);
        // RVA: 0x2DDD344
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_SubmitScore(HandleRef self, /* from(char const *) */
        string leaderboard_id, /* from(uint64_t) */
        ulong score, /* from(char const *) */
        string metadata);
        // RVA: 0x2DDD414
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchResponse_Dispose(HandleRef self);
        // RVA: 0x2DDD494
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ResponseStatus_t) */ CommonErrorStatus.ResponseStatus LeaderboardManager_FetchResponse_GetStatus(HandleRef self);
        // RVA: 0x2DDD514
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Leaderboard_t) */ IntPtr LeaderboardManager_FetchResponse_GetData(HandleRef self);
        // RVA: 0x2DDD594
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchAllResponse_Dispose(HandleRef self);
        // RVA: 0x2DDD614
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ResponseStatus_t) */ CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllResponse_GetStatus(HandleRef self);
        // RVA: 0x2DDD694
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr LeaderboardManager_FetchAllResponse_GetData_Length(HandleRef self);
        // RVA: 0x2DDD714
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(Leaderboard_t) */ IntPtr LeaderboardManager_FetchAllResponse_GetData_GetElement(HandleRef self, /* from(size_t) */
        UIntPtr index);
        // RVA: 0x2DDD7A4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchScorePageResponse_Dispose(HandleRef self);
        // RVA: 0x2DDD824
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ResponseStatus_t) */ CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScorePageResponse_GetStatus(HandleRef self);
        // RVA: 0x2DDD8A4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ScorePage_t) */ IntPtr LeaderboardManager_FetchScorePageResponse_GetData(HandleRef self);
        // RVA: 0x2DDD924
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchScoreSummaryResponse_Dispose(HandleRef self);
        // RVA: 0x2DDD9A4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ResponseStatus_t) */ CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScoreSummaryResponse_GetStatus(HandleRef self);
        // RVA: 0x2DDDA24
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ScoreSummary_t) */ IntPtr LeaderboardManager_FetchScoreSummaryResponse_GetData(HandleRef self);
        // RVA: 0x2DDDAA4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void LeaderboardManager_FetchAllScoreSummariesResponse_Dispose(HandleRef self);
        // RVA: 0x2DDDB24
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ResponseStatus_t) */ CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllScoreSummariesResponse_GetStatus(HandleRef self);
        // RVA: 0x2DDDBA4
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_Length(HandleRef self);
        // RVA: 0x2DDDC24
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(ScoreSummary_t) */ IntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_GetElement(HandleRef self, /* from(size_t) */
        UIntPtr index);
    }
}
