// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public sealed class InterpVector2 : InterpValue<Vector2>
{
// RVA: 0x1763280
	public InterpVector2()
	{
	}
// RVA: 0x17632D0
	public InterpVector2(Vector2 DefaulValue) : base(DefaulValue)
	{
	}
// RVA: 0x1763338
	protected override void Interp(Vector2 from, Vector2 to, float t)
	{
		value.x = from.x + (to.x - from.x) * t;
		value.y = from.y + (to.y - from.y) * t;
	}
// RVA: 0x1763358
	public static implicit operator Vector3(InterpVector2 prop)
	{
		return prop.value;
	}
// RVA: 0x17633D8
	public static implicit operator Vector4(InterpVector2 prop)
	{
		return prop.value;
	}
}
