// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
internal class NativeAppIdentifier : BaseReferenceHolder
{
// RVA: 0x1C7C8C0
	internal static extern IntPtr NearbyUtils_ConstructAppIdentifier(string appId);
// RVA: 0x1C7C958
	internal NativeAppIdentifier(IntPtr pointer)
	{
	}
// RVA: 0x1C7C9CC
	internal string Id()
	{
		return null;
	}
// RVA: 0x1C7CA5C
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
// RVA: 0x1C7CA6C
	internal static NativeAppIdentifier FromString(string appId)
	{
		return null;
	}
}

}
