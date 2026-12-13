// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Video;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native
{
internal class NativeVideoClient : IVideoClient
{
	private readonly VideoManager mManager;
// RVA: 0x1C73F78
	internal NativeVideoClient(VideoManager manager)
	{
	}
// RVA: 0x1C73FE8
	public void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback)
	{
	}
// RVA: 0x1C740D8
	private VideoCapabilities FromNativeVideoCapabilities(NativeVideoCapabilities capabilities)
	{
		return null;
	}
// RVA: 0x1C7438C
	public void ShowCaptureOverlay()
	{
	}
// RVA: 0x1C743A8
	public void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback)
	{
	}
// RVA: 0x1C74498
	private VideoCaptureState FromNativeVideoCaptureState(NativeVideoCaptureState captureState)
	{
		return null;
	}
// RVA: 0x1C74614
	public void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback)
	{
	}
// RVA: 0x1C74720
	public bool IsCaptureSupported()
	{
		return default(bool);
	}
// RVA: 0x1C7473C
	public void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener)
	{
	}
// RVA: 0x1C7496C
	public void UnregisterCaptureOverlayStateChangedListener()
	{
	}
}

}
