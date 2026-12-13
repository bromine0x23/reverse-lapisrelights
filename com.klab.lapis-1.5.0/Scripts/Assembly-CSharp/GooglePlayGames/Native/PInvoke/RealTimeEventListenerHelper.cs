// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
internal class RealTimeEventListenerHelper : BaseReferenceHolder
{
// RVA: 0x17F3EB8
	internal RealTimeEventListenerHelper(IntPtr selfPointer)
	{
	}
// RVA: 0x17F3F30
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x17F3F40
	internal RealTimeEventListenerHelper SetOnRoomStatusChangedCallback(Action<NativeRealTimeRoom> callback)
	{
		return null;
	}
// RVA: 0x17F383C
	internal static void InternalOnRoomStatusChangedCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F40BC
	internal RealTimeEventListenerHelper SetOnRoomConnectedSetChangedCallback(Action<NativeRealTimeRoom> callback)
	{
		return null;
	}
// RVA: 0x17F38C4
	internal static void InternalOnRoomConnectedSetChangedCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x17F4174
	internal RealTimeEventListenerHelper SetOnP2PConnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
	{
		return null;
	}
// RVA: 0x17F394C
	internal static void InternalOnP2PConnectedCallback(IntPtr room, IntPtr participant, IntPtr data)
	{
	}
// RVA: 0x17F45DC
	internal RealTimeEventListenerHelper SetOnP2PDisconnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
	{
		return null;
	}
// RVA: 0x17F39B4
	internal static void InternalOnP2PDisconnectedCallback(IntPtr room, IntPtr participant, IntPtr data)
	{
	}
// RVA: 0x17F46B8
	internal RealTimeEventListenerHelper SetOnParticipantStatusChangedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
	{
		return null;
	}
// RVA: 0x17F3A1C
	internal static void InternalOnParticipantStatusChangedCallback(IntPtr room, IntPtr participant, IntPtr data)
	{
	}
// RVA: 0x17F4250
	internal static void PerformRoomAndParticipantCallback(string callbackName, IntPtr room, IntPtr participant, IntPtr data)
	{
	}
// RVA: 0x17F497C
	internal RealTimeEventListenerHelper SetOnDataReceivedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool> callback)
	{
		return null;
	}
// RVA: 0x17F3A84
	internal static void InternalOnDataReceived(IntPtr room, IntPtr participant, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData)
	{
	}
// RVA: 0x17F3FF8
	private static IntPtr ToCallbackPointer(Action<NativeRealTimeRoom> callback)
	{
		return default(IntPtr);
	}
// RVA: 0x17F4ADC
	internal static RealTimeEventListenerHelper Create()
	{
		return null;
	}
}

}
