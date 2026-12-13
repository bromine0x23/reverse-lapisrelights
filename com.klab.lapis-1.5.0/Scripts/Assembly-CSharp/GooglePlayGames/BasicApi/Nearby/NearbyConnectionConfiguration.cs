// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;

namespace GooglePlayGames.BasicApi.Nearby
{
public struct NearbyConnectionConfiguration
{
	public const int MaxUnreliableMessagePayloadLength = 1168;
	public const int MaxReliableMessagePayloadLength = 4096;
	private readonly Action<InitializationStatus> mInitializationCallback;
	private readonly long mLocalClientId;
	public long LocalClientId
	{
// RVA: 0x193877C
		get
		{
			return default(long);
		}
	}
	public Action<InitializationStatus> InitializationCallback
	{
// RVA: 0x1938784
		get
		{
			return null;
		}
	}
// RVA: 0x1938714
	public NearbyConnectionConfiguration(Action<InitializationStatus> callback, long localClientId)
	{
	}
}

}
