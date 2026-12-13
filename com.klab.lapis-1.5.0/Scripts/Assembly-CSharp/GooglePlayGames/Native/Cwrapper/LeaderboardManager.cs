// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class LeaderboardManager
{
	internal delegate void FetchCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchAllCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchScorePageCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchScoreSummaryCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void FetchAllScoreSummariesCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void ShowAllUICallback(CommonErrorStatus.UIStatus arg0, IntPtr arg1);
	internal delegate void ShowUICallback(CommonErrorStatus.UIStatus arg0, IntPtr arg1);
// RVA: 0x2DDCD18
	internal static extern void LeaderboardManager_FetchAll(HandleRef self, Types.DataSource data_source, FetchAllCallback callback, IntPtr callback_arg);
// RVA: 0x2DDCDC8
	internal static extern void LeaderboardManager_FetchScoreSummary(HandleRef self, Types.DataSource data_source, string leaderboard_id, Types.LeaderboardTimeSpan time_span, Types.LeaderboardCollection collection, FetchScoreSummaryCallback callback, IntPtr callback_arg);
// RVA: 0x2DDCEAC
	internal static extern IntPtr LeaderboardManager_ScorePageToken(HandleRef self, string leaderboard_id, Types.LeaderboardStart start, Types.LeaderboardTimeSpan time_span, Types.LeaderboardCollection collection);
// RVA: 0x2DDCF78
	internal static extern void LeaderboardManager_ShowAllUI(HandleRef self, ShowAllUICallback callback, IntPtr callback_arg);
// RVA: 0x2DDD018
	internal static extern void LeaderboardManager_FetchScorePage(HandleRef self, Types.DataSource data_source, IntPtr token, uint max_results, FetchScorePageCallback callback, IntPtr callback_arg);
// RVA: 0x2DDD0E0
	internal static extern void LeaderboardManager_FetchAllScoreSummaries(HandleRef self, Types.DataSource data_source, string leaderboard_id, FetchAllScoreSummariesCallback callback, IntPtr callback_arg);
// RVA: 0x2DDD1AC
	internal static extern void LeaderboardManager_ShowUI(HandleRef self, string leaderboard_id, Types.LeaderboardTimeSpan time_span, ShowUICallback callback, IntPtr callback_arg);
// RVA: 0x2DDD278
	internal static extern void LeaderboardManager_Fetch(HandleRef self, Types.DataSource data_source, string leaderboard_id, FetchCallback callback, IntPtr callback_arg);
// RVA: 0x2DDD344
	internal static extern void LeaderboardManager_SubmitScore(HandleRef self, string leaderboard_id, ulong score, string metadata);
// RVA: 0x2DDD414
	internal static extern void LeaderboardManager_FetchResponse_Dispose(HandleRef self);
// RVA: 0x2DDD494
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchResponse_GetStatus(HandleRef self);
// RVA: 0x2DDD514
	internal static extern IntPtr LeaderboardManager_FetchResponse_GetData(HandleRef self);
// RVA: 0x2DDD594
	internal static extern void LeaderboardManager_FetchAllResponse_Dispose(HandleRef self);
// RVA: 0x2DDD614
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllResponse_GetStatus(HandleRef self);
// RVA: 0x2DDD694
	internal static extern UIntPtr LeaderboardManager_FetchAllResponse_GetData_Length(HandleRef self);
// RVA: 0x2DDD714
	internal static extern IntPtr LeaderboardManager_FetchAllResponse_GetData_GetElement(HandleRef self, UIntPtr index);
// RVA: 0x2DDD7A4
	internal static extern void LeaderboardManager_FetchScorePageResponse_Dispose(HandleRef self);
// RVA: 0x2DDD824
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScorePageResponse_GetStatus(HandleRef self);
// RVA: 0x2DDD8A4
	internal static extern IntPtr LeaderboardManager_FetchScorePageResponse_GetData(HandleRef self);
// RVA: 0x2DDD924
	internal static extern void LeaderboardManager_FetchScoreSummaryResponse_Dispose(HandleRef self);
// RVA: 0x2DDD9A4
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchScoreSummaryResponse_GetStatus(HandleRef self);
// RVA: 0x2DDDA24
	internal static extern IntPtr LeaderboardManager_FetchScoreSummaryResponse_GetData(HandleRef self);
// RVA: 0x2DDDAA4
	internal static extern void LeaderboardManager_FetchAllScoreSummariesResponse_Dispose(HandleRef self);
// RVA: 0x2DDDB24
	internal static extern CommonErrorStatus.ResponseStatus LeaderboardManager_FetchAllScoreSummariesResponse_GetStatus(HandleRef self);
// RVA: 0x2DDDBA4
	internal static extern UIntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_Length(HandleRef self);
// RVA: 0x2DDDC24
	internal static extern IntPtr LeaderboardManager_FetchAllScoreSummariesResponse_GetData_GetElement(HandleRef self, UIntPtr index);
}

}
