// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体与闭包：ARM64 libil2cpp.so
// =============================================================================

using DG.Tweening.Core;
using UnityEngine;

namespace DG.Tweening
{
public static class DOTweenModuleUnityVersion
{
	// RVA: 0x21ECA38
	public static Sequence DOGradientColor(this Material target, Gradient gradient, float duration)
	{
		Sequence sequence = DOTween.Sequence();
		GradientColorKey[] keys = gradient.colorKeys;
		for (int i = 0; i < keys.Length; ++i)
		{
		    GradientColorKey key = keys[i];
		    if (i == 0 && key.time <= 0f)
		    {
		        target.color = key.color;
		        continue;
		    }
		    float segment = i == keys.Length - 1 ? duration - sequence.Duration(false)
		        : (i == 0 ? key.time : key.time - keys[i - 1].time) * duration;
		    sequence.Append(target.DOColor(key.color, segment).SetEase(Ease.Linear));
		}
		return sequence;
	}
	// RVA: 0x21ECBFC
	public static Sequence DOGradientColor(this Material target, Gradient gradient, string property, float duration)
	{
		Sequence sequence = DOTween.Sequence();
		GradientColorKey[] keys = gradient.colorKeys;
		for (int i = 0; i < keys.Length; ++i)
		{
		    GradientColorKey key = keys[i];
		    if (i == 0 && key.time <= 0f)
		    {
		        target.color = key.color;
		        continue;
		    }
		    float segment = i == keys.Length - 1 ? duration - sequence.Duration(false)
		        : (i == 0 ? key.time : key.time - keys[i - 1].time) * duration;
		    sequence.Append(target.DOColor(key.color, property, segment).SetEase(Ease.Linear));
		}
		return sequence;
	}
	// RVA: 0x21ECDD0
	public static CustomYieldInstruction WaitForCompletion(this Tween t, bool returnCustomYieldInstruction)
	{
		if (t.active) return new DOTweenCYInstruction.WaitForCompletion(t);
		if (Debugger.logPriority > 0) Debugger.LogInvalidTween(t);
		return null;
	}
	// RVA: 0x21ECE74
	public static CustomYieldInstruction WaitForRewind(this Tween t, bool returnCustomYieldInstruction)
	{
		if (t.active) return new DOTweenCYInstruction.WaitForRewind(t);
		if (Debugger.logPriority > 0) Debugger.LogInvalidTween(t);
		return null;
	}
	// RVA: 0x21ECF18
	public static CustomYieldInstruction WaitForKill(this Tween t, bool returnCustomYieldInstruction)
	{
		if (t.active) return new DOTweenCYInstruction.WaitForKill(t);
		if (Debugger.logPriority > 0) Debugger.LogInvalidTween(t);
		return null;
	}
	// RVA: 0x21ECFBC
	public static CustomYieldInstruction WaitForElapsedLoops(this Tween t, int elapsedLoops, bool returnCustomYieldInstruction)
	{
		if (t.active) return new DOTweenCYInstruction.WaitForElapsedLoops(t, elapsedLoops);
		if (Debugger.logPriority > 0) Debugger.LogInvalidTween(t);
		return null;
	}
	// RVA: 0x21ED070
	public static CustomYieldInstruction WaitForPosition(this Tween t, float position, bool returnCustomYieldInstruction)
	{
		if (t.active) return new DOTweenCYInstruction.WaitForPosition(t, position);
		if (Debugger.logPriority > 0) Debugger.LogInvalidTween(t);
		return null;
	}
	// RVA: 0x21ED124
	public static CustomYieldInstruction WaitForStart(this Tween t, bool returnCustomYieldInstruction)
	{
		if (t.active) return new DOTweenCYInstruction.WaitForStart(t);
		if (Debugger.logPriority > 0) Debugger.LogInvalidTween(t);
		return null;
	}
}

}
