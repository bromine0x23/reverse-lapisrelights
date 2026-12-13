// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.SavedGame;

namespace GooglePlayGames.Native.PInvoke
{
internal class NativeSnapshotMetadata : BaseReferenceHolder, ISavedGameMetadata
{
	public bool IsOpen
	{
// RVA: 0x1C7FD34
		get
		{
			return default(bool);
		}
	}
	public string Filename
	{
// RVA: 0x1C7FD4C
		get
		{
			return null;
		}
	}
	public string Description
	{
// RVA: 0x1C7FDDC
		get
		{
			return null;
		}
	}
	public string CoverImageURL
	{
// RVA: 0x1C7FE6C
		get
		{
			return null;
		}
	}
	public TimeSpan TotalTimePlayed
	{
// RVA: 0x1C7FEFC
		get
		{
			return default(TimeSpan);
		}
	}
	public DateTime LastModifiedTimestamp
	{
// RVA: 0x1C7FFA8
		get
		{
			return default(DateTime);
		}
	}
// RVA: 0x1C7FCC0
	internal NativeSnapshotMetadata(IntPtr selfPointer)
	{
	}
// RVA: 0x1C800DC
	public override string ToString()
	{
		return null;
	}
// RVA: 0x1C8032C
	protected override void CallDispose(HandleRef selfPointer)
	{
	}
}

}
