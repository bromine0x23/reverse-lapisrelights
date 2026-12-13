// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class ColorSetting : EffectSetting<ColorSetting>
{
	[Tooltip("Moving the slider to the right increases tonal values and expands highlights, to the left decreases values and expands shadows.")]
	public InterpFloat Brightness;
	[Tooltip("Expands or shrinks the overall range of tonal values.")]
	public InterpFloat Contrast;
	public InterpVector3 ContrastCoeff;
	[Tooltip("Simple power function.")]
	public InterpFloat Gamma;
	public override string EffectName
	{
// RVA: 0x210D130
		get
		{
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x210D178
		get
		{
			return default(int);
		}
	}
// RVA: 0x210D180
	public override ColorSetting Clone()
	{
		return null;
	}
// RVA: 0x210D2CC
	internal override void Interp(ColorSetting from, ColorSetting to, float t)
	{
	}
// RVA: 0x210D3D0
	public ColorSetting()
	{
	}
}
