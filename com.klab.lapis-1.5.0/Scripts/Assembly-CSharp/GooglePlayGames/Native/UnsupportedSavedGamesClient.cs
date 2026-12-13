// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;

namespace GooglePlayGames.Native
{
internal class UnsupportedSavedGamesClient : ISavedGameClient
{
	private readonly string mMessage;
// RVA: 0x17FBB64
	public UnsupportedSavedGamesClient(string message)
	{
	}
// RVA: 0x17FBBD4
	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
	{
	}
// RVA: 0x17FBC40
	public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
	}
// RVA: 0x17FBCAC
	public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback)
	{
	}
// RVA: 0x17FBD18
	public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback)
	{
	}
// RVA: 0x17FBD84
	public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
	{
	}
// RVA: 0x17FBDF0
	public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback)
	{
	}
// RVA: 0x17FBE5C
	public void Delete(ISavedGameMetadata metadata)
	{
	}
}

}
