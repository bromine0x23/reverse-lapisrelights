// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class GetCaptureCapabilitiesResponse : BaseReferenceHolder
{
// RVA: 0x1C79904
	internal GetCaptureCapabilitiesResponse(IntPtr selfPointer)
	{
	}
// RVA: 0x1C79978
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C74A68
	internal CommonErrorStatus.ResponseStatus GetStatus()
	{
		return default(CommonErrorStatus.ResponseStatus);
	}
// RVA: 0x1C74A80
	internal bool RequestSucceeded()
	{
		return default(bool);
	}
// RVA: 0x1C74AA4
	internal NativeVideoCapabilities GetData()
	{
		return null;
	}
// RVA: 0x1C79A2C
	internal static GetCaptureCapabilitiesResponse FromPointer(IntPtr pointer)
	{
		return null;
	}
}

}
