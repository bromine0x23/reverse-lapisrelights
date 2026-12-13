// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class TurnBasedMatch
{
	public enum MatchStatus
	{
		Active,
		AutoMatching,
		Cancelled,
		Complete,
		Expired,
		Unknown,
		Deleted
	}
	public enum MatchTurnStatus
	{
		Complete,
		Invited,
		MyTurn,
		TheirTurn,
		Unknown
	}
	private string mMatchId;
	private byte[] mData;
	private bool mCanRematch;
	private uint mAvailableAutomatchSlots;
	private string mSelfParticipantId;
	private List<Participant> mParticipants;
	private string mPendingParticipantId;
	private MatchTurnStatus mTurnStatus;
	private MatchStatus mMatchStatus;
	private uint mVariant;
	private uint mVersion;
	public string MatchId
	{
// RVA: 0x19373F4
		get
		{
			return null;
		}
	}
	public byte[] Data
	{
// RVA: 0x19373FC
		get
		{
			return null;
		}
	}
	public bool CanRematch
	{
// RVA: 0x1937404
		get
		{
			return default(bool);
		}
	}
	public string SelfParticipantId
	{
// RVA: 0x193740C
		get
		{
			return null;
		}
	}
	public Participant Self
	{
// RVA: 0x1937414
		get
		{
			return null;
		}
	}
	public List<Participant> Participants
	{
// RVA: 0x19375A0
		get
		{
			return null;
		}
	}
	public string PendingParticipantId
	{
// RVA: 0x19375A8
		get
		{
			return null;
		}
	}
	public Participant PendingParticipant
	{
// RVA: 0x19375B0
		get
		{
			return null;
		}
	}
	public MatchTurnStatus TurnStatus
	{
// RVA: 0x19375C4
		get
		{
			return default(MatchTurnStatus);
		}
	}
	public MatchStatus Status
	{
// RVA: 0x19375CC
		get
		{
			return default(MatchStatus);
		}
	}
	public uint Variant
	{
// RVA: 0x19375D4
		get
		{
			return default(uint);
		}
	}
	public uint Version
	{
// RVA: 0x19375DC
		get
		{
			return default(uint);
		}
	}
	public uint AvailableAutomatchSlots
	{
// RVA: 0x19375E4
		get
		{
			return default(uint);
		}
	}
// RVA: 0x1937320
	internal TurnBasedMatch(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, uint availableAutomatchSlots, string pendingParticipantId, MatchTurnStatus turnStatus, MatchStatus matchStatus, uint variant, uint version)
	{
	}
// RVA: 0x193741C
	public Participant GetParticipant(string participantId)
	{
		return null;
	}
// RVA: 0x19375EC
	public override string ToString()
	{
		return null;
	}
}

}
