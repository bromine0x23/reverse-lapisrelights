// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class Participant : IComparable<Participant>
{
	public enum ParticipantStatus
	{
		NotInvitedYet,
		Invited,
		Joined,
		Declined,
		Left,
		Finished,
		Unresponsive,
		Unknown
	}
	private string mDisplayName;
	private readonly string mParticipantId;
	private ParticipantStatus mStatus;
	private Player mPlayer;
	private bool mIsConnectedToRoom;
	public string DisplayName
	{
// RVA: 0x1936ECC
		get
		{
			return null;
		}
	}
	public string ParticipantId
	{
// RVA: 0x1936ED4
		get
		{
			return null;
		}
	}
	public ParticipantStatus Status
	{
// RVA: 0x1936EDC
		get
		{
			return default(ParticipantStatus);
		}
	}
	public Player Player
	{
// RVA: 0x1936EE4
		get
		{
			return null;
		}
	}
	public bool IsConnectedToRoom
	{
// RVA: 0x1936EEC
		get
		{
			return default(bool);
		}
	}
	public bool IsAutomatch
	{
// RVA: 0x1936EF4
		get
		{
			return default(bool);
		}
	}
// RVA: 0x1936F04
	internal Participant(string displayName, string participantId, ParticipantStatus status, Player player, bool connectedToRoom)
	{
	}
// RVA: 0x1936FBC
	public override string ToString()
	{
		return null;
	}
// RVA: 0x19371B8
	public int CompareTo(Participant other)
	{
		return default(int);
	}
// RVA: 0x19371DC
	public override bool Equals(object obj)
	{
		return default(bool);
	}
// RVA: 0x1937300
	public override int GetHashCode()
	{
		return default(int);
	}
}

}
