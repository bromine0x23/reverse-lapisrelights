// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class NativeVideoCaptureState : BaseReferenceHolder
{
// RVA: 0x1C812F8
	internal NativeVideoCaptureState(IntPtr selfPtr)
	{
	}
// RVA: 0x1C8136C
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C7459C
	internal bool IsCapturing()
	{
		return default(bool);
	}
// RVA: 0x1C745B4
	internal Types.VideoCaptureMode CaptureMode()
	{
		return default(Types.VideoCaptureMode);
	}
// RVA: 0x1C745CC
	internal Types.VideoQualityLevel QualityLevel()
	{
		return default(Types.VideoQualityLevel);
	}
// RVA: 0x1C745E4
	internal bool IsOverlayVisible()
	{
		return default(bool);
	}
// RVA: 0x1C745FC
	internal bool IsPaused()
	{
		return default(bool);
	}
// RVA: 0x1C79B54
	internal static NativeVideoCaptureState FromPointer(IntPtr pointer)
	{
		return null;
	}
}

}
