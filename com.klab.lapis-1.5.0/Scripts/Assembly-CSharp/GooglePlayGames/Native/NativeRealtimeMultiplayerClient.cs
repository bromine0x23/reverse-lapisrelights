// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
public class NativeRealtimeMultiplayerClient : IRealTimeMultiplayerClient
{
	private class NoopListener : RealTimeMultiplayerListener
	{
// RVA: 0x1CF2F7C
		public void OnRoomSetupProgress(float percent)
		{
		}
// RVA: 0x1CF2F80
		public void OnRoomConnected(bool success)
		{
		}
// RVA: 0x1CF2F84
		public void OnLeftRoom()
		{
		}
// RVA: 0x1CF2F88
		public void OnParticipantLeft(Participant participant)
		{
		}
// RVA: 0x1CF2F8C
		public void OnPeersConnected(string[] participantIds)
		{
		}
// RVA: 0x1CF2F90
		public void OnPeersDisconnected(string[] participantIds)
		{
		}
// RVA: 0x1CF2F94
		public void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data)
		{
		}
// RVA: 0x1CEC1A8
		public NoopListener()
		{
		}
	}
	private class RoomSession
	{
		private readonly object mLifecycleLock;
		private readonly OnGameThreadForwardingListener mListener;
		private readonly RealtimeManager mManager;
		private string mCurrentPlayerId;
		private State mState;
		private bool mStillPreRoomCreation;
		private Invitation mInvitation;
		private bool mShowingUI;
		private uint mMinPlayersToStart;
		internal bool ShowingUI
		{
// RVA: 0x1CF37C8
			get
			{
				return default(bool);
			}
// RVA: 0x1CED2C4
			set
			{
			}
		}
		internal uint MinPlayersToStart
		{
// RVA: 0x1CF37EC
			get
			{
				return default(uint);
			}
// RVA: 0x1CF37F4
			set
			{
			}
		}
// RVA: 0x1CEC1B0
		internal RoomSession(RealtimeManager manager, RealTimeMultiplayerListener listener)
		{
		}
// RVA: 0x1CF37FC
		internal RealtimeManager Manager()
		{
			return null;
		}
// RVA: 0x1CECA9C
		internal bool IsActive()
		{
			return default(bool);
		}
// RVA: 0x1CF0480
		internal string SelfPlayerId()
		{
			return null;
		}
// RVA: 0x1CF3804
		public void SetInvitation(Invitation invitation)
		{
		}
// RVA: 0x1CF380C
		public Invitation GetInvitation()
		{
			return null;
		}
// RVA: 0x1CF3814
		internal OnGameThreadForwardingListener OnGameThreadListener()
		{
			return null;
		}
// RVA: 0x1CEFF4C
		internal void EnterState(State handler)
		{
		}
// RVA: 0x1CEC30C
		internal void EnterState(State handler, bool fireStateEnteredEvent)
		{
		}
// RVA: 0x1CECAD0
		internal void LeaveRoom()
		{
		}
// RVA: 0x1CED38C
		internal void ShowWaitingRoomUI()
		{
		}
// RVA: 0x1CECDAC
		internal void StartRoomCreation(string currentPlayerId, Action createRoom)
		{
		}
// RVA: 0x1CEFCEC
		internal void OnRoomStatusChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CEFC24
		internal void OnConnectedSetChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CEFB4C
		internal void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
		}
// RVA: 0x1CEEB0C
		internal void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
		}
// RVA: 0x1CEFAD0
		internal void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
		{
		}
// RVA: 0x1CED940
		internal void SendMessageToAll(bool reliable, byte[] data)
		{
		}
// RVA: 0x1CED9BC
		internal void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
		{
		}
// RVA: 0x1CEDA70
		internal void SendMessage(bool reliable, string participantId, byte[] data)
		{
		}
// RVA: 0x1CEDAF4
		internal void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
		{
		}
// RVA: 0x1CEDB90
		internal List<Participant> GetConnectedParticipants()
		{
			return null;
		}
// RVA: 0x1CF381C
		internal virtual Participant GetSelf()
		{
			return null;
		}
// RVA: 0x1CF3854
		internal virtual Participant GetParticipant(string participantId)
		{
			return null;
		}
// RVA: 0x1CF3894
		internal virtual bool IsRoomConnected()
		{
			return default(bool);
		}
	}
	private class OnGameThreadForwardingListener
	{
		private readonly RealTimeMultiplayerListener mListener;
// RVA: 0x1CF2F98
		internal OnGameThreadForwardingListener(RealTimeMultiplayerListener listener)
		{
		}
// RVA: 0x1CF1440
		public void RoomSetupProgress(float percent)
		{
		}
// RVA: 0x1CEFF54
		public void RoomConnected(bool success)
		{
		}
// RVA: 0x1CF0FF0
		public void LeftRoom()
		{
		}
// RVA: 0x1CF0D8C
		public void PeersConnected(string[] participantIds)
		{
		}
// RVA: 0x1CF0E54
		public void PeersDisconnected(string[] participantIds)
		{
		}
// RVA: 0x1CF2DC4
		public void RealTimeMessageReceived(bool isReliable, string senderId, byte[] data)
		{
		}
// RVA: 0x1CF1DC0
		public void ParticipantLeft(Participant participant)
		{
		}
	}
	internal abstract class State
	{
// RVA: 0x1CF38F8
		internal virtual void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
		}
