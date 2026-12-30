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
[BindEffectRender(typeof(Edge))]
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
			return "Edge";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x1955EB0
		get
		{
			return 2;
		}
	}
// RVA: 0x1955B78
	public override EdgeSetting Clone()
	{
		var copy = base.Clone();
		copy.Size = new InterpFloat(Size.value);
		copy.SensitivityNormal = new InterpFloat(SensitivityNormal.value);
		copy.SensitivityDepth = new InterpFloat(SensitivityDepth.value);
		copy.ErrorPeriod = new InterpFloat(ErrorPeriod.value);
		copy.Stylize = new InterpBool(Stylize.value);
		copy.ErrorRange = new InterpFloat(ErrorRange.value);
		return copy;
	}
// RVA: 0x1955CF4
	internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
		base.Interp(from, to, t);
		var a = from as EdgeSetting;
		var b = to as EdgeSetting;
		method = b.method;
		Size.Interp(a.Size, b.Size, t);
		SensitivityNormal.Interp(a.SensitivityNormal, b.SensitivityNormal, t);
		SensitivityDepth.Interp(a.SensitivityDepth, b.SensitivityDepth, t);
		ErrorPeriod.Interp(a.ErrorPeriod, b.ErrorPeriod, t);
		if (Stylize.Interp(a.Stylize, b.Stylize, t)) changed = true;
		ErrorRange.Interp(a.ErrorRange, b.ErrorRange, t);
	}
// RVA: 0x1955EB8
	public EdgeSetting()
	{
		Size = new InterpFloat(1f);
		SensitivityNormal = new InterpFloat(0.3f);
		SensitivityDepth = new InterpFloat(1.5f);
		Stylize = new InterpBool();
		ErrorPeriod = new InterpFloat(30f);
		ErrorRange = new InterpFloat(0.001f);
	}
}

}
