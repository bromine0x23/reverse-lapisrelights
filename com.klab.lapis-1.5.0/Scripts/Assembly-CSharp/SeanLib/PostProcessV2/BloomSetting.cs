// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[Serializable]
public class BloomSetting : EffectSetting<BloomSetting>
{
	// RVA: 0x1954EE4
	public static bool GlobleEnable = true;
	[SerializeField]
	[HideInInspector]
	[Tooltip("Filters out pixels under this level of brightness.")]
	public InterpFloat threshold;
	public InterpColor Tint;
	[SerializeField]
	[Tooltip("Makes transition between under/over-threshold gradual.")]
	public InterpFloat softKnee;
	[SerializeField]
	[Tooltip("Changes extent of veiling effects in a screen resolution-independent fashion.")]
	public InterpFloat radius;
	[SerializeField]
	[Tooltip("Blend factor of the result image.")]
	public InterpFloat intensity;
	[HideInInspector]
	[SerializeField]
	[Tooltip("Controls filter quality and buffer resolution.")]
	public InterpBool highQuality;
	[HideInInspector]
	[SerializeField]
	[Tooltip("Reduces flashing noise with an additional filter.")]
	public InterpBool antiFlicker;
	[HideInInspector]
	[Tooltip("Dirtiness texture to add smudges or dust to the lens.")]
	public Texture dirtTexture;
	[HideInInspector]
	[Tooltip("Amount of lens dirtiness.")]
	public InterpFloat dirtIntensity;
	public float thresholdGamma
	{
// RVA: 0x19548C0
		get
		{
			return 1f;
		}
// RVA: 0x19548A4
		set
		{
			threshold.value = value;
		}
	}
	public float thresholdLinear
	{
// RVA: 0x1953A04
		get
		{
			return Mathf.GammaToLinearSpace(1f);
		}
// RVA: 0x19548C8
		set
		{
			threshold.value = Mathf.LinearToGammaSpace(value);
		}
	}
	public override string EffectName
	{
// RVA: 0x1954950
		get
		{
			return "Bloom(Standard)";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x1954998
		get
		{
			return 2;
		}
	}
// RVA: 0x19549A0
	public override BloomSetting Clone()
	{
		var copy = base.Clone();
		copy.threshold = threshold.Clone<InterpFloat>();
		copy.Tint = Tint.Clone<InterpColor>();
		copy.softKnee = softKnee.Clone<InterpFloat>();
		copy.radius = radius.Clone<InterpFloat>();
		copy.intensity = intensity.Clone<InterpFloat>();
		copy.highQuality = highQuality.Clone<InterpBool>();
		copy.antiFlicker = antiFlicker.Clone<InterpBool>();
		copy.dirtIntensity = dirtIntensity.Clone<InterpFloat>();
		return copy;
	}
// RVA: 0x1954BCC
	internal override void Interp(BloomSetting from, BloomSetting to, float t)
	{
		base.Interp(from, to, t);
		threshold.Interp(from.threshold, to.threshold, t);
		Tint.Interp(from.Tint, to.Tint, t);
		softKnee.Interp(from.softKnee, to.softKnee, t);
		if (radius.Interp(from.radius, to.radius, t)) Changed = true;
		intensity.Interp(from.intensity, to.intensity, t);
		highQuality.Interp(from.highQuality, to.highQuality, t);
		antiFlicker.Interp(from.antiFlicker, to.antiFlicker, t);
		dirtIntensity.Interp(from.dirtIntensity, to.dirtIntensity, t);
	}
// RVA: 0x1954D5C
	public BloomSetting()
	{
		threshold = new InterpFloat(1f);
		Tint = new InterpColor(Color.white);
		softKnee = new InterpFloat(0.5f);
		radius = new InterpFloat(2f);
		intensity = new InterpFloat(0.7f);
		highQuality = new InterpBool(false);
		antiFlicker = new InterpBool(false);
		dirtIntensity = new InterpFloat(2.5f);
	}
}

}
