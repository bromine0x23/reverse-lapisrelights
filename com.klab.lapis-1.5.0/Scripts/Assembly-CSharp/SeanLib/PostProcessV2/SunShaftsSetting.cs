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
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C6CC8
		get
		{
			return default(int);
		}
	}
// RVA: 0x17C6940
	public override SunShaftsSetting Clone()
	{
		return null;
	}
// RVA: 0x17C6B04
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
	}
// RVA: 0x17C6CD0
	public SunShaftsSetting()
	{
	}
}

}
