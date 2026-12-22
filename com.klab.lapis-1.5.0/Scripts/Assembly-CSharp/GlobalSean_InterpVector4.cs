// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public sealed class InterpVector4 : InterpValue<Vector4>
{
// RVA: 0x1763670
	public InterpVector4()
	{
	}
// RVA: 0x17636C0
	public InterpVector4(Vector4 DefaulValue) : base(DefaulValue)
	{
	}
// RVA: 0x1763740
	protected override void Interp(Vector4 from, Vector4 to, float t)
	{
		value = from + (to - from) * t;
	}
// RVA: 0x1763770
	public static implicit operator Vector2(InterpVector4 prop)
	{
		return prop.value;
	}
// RVA: 0x1763804
	public static implicit operator Vector3(InterpVector4 prop)
	{
		return prop.value;
	}
}
