// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;

namespace GooglePlayGames.BasicApi.SavedGame
{
public interface ISavedGameMetadata
{
	bool IsOpen
	{
		get;
	}
	string Filename
	{
		get;
	}
	string Description
	{
		get;
	}
	string CoverImageURL
	{
		get;
	}
	TimeSpan TotalTimePlayed
	{
		get;
	}
	DateTime LastModifiedTimestamp
	{
		get;
	}
}

}