// RVA: 0x1CF399C
		internal virtual bool IsActive()
		{
			return default(bool);
		}
// RVA: 0x1CF3A48
		internal virtual void LeaveRoom()
		{
		}
// RVA: 0x1CF3AEC
		internal virtual void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting)
		{
		}
// RVA: 0x1CF3B90
		internal virtual void OnStateEntered()
		{
		}
// RVA: 0x1CF3C34
		internal virtual void OnRoomStatusChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF3CD8
		internal virtual void OnConnectedSetChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF3D7C
		internal virtual void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
		}
// RVA: 0x1CF3E20
		internal virtual void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
		{
		}
// RVA: 0x1CF3EC4
		internal virtual void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable)
		{
		}
// RVA: 0x1CF3F68
		internal virtual void SendToAll(byte[] data, int offset, int length, bool isReliable)
		{
		}
// RVA: 0x1CF400C
		internal virtual List<Participant> GetConnectedParticipants()
		{
			return null;
		}
// RVA: 0x1CF40DC
		internal virtual Participant GetSelf()
		{
			return null;
		}
// RVA: 0x1CF4188
		internal virtual Participant GetParticipant(string participantId)
		{
			return null;
		}
// RVA: 0x1CF4234
		internal virtual bool IsRoomConnected()
		{
			return default(bool);
		}
// RVA: 0x1CEFE0C
		protected State()
		{
		}
	}
	private abstract class MessagingEnabledState : State
	{
		protected readonly RoomSession mSession;
		protected NativeRealTimeRoom mRoom;
		protected Dictionary<string, GooglePlayGames.Native.PInvoke.MultiplayerParticipant> mNativeParticipants;
		protected Dictionary<string, Participant> mParticipants;
// RVA: 0x1CF010C
		protected MessagingEnabledState() { }
		internal MessagingEnabledState(RoomSession session, NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF2540
		internal void UpdateCurrentRoom(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF27F4
		internal sealed override void OnRoomStatusChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF282C
		internal virtual void HandleRoomStatusChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF2830
		internal sealed override void OnConnectedSetChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF2868
		internal virtual void HandleConnectedSetChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF286C
		internal sealed override void OnParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
		}
// RVA: 0x1CF28A4
		internal virtual void HandleParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
		}
// RVA: 0x1CF28A8
		internal sealed override List<Participant> GetConnectedParticipants()
		{
			return null;
		}
// RVA: 0x1CF29EC
		internal override void SendToSpecificRecipient(string recipientId, byte[] data, int offset, int length, bool isReliable)
		{
		}
// RVA: 0x1CF2BE0
		internal override void SendToAll(byte[] data, int offset, int length, bool isReliable)
		{
		}
// RVA: 0x1CF2D68
		internal override void OnDataReceived(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant sender, byte[] data, bool isReliable)
		{
		}
	}
	private class BeforeRoomCreateStartedState : State
	{
		private readonly RoomSession mContainingSession;
// RVA: 0x1CF1230
		internal BeforeRoomCreateStartedState(RoomSession session)
		{
		}
// RVA: 0x1CF12A0
		internal override void LeaveRoom()
		{
		}
	}
	private class RoomCreationPendingState : State
	{
		private readonly RoomSession mContainingSession;
// RVA: 0x1CF35A4
		internal RoomCreationPendingState(RoomSession session)
		{
		}
// RVA: 0x1CF3614
		internal override void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
		}
// RVA: 0x1CF3718
		internal override bool IsActive()
		{
			return default(bool);
		}
