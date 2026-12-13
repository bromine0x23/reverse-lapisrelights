// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;

namespace GooglePlayGames.BasicApi.Video
{
public interface IVideoClient
{
	void GetCaptureCapabilities(Action<ResponseStatus, VideoCapabilities> callback);
	void ShowCaptureOverlay();
	void GetCaptureState(Action<ResponseStatus, VideoCaptureState> callback);
	void IsCaptureAvailable(VideoCaptureMode captureMode, Action<ResponseStatus, bool> callback);
	bool IsCaptureSupported();
	void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListener listener);
	void UnregisterCaptureOverlayStateChangedListener();
}

}
