// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
internal class NativeEndpointDiscoveryListenerHelper : BaseReferenceHolder
{
// RVA: 0x1C7DAB8
	internal NativeEndpointDiscoveryListenerHelper()
	{
	}
// RVA: 0x1C7DB30
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C7DB40
	internal void SetOnEndpointFound(Action<long, NativeEndpointDetails> callback)
	{
	}
// RVA: 0x1C7D8BC
	private static void InternalOnEndpointFoundCallback(long id, IntPtr data, IntPtr userData)
	{
	}
// RVA: 0x1C7DC50
	internal void SetOnEndpointLostCallback(Action<long, string> callback)
	{
	}
// RVA: 0x1C7D954
	private static void InternalOnEndpointLostCallback(long id, string lostEndpointId, IntPtr userData)
	{
	}
}

}
