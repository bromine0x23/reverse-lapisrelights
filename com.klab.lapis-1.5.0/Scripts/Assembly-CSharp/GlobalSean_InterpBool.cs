// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;

[Serializable]
public sealed class InterpBool : InterpValue<bool>
{
// RVA: 0x1762DA4
	public InterpBool() : base()
	{
	}
// RVA: 0x1762DF4
	public InterpBool(bool DefaulValue) : base(DefaulValue)
	{
	}
// RVA: 0x1762E54
	public override bool Interp(InterpValue from, InterpValue to, float t)
	{
		if (!to.Override) return false;
		bool fromValue = from.GetValue<bool>();
		bool toValue = to.GetValue<bool>();
		if (fromValue == toValue) return false;
		value = to.GetValue<bool>();
		return true;
	}
}
