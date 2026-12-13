// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class NearbyConnectionsManagerBuilder : BaseReferenceHolder
{
// RVA: 0x1C8272C
	internal NearbyConnectionsManagerBuilder()
	{
	}
// RVA: 0x1C827A4
	internal NearbyConnectionsManagerBuilder SetOnInitializationFinished(Action<NearbyConnectionsStatus.InitializationStatus> callback)
	{
		return null;
	}
// RVA: 0x1C82564
	private static void InternalOnInitializationFinishedCallback(NearbyConnectionsStatus.InitializationStatus status, IntPtr userData)
	{
	}
// RVA: 0x1C82878
	internal NearbyConnectionsManagerBuilder SetLocalClientId(long localClientId)
	{
		return null;
	}
// RVA: 0x1C828AC
	internal NearbyConnectionsManagerBuilder SetDefaultLogLevel(Types.LogLevel minLevel)
	{
		return null;
	}
// RVA: 0x1C828E0
	internal NearbyConnectionsManager Build(PlatformConfiguration configuration)
	{
		return null;
	}
// RVA: 0x1C82988
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
}

}
