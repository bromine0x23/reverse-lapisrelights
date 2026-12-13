// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class VideoManager
{
	private readonly GameServices mServices;
	internal int NumCaptureModes
	{
// RVA: 0x17FB720
		get
		{
			return default(int);
		}
	}
	internal int NumQualityLevels
	{
// RVA: 0x17FB728
		get
		{
			return default(int);
		}
	}
// RVA: 0x17FB6B0
	internal VideoManager(GameServices services)
	{
	}
// RVA: 0x17FB730
	internal void GetCaptureCapabilities(Action<GetCaptureCapabilitiesResponse> callback)
	{
	}
// RVA: 0x17FB518
	internal static void InternalCaptureCapabilitiesCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17FB84C
	internal void ShowCaptureOverlay()
	{
	}
// RVA: 0x17FB874
	internal void GetCaptureState(Action<GetCaptureStateResponse> callback)
	{
	}
// RVA: 0x17FB5A0
	internal static void InternalCaptureStateCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17FB990
	internal void IsCaptureAvailable(Types.VideoCaptureMode captureMode, Action<IsCaptureAvailableResponse> callback)
	{
	}
// RVA: 0x17FB628
	internal static void InternalIsCaptureAvailableCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17FBAB4
	internal bool IsCaptureSupported()
	{
		return default(bool);
	}
// RVA: 0x17FBADC
	internal void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListenerHelper helper)
	{
	}
// RVA: 0x17FBB3C
	internal void UnregisterCaptureOverlayStateChangedListener()
	{
	}
}

}
