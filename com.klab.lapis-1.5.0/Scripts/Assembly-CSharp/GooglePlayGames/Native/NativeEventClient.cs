// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
internal class NativeEventClient : IEventsClient
{
	private readonly EventManager mEventManager;
// RVA: 0x1CE4A98
	internal NativeEventClient(EventManager manager)
	{
	}
// RVA: 0x1CE99D8
	public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback)
	{
	}
// RVA: 0x1CE9AE4
	public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback)
	{
	}
// RVA: 0x1CE9BFC
	public void IncrementEvent(string eventId, uint stepsToIncrement)
	{
	}
}

}
