// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class ParticipantResults
{
// RVA: 0x2DE312C
	internal static extern IntPtr ParticipantResults_WithResult(HandleRef self, string participant_id, uint placing, Types.MatchResult result);
// RVA: 0x2DE31F0
	internal static extern bool ParticipantResults_Valid(HandleRef self);
// RVA: 0x2DE3278
	internal static extern Types.MatchResult ParticipantResults_MatchResultForParticipant(HandleRef self, string participant_id);
// RVA: 0x2DE3324
	internal static extern uint ParticipantResults_PlaceForParticipant(HandleRef self, string participant_id);
// RVA: 0x2DE33D0
	internal static extern bool ParticipantResults_HasResultsForParticipant(HandleRef self, string participant_id);
// RVA: 0x2DE3480
	internal static extern void ParticipantResults_Dispose(HandleRef self);
}

}
