// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
public class NativeNearbyConnectionClientFactory
{
	private static NearbyConnectionsManager sManager;
	private static Action<INearbyConnectionClient> sCreationCallback;
// RVA: 0x1CE9E44
	internal static NearbyConnectionsManager GetManager()
	{
		return null;
	}
// RVA: 0x1CE9E9C
	public static void Create(Action<INearbyConnectionClient> callback)
	{
	}
// RVA: 0x1CE9F60
	internal static void InitializeFactory()
	{
	}
// RVA: 0x1CEA1B4
	internal static void OnManagerInitialized(NearbyConnectionsStatus.InitializationStatus status)
	{
	}
// RVA: 0x1CEA424
	public NativeNearbyConnectionClientFactory()
	{
	}
}

}
