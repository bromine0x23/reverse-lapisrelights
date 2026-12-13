// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;

namespace GooglePlayGames.BasicApi.SavedGame
{
public struct SavedGameMetadataUpdate
{
	public struct Builder
	{
		internal bool mDescriptionUpdated;
		internal string mNewDescription;
		internal bool mCoverImageUpdated;
		internal byte[] mNewPngCoverImage;
		internal TimeSpan? mNewPlayedTime;
// RVA: 0x193983C
		public Builder WithUpdatedDescription(string description)
		{
			return default(Builder);
		}
// RVA: 0x19398BC
		public Builder WithUpdatedPngCoverImage(byte[] newPngCoverImage)
		{
			return default(Builder);
		}
// RVA: 0x19398DC
		public Builder WithUpdatedPlayedTime(TimeSpan newPlayedTime)
		{
			return default(Builder);
		}
// RVA: 0x19399BC
		public SavedGameMetadataUpdate Build()
		{
			return default(SavedGameMetadataUpdate);
		}
	}
	private readonly bool mDescriptionUpdated;
	private readonly string mNewDescription;
	private readonly bool mCoverImageUpdated;
	private readonly byte[] mNewPngCoverImage;
	private readonly TimeSpan? mNewPlayedTime;
	public bool IsDescriptionUpdated
	{
// RVA: 0x19397CC
		get
		{
			return default(bool);
		}
	}
	public string UpdatedDescription
	{
// RVA: 0x19397D4
		get
		{
			return null;
		}
	}
	public bool IsCoverImageUpdated
	{
// RVA: 0x19397DC
		get
		{
			return default(bool);
		}
	}
	public byte[] UpdatedPngCoverImage
	{
// RVA: 0x19397E4
		get
		{
			return null;
		}
	}
	public bool IsPlayedTimeUpdated
	{
// RVA: 0x19397EC
		get
		{
			return default(bool);
		}
	}
	public TimeSpan? UpdatedPlayedTime
	{
// RVA: 0x1939830
		get
		{
			return null;
		}
	}
// RVA: 0x1939790
	private SavedGameMetadataUpdate(Builder builder)
	{
	}
}

}
