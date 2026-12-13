// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper
{
internal static class NearbyConnections
{
// RVA: 0x2DE1DC4
	internal static extern void NearbyConnections_StartDiscovery(HandleRef self, string service_id, long duration, IntPtr helper);
// RVA: 0x2DE1E7C
	internal static extern void NearbyConnections_RejectConnectionRequest(HandleRef self, string remote_endpoint_id);
// RVA: 0x2DE1F20
	internal static extern void NearbyConnections_Disconnect(HandleRef self, string remote_endpoint_id);
// RVA: 0x2DE1FC4
	internal static extern void NearbyConnections_SendUnreliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size);
// RVA: 0x2DE2088
	internal static extern void NearbyConnections_StopAdvertising(HandleRef self);
// RVA: 0x2DE2108
	internal static extern void NearbyConnections_Dispose(HandleRef self);
// RVA: 0x2DE2188
	internal static extern void NearbyConnections_SendReliableMessage(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size);
// RVA: 0x2DE224C
	internal static extern void NearbyConnections_StopDiscovery(HandleRef self, string service_id);
// RVA: 0x2DE22F0
	internal static extern void NearbyConnections_SendConnectionRequest(HandleRef self, string name, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, NearbyConnectionTypes.ConnectionResponseCallback callback, IntPtr callback_arg, IntPtr helper);
// RVA: 0x2DE2404
	internal static extern void NearbyConnections_StartAdvertising(HandleRef self, string name, IntPtr[] app_identifiers, UIntPtr app_identifiers_size, long duration, NearbyConnectionTypes.StartAdvertisingCallback start_advertising_callback, IntPtr start_advertising_callback_arg, NearbyConnectionTypes.ConnectionRequestCallback request_callback, IntPtr request_callback_arg);
// RVA: 0x2DE2514
	internal static extern void NearbyConnections_Stop(HandleRef self);
// RVA: 0x2DE2594
	internal static extern void NearbyConnections_AcceptConnectionRequest(HandleRef self, string remote_endpoint_id, byte[] payload, UIntPtr payload_size, IntPtr helper);
}

}
