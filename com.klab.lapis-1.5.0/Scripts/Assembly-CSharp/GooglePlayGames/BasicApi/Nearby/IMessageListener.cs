// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace GooglePlayGames.BasicApi.Nearby
{
public interface IMessageListener
{
	void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage);
	void OnRemoteEndpointDisconnected(string remoteEndpointId);
}

}
