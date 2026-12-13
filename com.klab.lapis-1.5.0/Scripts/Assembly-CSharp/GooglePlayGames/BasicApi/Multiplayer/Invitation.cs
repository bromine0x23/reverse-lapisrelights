// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================


namespace GooglePlayGames.BasicApi.Multiplayer
{
public class Invitation
{
	public enum InvType
	{
		RealTime,
		TurnBased,
		Unknown
	}
	private InvType mInvitationType;
	private string mInvitationId;
	private Participant mInviter;
	private int mVariant;
	public InvType InvitationType
	{
// RVA: 0x193639C
		get
		{
			return default(InvType);
		}
	}
	public string InvitationId
	{
// RVA: 0x19363A4
		get
		{
			return null;
		}
	}
	public Participant Inviter
	{
// RVA: 0x19363AC
		get
		{
			return null;
		}
	}
	public int Variant
	{
// RVA: 0x19363B4
		get
		{
			return default(int);
		}
	}
// RVA: 0x193634C
	internal Invitation(InvType invType, string invId, Participant inviter, int variant)
	{
	}
// RVA: 0x19363BC
	public override string ToString()
	{
		return null;
	}
}

}
