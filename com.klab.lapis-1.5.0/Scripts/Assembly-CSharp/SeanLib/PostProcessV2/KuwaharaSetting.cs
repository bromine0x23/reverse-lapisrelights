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
[BindEffectRender(typeof(Kuwahara))]
public class KuwaharaSetting : PostEffectSetting<KuwaharaSetting>
{
	[Tooltip("Larger radius will give a more abstract look but will lower performances.")]
	public InterpInt Radius;
	public override string EffectName
	{
// RVA: 0x17C1F38
		get
		{
			return "Kuwahara";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x17C2130
		get
		{
			return 0;
		}
	}
// RVA: 0x17C1F80
	public override KuwaharaSetting Clone()
	{
		var copy = base.Clone();
		copy.Radius = new InterpInt(Radius.value);
		return copy;
	}
// RVA: 0x17C201C
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
		base.Interp(from, to, t);
		var a = from as KuwaharaSetting;
		var b = to as KuwaharaSetting;
		Radius.Interp(a.Radius, b.Radius, t);
	}
// RVA: 0x17C2138
	public KuwaharaSetting()
	{
		Radius = new InterpInt(3);
	}
}

}
