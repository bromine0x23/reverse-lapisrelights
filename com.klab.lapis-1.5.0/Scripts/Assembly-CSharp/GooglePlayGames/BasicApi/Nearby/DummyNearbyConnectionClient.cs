// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Nearby
{
public class DummyNearbyConnectionClient : INearbyConnectionClient
{
// RVA: 0x1938078
	public int MaxUnreliableMessagePayloadLength()
	{
		return default(int);
	}
// RVA: 0x1938080
	public int MaxReliableMessagePayloadLength()
	{
		return default(int);
	}
// RVA: 0x1938088
	public void SendReliable(List<string> recipientEndpointIds, byte[] payload)
	{
	}
// RVA: 0x19380F4
	public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload)
	{
	}
// RVA: 0x1938160
	public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback)
	{
	}
// RVA: 0x19381EC
	public void StopAdvertising()
	{
	}
// RVA: 0x1938258
	public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener)
	{
	}
// RVA: 0x1938344
	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
	{
	}
// RVA: 0x19383B0
	public void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener)
	{
	}
// RVA: 0x193841C
	public void StopDiscovery(string serviceId)
	{
	}
// RVA: 0x1938488
	public void RejectConnectionRequest(string requestingEndpointId)
	{
	}
// RVA: 0x19384F4
	public void DisconnectFromEndpoint(string remoteEndpointId)
	{
	}
// RVA: 0x1938560
	public void StopAllConnections()
	{
	}
// RVA: 0x19385CC
	public string LocalEndpointId()
	{
		return null;
	}
// RVA: 0x193861C
	public string LocalDeviceId()
	{
		return null;
	}
// RVA: 0x1938664
	public string GetAppBundleId()
	{
		return null;
	}
// RVA: 0x19386AC
	public string GetServiceId()
	{
		return null;
	}
// RVA: 0x19386F4
	public DummyNearbyConnectionClient()
	{
	}
}

}
