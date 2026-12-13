// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class TurnBasedManager
{
	internal delegate void TurnBasedMatchCallback(TurnBasedMatchResponse response);
	internal class MatchInboxUIResponse : BaseReferenceHolder
	{
// RVA: 0x17F9FF4
		internal MatchInboxUIResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17FA06C
		internal CommonErrorStatus.UIStatus UiStatus()
		{
			return default(CommonErrorStatus.UIStatus);
		}
// RVA: 0x17FA088
		internal NativeTurnBasedMatch Match()
		{
			return null;
		}
// RVA: 0x17FA128
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17FA138
		internal static MatchInboxUIResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class TurnBasedMatchResponse : BaseReferenceHolder
	{
// RVA: 0x17FA5A8
		internal TurnBasedMatchResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17FA620
		internal CommonErrorStatus.MultiplayerStatus ResponseStatus()
		{
			return default(CommonErrorStatus.MultiplayerStatus);
		}
// RVA: 0x17FA63C
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x17FA664
		internal NativeTurnBasedMatch Match()
		{
			return null;
		}
// RVA: 0x17FA708
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17FA718
		internal static TurnBasedMatchResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class TurnBasedMatchesResponse : BaseReferenceHolder
	{
// RVA: 0x17FA7B4
		internal TurnBasedMatchesResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x17FA82C
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x17FA848
		internal CommonErrorStatus.MultiplayerStatus Status()
		{
			return default(CommonErrorStatus.MultiplayerStatus);
		}
// RVA: 0x17FA864
		internal IEnumerable<MultiplayerInvitation> Invitations()
		{
			return null;
		}
// RVA: 0x17FA930
		internal int InvitationCount()
		{
			return default(int);
		}
// RVA: 0x17FA968
		internal IEnumerable<NativeTurnBasedMatch> MyTurnMatches()
		{
			return null;
		}
// RVA: 0x17FAA34
		internal int MyTurnMatchesCount()
		{
			return default(int);
		}
// RVA: 0x17FAA6C
		internal IEnumerable<NativeTurnBasedMatch> TheirTurnMatches()
		{
			return null;
		}
// RVA: 0x17FAB38
		internal int TheirTurnMatchesCount()
		{
			return default(int);
		}
// RVA: 0x17FAB70
		internal IEnumerable<NativeTurnBasedMatch> CompletedMatches()
		{
			return null;
		}
// RVA: 0x17FAC3C
		internal int CompletedMatchesCount()
		{
			return default(int);
		}
// RVA: 0x17FAC74
		internal static TurnBasedMatchesResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	private readonly GameServices mGameServices;
// RVA: 0x17F9114
	internal TurnBasedManager(GameServices services)
	{
	}
// RVA: 0x17F9140
	internal void GetMatch(string matchId, Action<TurnBasedMatchResponse> callback)
	{
	}
// RVA: 0x17F8D3C
	internal static void InternalTurnBasedMatchCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F92A8
	internal void CreateMatch(TurnBasedMatchConfig config, Action<TurnBasedMatchResponse> callback)
	{
	}
// RVA: 0x17F9380
	internal void ShowPlayerSelectUI(uint minimumPlayers, uint maxiumPlayers, bool allowAutomatching, Action<PlayerSelectUIResponse> callback)
	{
	}
// RVA: 0x17F8DC4
	internal static void InternalPlayerSelectUIcallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F94BC
	internal void GetAllTurnbasedMatches(Action<TurnBasedMatchesResponse> callback)
	{
	}
// RVA: 0x17F8E4C
	internal static void InternalTurnBasedMatchesCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F95D8
	internal void AcceptInvitation(MultiplayerInvitation invitation, Action<TurnBasedMatchResponse> callback)
	{
	}
// RVA: 0x17F9744
	internal void DeclineInvitation(MultiplayerInvitation invitation)
	{
	}
// RVA: 0x17F97A4
	internal void TakeTurn(NativeTurnBasedMatch match, byte[] data, MultiplayerParticipant nextParticipant, Action<TurnBasedMatchResponse> callback)
	{
	}
// RVA: 0x17F8ED4
	internal static void InternalMatchInboxUICallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F98EC
	internal void ShowInboxUI(Action<MatchInboxUIResponse> callback)
	{
	}
// RVA: 0x17F8F5C
	internal static void InternalMultiplayerStatusCallback(CommonErrorStatus.MultiplayerStatus status, IntPtr data)
	{
	}
// RVA: 0x17F9A08
	internal void LeaveDuringMyTurn(NativeTurnBasedMatch match, MultiplayerParticipant nextParticipant, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
	}
// RVA: 0x17F9B20
	internal void FinishMatchDuringMyTurn(NativeTurnBasedMatch match, byte[] data, ParticipantResults results, Action<TurnBasedMatchResponse> callback)
	{
	}
// RVA: 0x17F9C4C
	internal void ConfirmPendingCompletion(NativeTurnBasedMatch match, Action<TurnBasedMatchResponse> callback)
	{
	}
// RVA: 0x17F9D24
	internal void LeaveMatchDuringTheirTurn(NativeTurnBasedMatch match, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
	}
// RVA: 0x17F9E20
	internal void CancelMatch(NativeTurnBasedMatch match, Action<CommonErrorStatus.MultiplayerStatus> callback)
	{
	}
// RVA: 0x17F9F1C
	internal void Rematch(NativeTurnBasedMatch match, Action<TurnBasedMatchResponse> callback)
	{
	}
// RVA: 0x17F9200
	private static IntPtr ToCallbackPointer(Action<TurnBasedMatchResponse> callback)
	{
		return default(IntPtr);
	}
}

}
