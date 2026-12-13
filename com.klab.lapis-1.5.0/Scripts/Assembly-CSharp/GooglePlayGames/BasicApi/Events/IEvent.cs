// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace GooglePlayGames.BasicApi.Events
{
public interface IEvent
{
	string Id
	{
		get;
	}
	string Name
	{
		get;
	}
	string Description
	{
		get;
	}
	string ImageUrl
	{
		get;
	}
	ulong CurrentCount
	{
		get;
	}
	EventVisibility Visibility
	{
		get;
	}
}

}
