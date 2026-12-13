// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class CaptureOverlayStateListenerHelper
{
	internal delegate void OnCaptureOverlayStateChangedCallback(Types.VideoCaptureOverlayState arg0, IntPtr arg1);
// RVA: 0x2DDA3D8
	internal static extern void CaptureOverlayStateListenerHelper_SetOnCaptureOverlayStateChangedCallback(HandleRef self, OnCaptureOverlayStateChangedCallback callback, IntPtr callback_arg);
// RVA: 0x2DDA478
	internal static extern IntPtr CaptureOverlayStateListenerHelper_Construct();
// RVA: 0x2DDA4EC
	internal static extern void CaptureOverlayStateListenerHelper_Dispose(HandleRef self);
}

}
