// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

// RVA: 0x1954EE4  compiler-generated
namespace SeanLib.PostProcessV2
{
[Serializable]
public class BloomSetting : EffectSetting<BloomSetting>
{
	public static bool GlobleEnable;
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
			return default(float);
		}
// RVA: 0x19548A4
		set
		{
		}
	}
	public float thresholdLinear
	{
// RVA: 0x1953A04
		get
		{
			return default(float);
		}
// RVA: 0x19548C8
		set
		{
		}
	}
	public override string EffectName
	{
// RVA: 0x1954950
		get
		{
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x1954998
		get
		{
			return default(int);
		}
	}
// RVA: 0x19549A0
	public override BloomSetting Clone()
	{
		return null;
	}
// RVA: 0x1954BCC
	internal override void Interp(BloomSetting from, BloomSetting to, float t)
	{
	}
// RVA: 0x1954D5C
	public BloomSetting()
	{
	}
}

}
