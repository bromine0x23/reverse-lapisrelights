// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace GooglePlayGames.BasicApi.Multiplayer
{
public interface RealTimeMultiplayerListener
{
	void OnRoomSetupProgress(float percent);
	void OnRoomConnected(bool success);
	void OnLeftRoom();
	void OnParticipantLeft(Participant participant);
	void OnPeersConnected(string[] participantIds);
	void OnPeersDisconnected(string[] participantIds);
	void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data);
}

}
