// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
internal class NativeNearbyConnectionsClient : INearbyConnectionClient
{
	protected class OnGameThreadMessageListener : IMessageListener
	{
		private readonly IMessageListener mListener;
// RVA: 0x1CEAE3C
		public OnGameThreadMessageListener(IMessageListener listener)
		{
		}
// RVA: 0x1CEBD90
		public void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage)
		{
		}
// RVA: 0x1CEBE7C
		public void OnRemoteEndpointDisconnected(string remoteEndpointId)
		{
		}
	}
	protected class OnGameThreadDiscoveryListener : IDiscoveryListener
	{
		private readonly IDiscoveryListener mListener;
// RVA: 0x1CEB29C
		public OnGameThreadDiscoveryListener(IDiscoveryListener listener)
		{
		}
// RVA: 0x1CEBA20
		public void OnEndpointFound(EndpointDetails discoveredEndpoint)
		{
		}
// RVA: 0x1CEBB00
		public void OnEndpointLost(string lostEndpointId)
		{
		}
	}
	private readonly NearbyConnectionsManager mManager;
// RVA: 0x1CEA144
	internal NativeNearbyConnectionsClient(NearbyConnectionsManager manager)
	{
	}
// RVA: 0x1CEA42C
	public int MaxUnreliableMessagePayloadLength()
	{
		return default(int);
	}
// RVA: 0x1CEA434
	public int MaxReliableMessagePayloadLength()
	{
		return default(int);
	}
// RVA: 0x1CEA43C
	public void SendReliable(List<string> recipientEndpointIds, byte[] payload)
	{
	}
// RVA: 0x1CEA710
	public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload)
	{
	}
// RVA: 0x1CEA444
	private void InternalSend(List<string> recipientEndpointIds, byte[] payload, bool isReliable)
	{
	}
// RVA: 0x1CEA718
	public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> requestCallback)
	{
	}
// RVA: 0x1CEA9D4
	private static long ToTimeoutMillis(TimeSpan? span)
	{
		return default(long);
	}
// RVA: 0x1CEAA78
	public void StopAdvertising()
	{
	}
// RVA: 0x1CEAA94
	public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener)
	{
	}
// RVA: 0x1CEAD00
	private static NativeMessageListenerHelper ToMessageListener(IMessageListener listener)
	{
		return null;
	}
// RVA: 0x1CEAEAC
	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
	{
	}
// RVA: 0x1CEAFD8
	public void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener)
	{
	}
// RVA: 0x1CEB158
	private static NativeEndpointDiscoveryListenerHelper ToDiscoveryListener(IDiscoveryListener listener)
	{
		return null;
	}
// RVA: 0x1CEB30C
	public void StopDiscovery(string serviceId)
	{
	}
// RVA: 0x1CEB38C
	public void RejectConnectionRequest(string requestingEndpointId)
	{
	}
// RVA: 0x1CEB40C
	public void DisconnectFromEndpoint(string remoteEndpointId)
	{
	}
// RVA: 0x1CEB428
	public void StopAllConnections()
	{
	}
// RVA: 0x1CEB444
	public string GetAppBundleId()
	{
		return null;
	}
// RVA: 0x1CEB460
	public string GetServiceId()
	{
		return null;
	}
}

}
