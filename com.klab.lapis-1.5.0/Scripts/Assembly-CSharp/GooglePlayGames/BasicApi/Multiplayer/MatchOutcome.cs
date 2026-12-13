// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
public class MatchOutcome
{
	public enum ParticipantResult
	{
		Unset = -1,
		None,
		Win,
		Loss,
		Tie
	}
	public const uint PlacementUnset = 0u;
	private List<string> mParticipantIds;
	private Dictionary<string, uint> mPlacements;
	private Dictionary<string, ParticipantResult> mResults;
	public List<string> ParticipantIds
	{
// RVA: 0x1936BC8
		get
		{
			return null;
		}
	}
// RVA: 0x1936A1C
	public MatchOutcome()
	{
	}
// RVA: 0x1936ADC
	public void SetParticipantResult(string participantId, ParticipantResult result, uint placement)
	{
	}
// RVA: 0x1936BB4
	public void SetParticipantResult(string participantId, ParticipantResult result)
	{
	}
// RVA: 0x1936BBC
	public void SetParticipantResult(string participantId, uint placement)
	{
	}
// RVA: 0x1936BD0
	public ParticipantResult GetResultFor(string participantId)
	{
		return default(ParticipantResult);
	}
// RVA: 0x1936C6C
	public uint GetPlacementFor(string participantId)
	{
		return default(uint);
	}
// RVA: 0x1936D08
	public override string ToString()
	{
		return null;
	}
}

}
