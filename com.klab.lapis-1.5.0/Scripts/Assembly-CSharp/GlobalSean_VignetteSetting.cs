// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;

[Serializable]
public class VignetteSetting : EffectSetting<VignetteSetting>
{
	public InterpFloat vignetteBeginRadius;
	public InterpFloat vignetteExpandRadius;
	public InterpColor vignetteColor;
	public override string EffectName
	{
// RVA: 0x2C71454
		get
		{
			return "Vignette";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x2C7149C
		get
		{
			return 1;
		}
	}
// RVA: 0x2C714A4
	public override VignetteSetting Clone()
	{
		var copy = base.Clone();
		copy.vignetteBeginRadius = vignetteBeginRadius.Clone<InterpFloat>();
		copy.vignetteExpandRadius = vignetteExpandRadius.Clone<InterpFloat>();
		copy.vignetteColor = vignetteColor.Clone<InterpColor>();
		return copy;
	}
// RVA: 0x2C715BC
	internal override void Interp(VignetteSetting from, VignetteSetting to, float t)
	{
		base.Interp(from, to, t);
		if (vignetteBeginRadius.Interp(from.vignetteBeginRadius, to.vignetteBeginRadius, t)) Changed = true;
		if (vignetteExpandRadius.Interp(from.vignetteExpandRadius, to.vignetteExpandRadius, t)) Changed = true;
		if (vignetteColor.Interp(from.vignetteColor, to.vignetteColor, t)) Changed = true;
	}
// RVA: 0x2C716C8
	public VignetteSetting()
	{
		vignetteBeginRadius = new InterpFloat(0.166f);
		vignetteExpandRadius = new InterpFloat(1.34f);
		vignetteColor = new InterpColor(UnityEngine.Color.black);
	}
}
