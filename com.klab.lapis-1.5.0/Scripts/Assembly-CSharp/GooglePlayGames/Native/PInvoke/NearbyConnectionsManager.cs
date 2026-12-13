// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
internal class NearbyConnectionsManager : BaseReferenceHolder
{
	private static readonly string sServiceId;
	public string AppBundleId
	{
// RVA: 0x1C81C80
		get
		{
			return null;
		}
	}
	public static string ServiceId
	{
// RVA: 0x1C82418
		get
		{
			return null;
		}
	}
// RVA: 0x1C81544
	internal NearbyConnectionsManager(IntPtr selfPointer)
	{
	}
// RVA: 0x1C815B8
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C815C8
	internal void SendUnreliable(string remoteEndpointId, byte[] payload)
	{
	}
// RVA: 0x1C8163C
	internal void SendReliable(string remoteEndpointId, byte[] payload)
	{
	}
// RVA: 0x1C816B0
	internal void StartAdvertising(string name, List<NativeAppIdentifier> appIds, long advertisingDuration, Action<long, NativeStartAdvertisingResult> advertisingCallback, Action<long, NativeConnectionRequest> connectionRequestCallback)
	{
	}
// RVA: 0x1C8137C
	private static void InternalStartAdvertisingCallback(long id, IntPtr result, IntPtr userData)
	{
	}
// RVA: 0x1C81414
	private static void InternalConnectionRequestCallback(long id, IntPtr result, IntPtr userData)
	{
	}
// RVA: 0x1C81958
	internal void StopAdvertising()
	{
	}
// RVA: 0x1C81970
	internal void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<long, NativeConnectionResponse> callback, NativeMessageListenerHelper listener)
	{
	}
// RVA: 0x1C814AC
	private static void InternalConnectResponseCallback(long localClientId, IntPtr response, IntPtr userData)
	{
	}
// RVA: 0x1C81AE8
	internal void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, NativeMessageListenerHelper listener)
	{
	}
// RVA: 0x1C81B70
	internal void DisconnectFromEndpoint(string remoteEndpointId)
	{
	}
// RVA: 0x1C81B98
	internal void StopAllConnections()
	{
	}
// RVA: 0x1C81BB0
	internal void StartDiscovery(string serviceId, long duration, NativeEndpointDiscoveryListenerHelper listener)
	{
	}
// RVA: 0x1C81C18
	internal void StopDiscovery(string serviceId)
	{
	}
// RVA: 0x1C81C40
	internal void RejectConnectionRequest(string remoteEndpointId)
	{
	}
// RVA: 0x1C81C68
	internal void Shutdown()
	{
	}
// RVA: 0x1C81E80
	internal static string ReadServiceId()
	{
		return null;
	}
}

}
