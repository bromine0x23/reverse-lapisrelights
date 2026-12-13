// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class NativeVideoCapabilities : BaseReferenceHolder
{
// RVA: 0x1C81274
	internal NativeVideoCapabilities(IntPtr selfPtr)
	{
	}
// RVA: 0x1C812E8
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C74344
	internal bool IsCameraSupported()
	{
		return default(bool);
	}
// RVA: 0x1C7435C
	internal bool IsMicSupported()
	{
		return default(bool);
	}
// RVA: 0x1C74374
	internal bool IsWriteStorageSupported()
	{
		return default(bool);
	}
// RVA: 0x1C742F4
	internal bool SupportsCaptureMode(Types.VideoCaptureMode captureMode)
	{
		return default(bool);
	}
// RVA: 0x1C7431C
	internal bool SupportsQualityLevel(Types.VideoQualityLevel qualityLevel)
	{
		return default(bool);
	}
// RVA: 0x1C79990
	internal static NativeVideoCapabilities FromPointer(IntPtr pointer)
	{
		return null;
	}
}

}
