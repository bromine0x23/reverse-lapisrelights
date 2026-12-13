// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class VideoCaptureState
{
// RVA: 0x1CE1E9C
	internal static extern bool VideoCaptureState_IsCapturing(HandleRef self);
// RVA: 0x1CE1F24
	internal static extern Types.VideoCaptureMode VideoCaptureState_CaptureMode(HandleRef self);
// RVA: 0x1CE1FA4
	internal static extern Types.VideoQualityLevel VideoCaptureState_QualityLevel(HandleRef self);
// RVA: 0x1CE2024
	internal static extern bool VideoCaptureState_IsOverlayVisible(HandleRef self);
// RVA: 0x1CE20AC
	internal static extern bool VideoCaptureState_IsPaused(HandleRef self);
// RVA: 0x1CE2134
	internal static extern void VideoCaptureState_Dispose(HandleRef self);
// RVA: 0x1CE21B4
	internal static extern bool VideoCaptureState_Valid(HandleRef self);
}

}
