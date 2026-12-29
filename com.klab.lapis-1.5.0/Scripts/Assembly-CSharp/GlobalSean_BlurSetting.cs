// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class BlurSetting : EffectSetting<BlurSetting>
{
	public enum BlurType
	{
		simple,
		gaussian,
		fastgaussian,
		grainy,
		depthOfField
	}
	public BlurType blurType;
	public InterpFloat BlurSize;
	public InterpFloat BlurLevel;
	public InterpFloat BlurDistance;
	public InterpFloat focalLength;
	[SerializeField]
	public SceneReference DofFocal;
	public InterpFloat focalSize;
	public InterpFloat aperture;
	public override int DebugStepCount
	{
// RVA: 0x199F7DC
		get
		{
			return 2;
		}
	}
	public override string EffectName
	{
// RVA: 0x199F7E4
		get
		{
			return "Blur";
		}
	}
// RVA: 0x199F82C
	internal override void Interp(BlurSetting from, BlurSetting to, float t)
	{
		base.Interp(from, to, t);
		if (blurType != to.blurType)
		{
			blurType = to.blurType;
			Changed = true;
		}
		BlurSize.Interp(from.BlurSize, to.BlurSize, t);
		BlurLevel.Interp(from.BlurLevel, to.BlurLevel, t);
		BlurDistance.Interp(from.BlurDistance, to.BlurDistance, t);
		focalLength.Interp(from.focalLength, to.focalLength, t);
		DofFocal = to.DofFocal;
		focalSize.Interp(from.focalSize, to.focalSize, t);
		aperture.Interp(from.aperture, to.aperture, t);
	}
// RVA: 0x199F994
	public override BlurSetting Clone()
	{
		var copy = base.Clone();
		copy.BlurSize = BlurSize.Clone<InterpFloat>();
		copy.BlurLevel = BlurLevel.Clone<InterpFloat>();
		copy.BlurDistance = BlurDistance.Clone<InterpFloat>();
		copy.focalLength = focalLength.Clone<InterpFloat>();
		copy.DofFocal = DofFocal.Clone();
		copy.focalSize = focalSize.Clone<InterpFloat>();
		copy.aperture = aperture.Clone<InterpFloat>();
		return copy;
	}
// RVA: 0x199FB58
	public BlurSetting()
	{
		BlurSize = new InterpFloat(2f);
		BlurLevel = new InterpFloat(2f);
		BlurDistance = new InterpFloat(1.5f);
		focalLength = new InterpFloat(10f);
		focalSize = new InterpFloat(0.05f);
		aperture = new InterpFloat(11.5f);
	}
}
