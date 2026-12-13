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
public class KuwaharaSetting : PostEffectSetting<KuwaharaSetting>
{
	[Tooltip("Larger radius will give a more abstract look but will lower performances.")]
	public InterpInt Radius;
	public override string EffectName
	{
// RVA: 0x17C1F38
		get
		{
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C2130
		get
		{
			return default(int);
		}
	}
// RVA: 0x17C1F80
	public override KuwaharaSetting Clone()
	{
		return null;
	}
// RVA: 0x17C201C
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
	}
// RVA: 0x17C2138
	public KuwaharaSetting()
	{
	}
}

}
