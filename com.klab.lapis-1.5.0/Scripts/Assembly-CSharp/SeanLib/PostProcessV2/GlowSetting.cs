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
			return null;
		}
	}
	public override PiplineType Available
	{
// RVA: 0x19570DC
		get
		{
			return default(PiplineType);
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x19570E4
		get
		{
			return default(int);
		}
	}
// RVA: 0x19570EC
	public override GlowSetting Clone()
	{
		return null;
	}
// RVA: 0x19571C8
	internal override void Interp(GlowSetting from, GlowSetting to, float t)
	{
	}
// RVA: 0x1957294
	public GlowSetting()
	{
	}
}

}
