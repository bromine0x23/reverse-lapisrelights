// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体：ARM64 libil2cpp.so
// =============================================================================

using System;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[Serializable]
[CreateAssetMenu]
[BindEffectRender(typeof(RadialBlur))]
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
			return "RadialBlur";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C3160
		get
		{
			return 0;
		}
	}
// RVA: 0x17C2E08
	public override RadialBlurSetting Clone()
	{
		var copy = base.Clone();
		copy.Strength = new InterpFloat(Strength.value);
		copy.Samples = new InterpInt(Samples.value);
		copy.Center = new InterpVector2(Center.value);
		copy.Quality = Quality;
		copy.Sharpness = new InterpFloat(Sharpness.value);
		copy.Darkness = new InterpFloat(Darkness.value);
		copy.EnableVignette = new InterpBool(EnableVignette.value);
		return copy;
	}
// RVA: 0x17C2FA0
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
		base.Interp(from, to, t);
		var a = from as RadialBlurSetting;
		var b = to as RadialBlurSetting;
		Strength.Interp(a.Strength, b.Strength, t);
		Samples.Interp(a.Samples, b.Samples, t);
		Center.Interp(a.Center, b.Center, t);
		Quality = b.Quality;
		Sharpness.Interp(a.Sharpness, b.Sharpness, t);
		Darkness.Interp(a.Darkness, b.Darkness, t);
		EnableVignette.Interp(a.EnableVignette, b.EnableVignette, t);
	}
// RVA: 0x17C3168
	public RadialBlurSetting()
	{
		Strength = new InterpFloat(0.1f);
		Samples = new InterpInt(10);
		Center = new InterpVector2(new Vector2(0.5f, 0.5f));
		Quality = QualityPreset.Medium;
		Sharpness = new InterpFloat(40f);
		Darkness = new InterpFloat(35f);
		EnableVignette = new InterpBool(true);
	}
}

}
