// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class GetCaptureStateResponse : BaseReferenceHolder
{
// RVA: 0x1C79AC8
	internal GetCaptureStateResponse(IntPtr selfPointer)
	{
	}
// RVA: 0x1C79B3C
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C74BD8
	internal NativeVideoCaptureState GetData()
	{
		return null;
	}
// RVA: 0x1C74B9C
	internal CommonErrorStatus.ResponseStatus GetStatus()
	{
		return default(CommonErrorStatus.ResponseStatus);
	}
// RVA: 0x1C74BB4
	internal bool RequestSucceeded()
	{
		return default(bool);
	}
// RVA: 0x1C79BF0
	internal static GetCaptureStateResponse FromPointer(IntPtr pointer)
	{
		return null;
	}
}

}
