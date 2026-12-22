// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
[Serializable]
public class GlowSetting : EffectSetting<GlowSetting>
{
	public enum GlowType
	{
		simple,
		fastgaussian
	}
	public GlowType glowType;
	[SerializeField]
	public InterpFloat radius;
	[SerializeField]
	[Tooltip("Blend factor of the result image.")]
	public InterpFloat intensity;
	public override string EffectName
	{
// RVA: 0x1957094
		get
		{
			return "Glow";
		}
	}
	public override PiplineType Available
	{
// RVA: 0x19570DC
		get
		{
			return PiplineType.MRT;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x19570E4
		get
		{
			return 2;
		}
	}
// RVA: 0x19570EC
	public override GlowSetting Clone()
	{
		var copy = base.Clone();
		copy.radius = radius.Clone<InterpFloat>();
		copy.intensity = intensity.Clone<InterpFloat>();
		return copy;
	}
// RVA: 0x19571C8
	internal override void Interp(GlowSetting from, GlowSetting to, float t)
	{
		base.Interp(from, to, t);
		glowType = to.glowType;
		radius.Interp(from.radius, to.radius, t);
		intensity.Interp(from.intensity, to.intensity, t);
	}
// RVA: 0x1957294
	public GlowSetting()
	{
		radius = new InterpFloat(2f);
		intensity = new InterpFloat(0.7f);
	}
}

}
