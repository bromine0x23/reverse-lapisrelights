// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;

[Serializable]
public sealed class InterpFloat : InterpValue<float>
{
// RVA: 0x1763004
	public InterpFloat() : base()
	{
	}
// RVA: 0x1763054
	public InterpFloat(float DefaulValue) : base(DefaulValue)
	{
	}
// RVA: 0x17630B4
	protected override void Interp(float from, float to, float t)
	{
		value = from + (to - from) * t;
	}
}
