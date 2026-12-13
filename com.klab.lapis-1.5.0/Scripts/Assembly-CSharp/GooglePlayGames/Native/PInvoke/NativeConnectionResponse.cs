// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class NativeConnectionResponse : BaseReferenceHolder
{
// RVA: 0x1C7CF5C
	internal NativeConnectionResponse(IntPtr pointer)
	{
	}
// RVA: 0x1C7CFD0
	internal string RemoteEndpointId()
	{
		return null;
	}
// RVA: 0x1C7D060
	internal NearbyConnectionTypes.ConnectionResponse_ResponseCode ResponseCode()
	{
		return default(NearbyConnectionTypes.ConnectionResponse_ResponseCode);
	}
// RVA: 0x1C7D078
	internal byte[] Payload()
	{
		return null;
	}
// RVA: 0x1C7D11C
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C7D12C
	internal ConnectionResponse AsResponse(long localClientId)
	{
		return default(ConnectionResponse);
	}
// RVA: 0x1C7D424
	internal static NativeConnectionResponse FromPointer(IntPtr pointer)
	{
		return null;
	}
}

}
