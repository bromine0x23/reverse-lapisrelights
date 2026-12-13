// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class VideoManager
{
	internal delegate void CaptureCapabilitiesCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void CaptureStateCallback(IntPtr arg0, IntPtr arg1);
	internal delegate void IsCaptureAvailableCallback(IntPtr arg0, IntPtr arg1);
// RVA: 0x1CE223C
	internal static extern void VideoManager_GetCaptureCapabilities(HandleRef self, CaptureCapabilitiesCallback callback, IntPtr callback_arg);
// RVA: 0x1CE22DC
	internal static extern void VideoManager_ShowCaptureOverlay(HandleRef self);
// RVA: 0x1CE235C
	internal static extern void VideoManager_GetCaptureState(HandleRef self, CaptureStateCallback callback, IntPtr callback_arg);
// RVA: 0x1CE23FC
	internal static extern void VideoManager_IsCaptureAvailable(HandleRef self, Types.VideoCaptureMode capture_mode, IsCaptureAvailableCallback callback, IntPtr callback_arg);
// RVA: 0x1CE24AC
	internal static extern bool VideoManager_IsCaptureSupported(HandleRef self);
// RVA: 0x1CE2534
	internal static extern void VideoManager_RegisterCaptureOverlayStateChangedListener(HandleRef self, IntPtr helper);
// RVA: 0x1CE25C4
	internal static extern void VideoManager_UnregisterCaptureOverlayStateChangedListener(HandleRef self);
// RVA: 0x1CE2644
	internal static extern void VideoManager_GetCaptureCapabilitiesResponse_Dispose(HandleRef self);
// RVA: 0x1CE26C4
	internal static extern CommonErrorStatus.ResponseStatus VideoManager_GetCaptureCapabilitiesResponse_GetStatus(HandleRef self);
// RVA: 0x1CE2744
	internal static extern IntPtr VideoManager_GetCaptureCapabilitiesResponse_GetVideoCapabilities(HandleRef self);
// RVA: 0x1CE27C4
	internal static extern void VideoManager_GetCaptureStateResponse_Dispose(HandleRef self);
// RVA: 0x1CE2844
	internal static extern CommonErrorStatus.ResponseStatus VideoManager_GetCaptureStateResponse_GetStatus(HandleRef self);
// RVA: 0x1CE28C4
	internal static extern IntPtr VideoManager_GetCaptureStateResponse_GetVideoCaptureState(HandleRef self);
// RVA: 0x1CE2944
	internal static extern void VideoManager_IsCaptureAvailableResponse_Dispose(HandleRef self);
// RVA: 0x1CE29C4
	internal static extern CommonErrorStatus.ResponseStatus VideoManager_IsCaptureAvailableResponse_GetStatus(HandleRef self);
// RVA: 0x1CE2A44
	internal static extern bool VideoManager_IsCaptureAvailableResponse_GetIsCaptureAvailable(HandleRef self);
}

}
