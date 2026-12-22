// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;

[Serializable]
public sealed class InterpInt : InterpValue<int>
{
// RVA: 0x17630C8
	public InterpInt()
	{
	}
// RVA: 0x1763118
	public InterpInt(int DefaulValue) : base(DefaulValue)
	{
	}
// RVA: 0x1763178
	protected override void Interp(int from, int to, float t)
	{
		value = (int)(from + (to - from) * t);
	}
}
