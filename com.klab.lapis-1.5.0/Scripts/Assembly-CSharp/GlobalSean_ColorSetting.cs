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
			return "ColorAdjust";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x210D178
		get
		{
			return 1;
		}
	}
// RVA: 0x210D180
	public override ColorSetting Clone()
	{
		var copy = base.Clone();
		copy.Brightness = Brightness.Clone<InterpFloat>();
		copy.Contrast = Contrast.Clone<InterpFloat>();
		copy.ContrastCoeff = ContrastCoeff.Clone<InterpVector3>();
		copy.Gamma = Gamma.Clone<InterpFloat>();
		return copy;
	}
// RVA: 0x210D2CC
	internal override void Interp(ColorSetting from, ColorSetting to, float t)
	{
		base.Interp(from, to, t);
		Brightness.Interp(from.Brightness, to.Brightness, t);
		Contrast.Interp(from.Contrast, to.Contrast, t);
		ContrastCoeff.Interp(from.ContrastCoeff, to.ContrastCoeff, t);
		Gamma.Interp(from.Gamma, to.Gamma, t);
	}
// RVA: 0x210D3D0
	public ColorSetting()
	{
		Brightness = new InterpFloat(0f);
		Contrast = new InterpFloat(0f);
		ContrastCoeff = new InterpVector3(new Vector3(0.5f, 0.5f, 0.5f));
		Gamma = new InterpFloat(1f);
	}
}
