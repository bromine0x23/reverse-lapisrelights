// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体与闭包：ARM64 libil2cpp.so
// =============================================================================

using DG.Tweening.Core;
using UnityEngine;

namespace DG.Tweening
{
public static class DOTweenModuleSprite
{
	// RVA: 0x21E73A0
	public static Tweener DOColor(this SpriteRenderer target, Color endValue, float duration)
	{
		return DOTween.To(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E7500
	public static Tweener DOFade(this SpriteRenderer target, float endValue, float duration)
	{
		return DOTween.ToAlpha(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E7638
	public static Sequence DOGradientColor(this SpriteRenderer target, Gradient gradient, float duration)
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
	// RVA: 0x21E77F8
	public static Tweener DOBlendableColor(this SpriteRenderer target, Color endValue, float duration)
	{
		Color delta = endValue - target.color;
		Color previous = new Color(0f, 0f, 0f, 0f);
		return DOTween.To(() => previous, value =>
		{
		    Color change = value - previous;
		    previous = value;
		    target.color += change;
		}, delta, duration).Blendable().SetTarget(target);
	}
}

}
