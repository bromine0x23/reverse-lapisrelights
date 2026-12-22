// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public sealed class InterpVector3 : InterpValue<Vector3>
{
// RVA: 0x1763458
	public InterpVector3()
	{
	}
// RVA: 0x17634A8
	public InterpVector3(Vector3 DefaulValue) : base(DefaulValue)
	{
	}
// RVA: 0x1763520
	protected override void Interp(Vector3 from, Vector3 to, float t)
	{
		value = from + (to - from) * t;
	}
// RVA: 0x1763550
	public static implicit operator Vector2(InterpVector3 prop)
	{
		return prop.value;
	}
// RVA: 0x17635E0
	public static implicit operator Vector4(InterpVector3 prop)
	{
		return prop.value;
	}
}
