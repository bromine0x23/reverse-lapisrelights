// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace GooglePlayGames.BasicApi.Nearby
{
public struct ConnectionResponse
{
	public enum Status
	{
		Accepted,
		Rejected,
		ErrorInternal,
		ErrorNetworkNotConnected,
		ErrorEndpointNotConnected,
		ErrorAlreadyConnected
	}
	private static readonly byte[] EmptyPayload;
	private readonly long mLocalClientId;
	private readonly string mRemoteEndpointId;
	private readonly Status mResponseStatus;
	private readonly byte[] mPayload;
	public long LocalClientId
	{
// RVA: 0x1937CF0
		get
		{
			return default(long);
		}
	}
	public string RemoteEndpointId
	{
// RVA: 0x1937CF8
		get
		{
			return null;
		}
	}
	public Status ResponseStatus
	{
// RVA: 0x1937D00
		get
		{
			return default(Status);
		}
	}
	public byte[] Payload
	{
// RVA: 0x1937D08
		get
		{
			return null;
		}
	}
// RVA: 0x1937C58
	private ConnectionResponse(long localClientId, string remoteEndpointId, Status code, byte[] payload)
	{
	}
// RVA: 0x1937D10
	public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId)
	{
		return default(ConnectionResponse);
	}
// RVA: 0x1937DA4
	public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId)
	{
		return default(ConnectionResponse);
	}
// RVA: 0x1937E38
	public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId)
	{
		return default(ConnectionResponse);
	}
// RVA: 0x1937ECC
	public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId)
	{
		return default(ConnectionResponse);
	}
// RVA: 0x1937F60
	public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload)
	{
		return default(ConnectionResponse);
	}
// RVA: 0x1937F80
	public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId)
	{
		return default(ConnectionResponse);
	}
}

}
