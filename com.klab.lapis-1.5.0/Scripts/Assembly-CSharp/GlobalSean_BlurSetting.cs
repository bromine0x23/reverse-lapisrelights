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
			return default(int);
		}
	}
	public override string EffectName
	{
// RVA: 0x199F7E4
		get
		{
			return null;
		}
	}
// RVA: 0x199F82C
	internal override void Interp(BlurSetting from, BlurSetting to, float t)
	{
	}
// RVA: 0x199F994
	public override BlurSetting Clone()
	{
		return null;
	}
// RVA: 0x199FB58
	public BlurSetting()
	{
	}
}
