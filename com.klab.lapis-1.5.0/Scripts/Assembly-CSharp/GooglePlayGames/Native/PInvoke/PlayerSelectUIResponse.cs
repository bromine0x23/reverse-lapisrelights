// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke
{
internal class PlayerSelectUIResponse : BaseReferenceHolder, IEnumerable<string>, IEnumerable
{
// RVA: 0x1C84008
	internal PlayerSelectUIResponse(IntPtr selfPointer)
	{
	}
// RVA: 0x1C73048
	internal CommonErrorStatus.UIStatus Status()
	{
		return default(CommonErrorStatus.UIStatus);
	}
// RVA: 0x1C8407C
	private string PlayerIdAtIndex(UIntPtr index)
	{
		return null;
	}
// RVA: 0x1C84140
	public IEnumerator<string> GetEnumerator()
	{
		return null;
	}
// RVA: 0x1C84208
	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
// RVA: 0x1C8420C
	internal uint MinimumAutomatchingPlayers()
	{
		return default(uint);
	}
// RVA: 0x1C84224
	internal uint MaximumAutomatchingPlayers()
	{
		return default(uint);
	}
// RVA: 0x1C8423C
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C8424C
	internal static PlayerSelectUIResponse FromPointer(IntPtr pointer)
	{
		return null;
	}
}

}
