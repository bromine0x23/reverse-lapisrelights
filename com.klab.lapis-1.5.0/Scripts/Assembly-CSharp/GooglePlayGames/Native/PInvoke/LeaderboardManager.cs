// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.LeaderboardManager
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.OurUtils;
using NativeLeaderboardManager = GooglePlayGames.Native.Cwrapper.LeaderboardManager;

namespace GooglePlayGames.Native.PInvoke
{
    internal class LeaderboardManager
    {
        private readonly GameServices mServices;

        // RVA: 0x1C79F38
        internal int LeaderboardMaxResults => 25;

        // RVA: 0x1C782F4
        internal LeaderboardManager(GameServices services)
        {
            mServices = Misc.CheckNotNull(services);
        }

        // RVA: 0x1C79F40
        internal void SubmitScore(string leaderboardId, long score, string metadata)
        {
            Misc.CheckNotNull(leaderboardId, nameof(leaderboardId));
            Misc.CheckNotNull(metadata, nameof(metadata));
            NativeLeaderboardManager.LeaderboardManager_SubmitScore(mServices.AsHandle(),
                leaderboardId, (ulong)score, metadata);
        }

        // RVA: 0x1C7A198
        internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback)
        {
            Misc.CheckNotNull(callback);
            NativeLeaderboardManager.LeaderboardManager_ShowAllUI(mServices.AsHandle(),
                Callbacks.InternalShowUICallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C7A278
        internal void ShowUI(string leaderboardId, LeaderboardTimeSpan span,
            Action<CommonErrorStatus.UIStatus> callback)
        {
            Misc.CheckNotNull(leaderboardId, nameof(leaderboardId));
            Misc.CheckNotNull(callback);
            NativeLeaderboardManager.LeaderboardManager_ShowUI(mServices.AsHandle(),
                leaderboardId, (Types.LeaderboardTimeSpan)span,
                Callbacks.InternalShowUICallback, Callbacks.ToIntPtr(callback));
        }

        // RVA: 0x1C7A370
        public void LoadLeaderboardData(string leaderboardId, LeaderboardStart start,
            int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan,
            string playerId, Action<LeaderboardScoreData> callback)
        {
            Misc.CheckNotNull(leaderboardId, nameof(leaderboardId));
            Misc.CheckNotNull(callback);

            int maxResults = Math.Min(rowCount, LeaderboardMaxResults);
            IntPtr tokenPtr = NativeLeaderboardManager.LeaderboardManager_ScorePageToken(
                mServices.AsHandle(), leaderboardId, (Types.LeaderboardStart)start,
                (Types.LeaderboardTimeSpan)timeSpan, (Types.LeaderboardCollection)collection);
            var nativeToken = new NativeScorePageToken(tokenPtr);
            var token = new ScorePageToken(nativeToken, leaderboardId, collection, timeSpan);
            var data = new LeaderboardScoreData(leaderboardId);

            NativeLeaderboardManager.LeaderboardManager_FetchScoreSummary(
                mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, leaderboardId,
                (Types.LeaderboardTimeSpan)timeSpan, (Types.LeaderboardCollection)collection,
                InternalFetchSummaryCallback,
                Callbacks.ToIntPtr<FetchScoreSummaryResponse>(
                    response => HandleFetchScoreSummary(data, response, playerId, maxResults,
                        token, callback),
                    FetchScoreSummaryResponse.FromPointer));
        }

        // RVA: 0x1C79DAC
        private static void InternalFetchCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("LeaderboardManager#InternalFetchCallback",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C7A610
        internal void HandleFetch(ScorePageToken token, FetchResponse response,
            string selfPlayerId, int maxResults, Action<LeaderboardScoreData> callback)
        {
            var data = new LeaderboardScoreData(token.LeaderboardId,
                (ResponseStatus)response.GetStatus());
            if (response.GetStatus() == CommonErrorStatus.ResponseStatus.VALID)
            {
                var leaderboard = response.Leaderboard();
                data.Title = leaderboard.Title();
                LoadScorePage(data, maxResults, token, callback);
                return;
            }
            callback(data);
        }

        // RVA: 0x1C79E30
        private static void InternalFetchSummaryCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("LeaderboardManager#InternalFetchSummaryCallback",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C7A9B4
        internal void HandleFetchScoreSummary(LeaderboardScoreData data,
            FetchScoreSummaryResponse response, string selfPlayerId, int maxResults,
            ScorePageToken token, Action<LeaderboardScoreData> callback)
        {
            if (response.GetStatus() != CommonErrorStatus.ResponseStatus.VALID)
            {
                data.Status = (ResponseStatus)response.GetStatus();
                callback(data);
                return;
            }

            NativeScoreSummary summary = response.GetScoreSummary();
            data.ApproximateCount = summary.ApproximateResults();
            data.PlayerScore = summary.LocalUserScore().AsScore(data.Id, selfPlayerId);
            LoadScorePage(data, maxResults, token, callback);
        }

        // RVA: 0x1C7ACA8
        public void LoadScorePage(LeaderboardScoreData data, int maxResults,
            ScorePageToken token, Action<LeaderboardScoreData> callback)
        {
            NativeScorePageToken nativeToken = token.InternalObject as NativeScorePageToken;
            if (nativeToken == null)
            {
                data.Status = ResponseStatus.InternalError;
                callback(data);
                return;
            }

            NativeLeaderboardManager.LeaderboardManager_FetchScorePage(
                mServices.AsHandle(), Types.DataSource.CACHE_OR_NETWORK, nativeToken.AsPointer(),
                (uint)maxResults, InternalFetchScorePage,
                Callbacks.ToIntPtr<FetchScorePageResponse>(
                    response => HandleFetchScorePage(data, token, response, callback),
                    FetchScorePageResponse.FromPointer));
        }

        // RVA: 0x1C79EB4
        private static void InternalFetchScorePage(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("LeaderboardManager#InternalFetchScorePage",
                Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x1C7AED0
        internal void HandleFetchScorePage(LeaderboardScoreData data, ScorePageToken token,
            FetchScorePageResponse rsp, Action<LeaderboardScoreData> callback)
        {
            if (rsp.GetStatus() != CommonErrorStatus.ResponseStatus.VALID)
            {
                data.Status = (ResponseStatus)rsp.GetStatus();
                callback(data);
                return;
            }

            NativeScorePage page = rsp.GetScorePage();
            if (!page.Valid())
            {
                callback(data);
                return;
            }

            data.Status = ResponseStatus.Success;
            if (page.HasNextScorePage())
            {
                data.NextPageToken = new ScorePageToken(page.GetNextScorePageToken(),
                    token.LeaderboardId, token.Collection, token.TimeSpan);
            }
            if (page.HasPrevScorePage())
            {
                data.PrevPageToken = new ScorePageToken(page.GetPreviousScorePageToken(),
                    token.LeaderboardId, token.Collection, token.TimeSpan);
            }
            foreach (NativeScoreEntry entry in page)
            {
                data.AddScore(entry.AsScore(token.LeaderboardId));
            }
            callback(data);
        }
    }
}