// RVA: 0x1CF3720
		internal override void LeaveRoom()
		{
		}
	}
	private class ConnectingState : MessagingEnabledState
	{
		private const float InitialPercentComplete = 20f;
		private static readonly HashSet<Types.ParticipantStatus> FailedStatuses;
		private HashSet<string> mConnectedParticipants;
		private float mPercentComplete;
		private float mPercentPerParticipant;
// RVA: 0x1CF1360
		internal ConnectingState(NativeRealTimeRoom room, RoomSession session)
		{
		}
// RVA: 0x1CF1414
		internal override void OnStateEntered()
		{
		}
// RVA: 0x1CF150C
		internal override void HandleConnectedSetChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF1CA0
		internal override void HandleParticipantStatusChanged(NativeRealTimeRoom room, GooglePlayGames.Native.PInvoke.MultiplayerParticipant participant)
		{
		}
// RVA: 0x1CF1E88
		internal override void LeaveRoom()
		{
		}
// RVA: 0x1CF1F38
		internal override void ShowWaitingRoomUI(uint minimumParticipantsBeforeStarting)
		{
		}
	}
	private class ActiveState : MessagingEnabledState
	{
// RVA: 0x1CF00FC
		internal ActiveState(NativeRealTimeRoom room, RoomSession session)
		{
		}
// RVA: 0x1CF0188
		internal override void OnStateEntered()
		{
		}
// RVA: 0x1CF022C
		internal override bool IsRoomConnected()
		{
			return default(bool);
		}
// RVA: 0x1CF0234
		internal override Participant GetParticipant(string participantId)
		{
			return null;
		}
// RVA: 0x1CF0314
		internal override Participant GetSelf()
		{
			return null;
		}
// RVA: 0x1CF04A4
		internal override void HandleConnectedSetChanged(NativeRealTimeRoom room)
		{
		}
// RVA: 0x1CF0F1C
		internal override void LeaveRoom()
		{
		}
	}
	private class ShutdownState : State
	{
		private readonly RoomSession mSession;
// RVA: 0x1CEC29C
		internal ShutdownState(RoomSession session)
		{
		}
// RVA: 0x1CF38CC
		internal override bool IsActive()
		{
			return default(bool);
		}
// RVA: 0x1CF38D4
		internal override void LeaveRoom()
		{
		}
	}
	private class LeavingRoom : State
	{
		private readonly RoomSession mSession;
		private readonly NativeRealTimeRoom mRoomToLeave;
		private readonly Action mLeavingCompleteCallback;
// RVA: 0x1CF0024
		internal LeavingRoom(RoomSession session, NativeRealTimeRoom room, Action leavingCompleteCallback)
		{
		}
// RVA: 0x1CF2410
		internal override bool IsActive()
		{
			return default(bool);
		}
// RVA: 0x1CF2418
		internal override void OnStateEntered()
		{
		}
	}
	private class AbortingRoomCreationState : State
	{
		private readonly RoomSession mSession;
// RVA: 0x1CEFD9C
		internal AbortingRoomCreationState(RoomSession session)
		{
		}
// RVA: 0x1CEFE14
		internal override bool IsActive()
		{
			return default(bool);
		}
// RVA: 0x1CEFE1C
		internal override void HandleRoomResponse(RealtimeManager.RealTimeRoomResponse response)
		{
		}
	}
	private readonly object mSessionLock;
	private readonly NativeClient mNativeClient;
	private readonly RealtimeManager mRealtimeManager;
	private RoomSession mCurrentSession;
// RVA: 0x1CE4B08
	internal NativeRealtimeMultiplayerClient(NativeClient nativeClient, RealtimeManager manager)
	{
	}
// RVA: 0x1CEC0E8
	private RoomSession GetTerminatedSession()
	{
		return null;
	}
// RVA: 0x1CEC48C
	public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, RealTimeMultiplayerListener listener)
	{
	}
// RVA: 0x1CEC498
	public void CreateQuickGame(uint minOpponents, uint maxOpponents, uint variant, ulong exclusiveBitMask, RealTimeMultiplayerListener listener)
	{
	}
// RVA: 0x1CECC00
	private static GooglePlayGames.Native.PInvoke.RealTimeEventListenerHelper HelperForSession(RoomSession session)
	{
		return null;
	}
// RVA: 0x1CECF94
	private void HandleAppPausing(bool paused)
	{
	}
// RVA: 0x1CED058
	public void CreateWithInvitationScreen(uint minOpponents, uint maxOppponents, uint variant, RealTimeMultiplayerListener listener)
	{
	}
// RVA: 0x1CED2F0
	public void ShowWaitingRoomUI()
	{
	}
// RVA: 0x1CED3C8
	public void GetAllInvitations(Action<Invitation[]> callback)
	{
	}
// RVA: 0x1CED48C
	public void AcceptFromInbox(RealTimeMultiplayerListener listener)
	{
	}
// RVA: 0x1CED6A0
	public void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener)
	{
	}
// RVA: 0x1CED8D0
	public Invitation GetInvitation()
	{
		return null;
	}
// RVA: 0x1CED02C
	public void LeaveRoom()
	{
	}
// RVA: 0x1CED8FC
	public void SendMessageToAll(bool reliable, byte[] data)
	{
	}
// RVA: 0x1CED960
	public void SendMessageToAll(bool reliable, byte[] data, int offset, int length)
	{
	}
// RVA: 0x1CEDA24
	public void SendMessage(bool reliable, string participantId, byte[] data)
	{
	}
// RVA: 0x1CEDA90
	public void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length)
	{
	}
// RVA: 0x1CEDB64
	public List<Participant> GetConnectedParticipants()
	{
		return null;
	}
// RVA: 0x1CEDBC8
	public Participant GetSelf()
	{
		return null;
	}
// RVA: 0x1CEDBFC
	public Participant GetParticipant(string participantId)
	{
		return null;
	}
// RVA: 0x1CEDC38
	public bool IsRoomConnected()
	{
		return default(bool);
	}
// RVA: 0x1CEDC6C
	public void DeclineInvitation(string invitationId)
	{
	}
// RVA: 0x13D16E4
	private static T WithDefault<T>(T presented, T defaultValue) where T : class
	{
		return null;
	}
}

}
