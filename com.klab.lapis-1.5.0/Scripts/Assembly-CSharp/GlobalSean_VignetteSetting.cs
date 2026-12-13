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
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x2C7149C
		get
		{
			return default(int);
		}
	}
// RVA: 0x2C714A4
	public override VignetteSetting Clone()
	{
		return null;
	}
// RVA: 0x2C715BC
	internal override void Interp(VignetteSetting from, VignetteSetting to, float t)
	{
	}
// RVA: 0x2C716C8
	public VignetteSetting()
	{
	}
}
