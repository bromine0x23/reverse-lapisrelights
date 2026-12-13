// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
internal class NativeSavedGameClient : ISavedGameClient
{
	private class NativeConflictResolver : IConflictResolver
	{
		private readonly GooglePlayGames.Native.PInvoke.SnapshotManager mManager;
		private readonly string mConflictId;
		private readonly NativeSnapshotMetadata mOriginal;
		private readonly NativeSnapshotMetadata mUnmerged;
		private readonly Action<SavedGameRequestStatus, ISavedGameMetadata> mCompleteCallback;
		private readonly Action mRetryFileOpen;
// RVA: 0x1CF6304
		internal NativeConflictResolver(GooglePlayGames.Native.PInvoke.SnapshotManager manager, string conflictId, NativeSnapshotMetadata original, NativeSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen)
		{
		}
// RVA: 0x1CF6608
		public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData)
		{
		}
// RVA: 0x1CF67FC
		public void ChooseMetadata(ISavedGameMetadata chosenMetadata)
		{
		}
	}
	private class Prefetcher
	{
		private readonly object mLock;
		private bool mOriginalDataFetched;
		private byte[] mOriginalData;
		private bool mUnmergedDataFetched;
		private byte[] mUnmergedData;
		private Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback;
		private readonly Action<byte[], byte[]> mDataFetchedCallback;
// RVA: 0x1CF6408
		internal Prefetcher(Action<byte[], byte[]> dataFetchedCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
		}
// RVA: 0x1CF6B54
		internal void OnOriginalDataRead(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse readResponse)
		{
		}
// RVA: 0x1CF6EDC
		internal void OnUnmergedDataRead(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse readResponse)
		{
		}
// RVA: 0x1CF6DB0
		private void MaybeProceed()
		{
		}
	}
	private static readonly Regex ValidFilenameRegex;
	private readonly GooglePlayGames.Native.PInvoke.SnapshotManager mSnapshotManager;
// RVA: 0x1CE4C24
	internal NativeSavedGameClient(GooglePlayGames.Native.PInvoke.SnapshotManager manager)
	{
	}
// RVA: 0x1CF42E0
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
	}
// RVA: 0x1CF475C
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
	}
// RVA: 0x1CF44E8
	private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback)
	{
		return null;
	}
// RVA: 0x1CF4774
	public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
	}
// RVA: 0x1CF4610
	private void InternalOpen(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
	}
// RVA: 0x1CF49E8
	public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback)
	{
	}
// RVA: 0x1CF4BEC
	public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback)
	{
	}
// RVA: 0x1CF4DB0
	public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
	{
	}
// RVA: 0x1CF5160
	public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback)
	{
	}
// RVA: 0x1CF528C
	public void Delete(ISavedGameMetadata metadata)
	{
	}
// RVA: 0x1CF4580
	internal static bool IsValidFilename(string filename)
	{
		return default(bool);
	}
// RVA: 0x1CF5340
	private static Types.SnapshotConflictPolicy AsConflictPolicy(ConflictResolutionStrategy strategy)
	{
		return default(Types.SnapshotConflictPolicy);
	}
// RVA: 0x1CF5404
	private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.SnapshotOpenStatus status)
	{
		return default(SavedGameRequestStatus);
	}
// RVA: 0x1CF4918
	private static Types.DataSource AsDataSource(DataSource source)
	{
		return default(Types.DataSource);
	}
// RVA: 0x1CF54DC
	private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.ResponseStatus status)
	{
		return default(SavedGameRequestStatus);
	}
// RVA: 0x1CF562C
	private static SelectUIStatus AsUIStatus(CommonErrorStatus.UIStatus uiStatus)
	{
		return default(SelectUIStatus);
	}
// RVA: 0x1CF5048
	private static NativeSnapshotMetadataChange AsMetadataChange(SavedGameMetadataUpdate update)
	{
		return null;
	}
// RVA: 0x271033C
	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
	{
		return null;
	}
}

}
