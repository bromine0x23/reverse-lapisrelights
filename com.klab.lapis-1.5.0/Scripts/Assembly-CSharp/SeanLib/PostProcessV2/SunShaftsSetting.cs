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
[BindEffectRender(typeof(SunShafts))]
public class SunShaftsSetting : PostEffectSetting<SunShaftsSetting>
{
	public InterpColor sunColor;
	public InterpColor sunThreshold;
	public InterpFloat maxRadius;
	public InterpFloat sunShaftBlurRadius;
	public InterpInt radialBlurIterations;
	public InterpFloat sunShaftIntensity;
	[SerializeField]
	public SceneReference Sun;
	public override string EffectName
	{
// RVA: 0x17C68F8
		get
		{
			return "SunShafts";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C6CC8
		get
		{
			return 1;
		}
	}
// RVA: 0x17C6940
	public override SunShaftsSetting Clone()
	{
		var copy = base.Clone();
		copy.sunColor = new InterpColor(sunColor.value);
		copy.sunThreshold = new InterpColor(sunThreshold.value);
		copy.maxRadius = new InterpFloat(maxRadius.value);
		copy.sunShaftBlurRadius = new InterpFloat(sunShaftBlurRadius.value);
		copy.radialBlurIterations = new InterpInt(radialBlurIterations.value);
		copy.sunShaftIntensity = new InterpFloat(sunShaftIntensity.value);
		copy.Sun = Sun.Clone();
		return copy;
	}
// RVA: 0x17C6B04
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
		base.Interp(from, to, t);
		var a = from as SunShaftsSetting;
		var b = to as SunShaftsSetting;
		sunColor.Interp(a.sunColor, b.sunColor, t);
		sunThreshold.Interp(a.sunThreshold, b.sunThreshold, t);
		maxRadius.Interp(a.maxRadius, b.maxRadius, t);
		sunShaftBlurRadius.Interp(a.sunShaftBlurRadius, b.sunShaftBlurRadius, t);
		radialBlurIterations.Interp(a.radialBlurIterations, b.radialBlurIterations, t);
		sunShaftIntensity.Interp(a.sunShaftIntensity, b.sunShaftIntensity, t);
		Sun = b.Sun;
	}
// RVA: 0x17C6CD0
	public SunShaftsSetting()
	{
		sunColor = new InterpColor(Color.white);
		sunThreshold = new InterpColor(new Color(0.87f, 0.74f, 0.65f));
		maxRadius = new InterpFloat(0.75f);
		sunShaftBlurRadius = new InterpFloat(2.5f);
		radialBlurIterations = new InterpInt(2);
		sunShaftIntensity = new InterpFloat(1.15f);
		Sun = new SceneReference();
	}
}

}
