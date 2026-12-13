// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class ParticipantResults : BaseReferenceHolder
{
// RVA: 0x1C80C44
	internal ParticipantResults(IntPtr selfPointer)
	{
	}
// RVA: 0x1C724B4
	internal bool HasResultsForParticipant(string participantId)
	{
		return default(bool);
	}
// RVA: 0x1C72504
	internal uint PlacingForParticipant(string participantId)
	{
		return default(uint);
	}
// RVA: 0x1C724DC
	internal Types.MatchResult ResultsForParticipant(string participantId)
	{
		return default(Types.MatchResult);
	}
// RVA: 0x1C7252C
	internal ParticipantResults WithResult(string participantId, uint placing, Types.MatchResult result)
	{
		return null;
	}
// RVA: 0x1C82E2C
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
}

}
