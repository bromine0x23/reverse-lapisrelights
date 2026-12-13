// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class EventManager
{
	internal class FetchResponse : BaseReferenceHolder
	{
// RVA: 0x1C779A4
		internal FetchResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x1C77A18
		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			return default(CommonErrorStatus.ResponseStatus);
		}
// RVA: 0x1C77A30
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x1C77A54
		internal NativeEvent Data()
		{
			return null;
		}
// RVA: 0x1C77AEC
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x1C77AFC
		internal static FetchResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	internal class FetchAllResponse : BaseReferenceHolder
	{
// RVA: 0x1C77568
		internal FetchAllResponse(IntPtr selfPointer)
		{
		}
// RVA: 0x1C775DC
		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			return default(CommonErrorStatus.ResponseStatus);
		}
// RVA: 0x1C775F4
		internal List<NativeEvent> Data()
		{
			return null;
		}
// RVA: 0x1C77764
		internal bool RequestSucceeded()
		{
			return default(bool);
		}
// RVA: 0x1C77788
		protected override void CallDispose(HandleRef selfPointer)
		{
		}
// RVA: 0x1C77798
		internal static FetchAllResponse FromPointer(IntPtr pointer)
		{
			return null;
		}
	}
	private readonly GameServices mServices;
// RVA: 0x1C7726C
	internal EventManager(GameServices services)
	{
	}
// RVA: 0x1C772DC
	internal void FetchAll(Types.DataSource source, Action<FetchAllResponse> callback)
	{
	}
// RVA: 0x1C77164
	internal static void InternalFetchAllCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x1C773FC
	internal void Fetch(Types.DataSource source, string eventId, Action<FetchResponse> callback)
	{
	}
// RVA: 0x1C771E8
	internal static void InternalFetchCallback(IntPtr response, IntPtr data)
	{
	}
// RVA: 0x1C7752C
	internal void Increment(string eventId, uint steps)
	{
	}
}

}
