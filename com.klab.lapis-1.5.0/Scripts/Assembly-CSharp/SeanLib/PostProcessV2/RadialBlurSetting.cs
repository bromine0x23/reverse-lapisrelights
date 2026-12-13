// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[Serializable]
[CreateAssetMenu]
public class RadialBlurSetting : PostEffectSetting<RadialBlurSetting>
{
	public enum QualityPreset
	{
		Low = 4,
		Medium = 8,
		High = 12,
		Custom = 13
	}
	[Tooltip("Blur strength.")]
	public InterpFloat Strength;
	[Tooltip("Sample count. Higher means better quality but slower processing.")]
	public InterpInt Samples;
	[Tooltip("Focus point.")]
	public InterpVector2 Center;
	[Tooltip("Quality preset. Higher means better quality but slower processing.")]
	public QualityPreset Quality;
	[Tooltip("Smoothness of the vignette effect.")]
	public InterpFloat Sharpness;
	[Tooltip("Amount of vignetting on screen.")]
	public InterpFloat Darkness;
	[Tooltip("Should the effect be applied like a vignette ?")]
	public InterpBool EnableVignette;
	public override string EffectName
	{
// RVA: 0x17C2DC0
		get
		{
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C3160
		get
		{
			return default(int);
		}
	}
// RVA: 0x17C2E08
	public override RadialBlurSetting Clone()
	{
		return null;
	}
// RVA: 0x17C2FA0
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
	}
// RVA: 0x17C3168
	public RadialBlurSetting()
	{
	}
}

}
