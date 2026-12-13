// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Events
{
public interface IEventsClient
{
	void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback);
	void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback);
	void IncrementEvent(string eventId, uint stepsToIncrement);
}

}
