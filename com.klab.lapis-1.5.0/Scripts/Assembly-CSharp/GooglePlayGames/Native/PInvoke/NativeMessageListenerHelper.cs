// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
internal class NativeMessageListenerHelper : BaseReferenceHolder
{
	internal delegate void OnMessageReceived(long localClientId, string remoteEndpointId, byte[] data, bool isReliable);
// RVA: 0x1C7E718
	internal NativeMessageListenerHelper()
	{
	}
// RVA: 0x1C7E790
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C7E7A0
	internal void SetOnMessageReceivedCallback(OnMessageReceived callback)
	{
	}
// RVA: 0x1C7E3FC
	private static void InternalOnMessageReceivedCallback(long id, string name, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData)
	{
	}
// RVA: 0x1C7EB18
	internal void SetOnDisconnectedCallback(Action<long, string> callback)
	{
	}
// RVA: 0x1C7E5B4
	private static void InternalOnDisconnectedCallback(long id, string lostEndpointId, IntPtr userData)
	{
	}
}

}
