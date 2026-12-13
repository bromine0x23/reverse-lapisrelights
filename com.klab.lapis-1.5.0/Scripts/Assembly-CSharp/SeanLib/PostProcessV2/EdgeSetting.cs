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
public class EdgeSetting : PostEffectSetting<EdgeSetting>
{
	public EdgeMethod method;
	public InterpFloat Size;
	public InterpFloat SensitivityNormal;
	public InterpFloat SensitivityDepth;
	public InterpBool Stylize;
	public InterpFloat ErrorPeriod;
	public InterpFloat ErrorRange;
	public override string EffectName
	{
// RVA: 0x1955B30
		get
		{
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x1955EB0
		get
		{
			return default(int);
		}
	}
// RVA: 0x1955B78
	public override EdgeSetting Clone()
	{
		return null;
	}
// RVA: 0x1955CF4
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
	}
// RVA: 0x1955EB8
	public EdgeSetting()
	{
	}
}

}
