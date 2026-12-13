// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace GooglePlayGames.BasicApi.SavedGame
{
public interface IConflictResolver
{
	void ChooseMetadata(ISavedGameMetadata chosenMetadata);
	void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData);
}

}
