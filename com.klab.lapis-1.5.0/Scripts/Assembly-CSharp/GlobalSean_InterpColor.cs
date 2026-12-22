// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public sealed class InterpColor : InterpValue<Color>
{
// RVA: 0x1762F04
	public InterpColor()
	{
	}
// RVA: 0x1762F54
	public InterpColor(Color DefaulValue) : base(DefaulValue)
	{
	}
// RVA: 0x1762FD4
	protected override void Interp(Color from, Color to, float t)
	{
		value = from + (to - from) * t;
	}
}
