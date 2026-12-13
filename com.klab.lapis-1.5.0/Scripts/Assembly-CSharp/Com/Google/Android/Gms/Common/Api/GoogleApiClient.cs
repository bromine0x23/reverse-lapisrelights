// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common.Api
{
public class GoogleApiClient : JavaObjWrapper
{
	private const string CLASS_NAME = "com/google/android/gms/common/api/GoogleApiClient";
// RVA: 0x210D4D8
	public GoogleApiClient(IntPtr ptr)
	{
	}
// RVA: 0x210D4E0
	public GoogleApiClient()
	{
	}
// RVA: 0x210D534
	public object getContext()
	{
		return null;
	}
// RVA: 0x210D630
	public void connect()
	{
	}
// RVA: 0x210D724
	public void disconnect()
	{
	}
// RVA: 0x210D818
	public void dump(string arg_string_1, object arg_object_2, object arg_object_3, string[] arg_string_4)
	{
	}
// RVA: 0x210D970
	public ConnectionResult blockingConnect(long arg_long_1, object arg_object_2)
	{
		return null;
	}
// RVA: 0x210DA98
	public ConnectionResult blockingConnect()
	{
		return null;
	}
// RVA: 0x210DB94
	public PendingResult<Status> clearDefaultAccountAndReconnect()
	{
		return null;
	}
// RVA: 0x210DC90
	public ConnectionResult getConnectionResult(object arg_object_1)
	{
		return null;
	}
// RVA: 0x210DD64
	public int getSessionId()
	{
		return default(int);
	}
// RVA: 0x210DE60
	public bool isConnecting()
	{
		return default(bool);
	}
// RVA: 0x210DF5C
	public bool isConnectionCallbacksRegistered(object arg_object_1)
	{
		return default(bool);
	}
// RVA: 0x210E030
	public bool isConnectionFailedListenerRegistered(object arg_object_1)
	{
		return default(bool);
	}
// RVA: 0x210E104
	public void reconnect()
	{
	}
// RVA: 0x210E1F8
	public void registerConnectionCallbacks(object arg_object_1)
	{
	}
// RVA: 0x210E2C4
	public void registerConnectionFailedListener(object arg_object_1)
	{
	}
// RVA: 0x210E390
	public void stopAutoManage(object arg_object_1)
	{
	}
// RVA: 0x210E45C
	public void unregisterConnectionCallbacks(object arg_object_1)
	{
	}
// RVA: 0x210E528
	public void unregisterConnectionFailedListener(object arg_object_1)
	{
	}
// RVA: 0x210E5F4
	public bool hasConnectedApi(object arg_object_1)
	{
		return default(bool);
	}
// RVA: 0x210E6C8
	public object getLooper()
	{
		return null;
	}
// RVA: 0x210E7C4
	public bool isConnected()
	{
		return default(bool);
	}
}

}
