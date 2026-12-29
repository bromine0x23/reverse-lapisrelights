// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体与闭包：ARM64 libil2cpp.so
// =============================================================================

using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using UnityEngine;
using UnityEngine.UI;

namespace DG.Tweening
{
public static class DOTweenModuleUI
{
	public static class Utils
	{
		// RVA: 0x21EC78C
		public static Vector2 SwitchToRectTransform(RectTransform from, RectTransform to)
		{
			Vector2 fromOffset = new Vector2(from.rect.width * 0.5f + from.rect.xMin,
			    from.rect.height * 0.5f + from.rect.yMin);
			Vector2 screen = RectTransformUtility.WorldToScreenPoint(null, from.position) + fromOffset;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(to, screen, null, out Vector2 local);
			Vector2 toOffset = new Vector2(to.rect.width * 0.5f + to.rect.xMin,
			    to.rect.height * 0.5f + to.rect.yMin);
			return to.anchoredPosition + local - toOffset;
		}
	}
	// RVA: 0x21E7B0C
	public static Tweener DOFade(this CanvasGroup target, float endValue, float duration)
	{
		return DOTween.To(() => target.alpha, v => target.alpha = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E7C44
	public static Tweener DOColor(this Graphic target, Color endValue, float duration)
	{
		return DOTween.To(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E7DA4
	public static Tweener DOFade(this Graphic target, float endValue, float duration)
	{
		return DOTween.ToAlpha(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E7EDC
	public static Tweener DOColor(this Image target, Color endValue, float duration)
	{
		return DOTween.To(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E803C
	public static Tweener DOFade(this Image target, float endValue, float duration)
	{
		return DOTween.ToAlpha(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E8174
	public static Tweener DOFillAmount(this Image target, float endValue, float duration)
	{
		if (endValue < 0f) endValue = 0f;
		else if (endValue > 1f) endValue = 1f;
		return DOTween.To(() => target.fillAmount, v => target.fillAmount = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E82D0
	public static Sequence DOGradientColor(this Image target, Gradient gradient, float duration)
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
	// RVA: 0x21E8498
	public static Tweener DOFlexibleSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => new Vector2(target.flexibleWidth, target.flexibleHeight), v =>
		{
		    target.flexibleWidth = v.x;
		    target.flexibleHeight = v.y;
		}, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E85F0
	public static Tweener DOMinSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => new Vector2(target.minWidth, target.minHeight), v =>
		{
		    target.minWidth = v.x;
		    target.minHeight = v.y;
		}, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E8748
	public static Tweener DOPreferredSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => new Vector2(target.preferredWidth, target.preferredHeight), v =>
		{
		    target.preferredWidth = v.x;
		    target.preferredHeight = v.y;
		}, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E88A0
	public static Tweener DOColor(this Outline target, Color endValue, float duration)
	{
		return DOTween.To(() => target.effectColor, v => target.effectColor = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E8A00
	public static Tweener DOFade(this Outline target, float endValue, float duration)
	{
		return DOTween.ToAlpha(() => target.effectColor, v => target.effectColor = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E8B38
	public static Tweener DOScale(this Outline target, Vector2 endValue, float duration)
	{
		return DOTween.To(() => target.effectDistance, v => target.effectDistance = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E8C80
	public static Tweener DOAnchorPos(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchoredPosition, v => target.anchoredPosition = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E8DD8
	public static Tweener DOAnchorPosX(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchoredPosition, v => target.anchoredPosition = v, new Vector2(endValue, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetTarget(target);
	}
	// RVA: 0x21E8F48
	public static Tweener DOAnchorPosY(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchoredPosition, v => target.anchoredPosition = v, new Vector2(0f, endValue), duration).SetOptions(AxisConstraint.Y, snapping).SetTarget(target);
	}
	// RVA: 0x21E90B8
	public static Tweener DOAnchorPos3D(this RectTransform target, Vector3 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchoredPosition3D, v => target.anchoredPosition3D = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E9218
	public static Tweener DOAnchorPos3DX(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchoredPosition3D, v => target.anchoredPosition3D = v, new Vector3(endValue, 0f, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetTarget(target);
	}
	// RVA: 0x21E9394
	public static Tweener DOAnchorPos3DY(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchoredPosition3D, v => target.anchoredPosition3D = v, new Vector3(0f, endValue, 0f), duration).SetOptions(AxisConstraint.Y, snapping).SetTarget(target);
	}
	// RVA: 0x21E9510
	public static Tweener DOAnchorPos3DZ(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchoredPosition3D, v => target.anchoredPosition3D = v, new Vector3(0f, 0f, endValue), duration).SetOptions(AxisConstraint.Z, snapping).SetTarget(target);
	}
	// RVA: 0x21E968C
	public static Tweener DOAnchorMax(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchorMax, v => target.anchorMax = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E97E4
	public static Tweener DOAnchorMin(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.anchorMin, v => target.anchorMin = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E993C
	public static Tweener DOPivot(this RectTransform target, Vector2 endValue, float duration)
	{
		return DOTween.To(() => target.pivot, v => target.pivot = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E9A84
	public static Tweener DOPivotX(this RectTransform target, float endValue, float duration)
	{
		return DOTween.To(() => target.pivot, v => target.pivot = v, new Vector2(endValue, 0f), duration).SetOptions(AxisConstraint.X).SetTarget(target);
	}
	// RVA: 0x21E9BE8
	public static Tweener DOPivotY(this RectTransform target, float endValue, float duration)
	{
		return DOTween.To(() => target.pivot, v => target.pivot = v, new Vector2(0f, endValue), duration).SetOptions(AxisConstraint.Y).SetTarget(target);
	}
	// RVA: 0x21E9D4C
	public static Tweener DOSizeDelta(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.sizeDelta, v => target.sizeDelta = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E9EA4
	public static Tweener DOPunchAnchorPos(this RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
	{
		return DOTween.Punch(() => target.anchoredPosition, v => target.anchoredPosition = v,
		    punch, duration, vibrato, elasticity).SetTarget(target).SetOptions(snapping);
	}
	// RVA: 0x21EA05C
	public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
	{
		return DOTween.Shake(() => target.anchoredPosition, v => target.anchoredPosition = v,
		    duration, strength, vibrato, randomness, true, fadeOut)
		    .SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake).SetOptions(snapping);
	}
	// RVA: 0x21EA1E4
	public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
	{
		return DOTween.Shake(() => target.anchoredPosition, v => target.anchoredPosition = v,
		    duration, strength, vibrato, randomness, fadeOut)
		    .SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetShake).SetOptions(snapping);
	}
	// RVA: 0x21EA3B8
	public static Sequence DOJumpAnchorPos(this RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
	{
		if (numJumps < 1) numJumps = 1;
		float startPosY = 0f;
		bool offsetYSet = false;
		float offsetY = -1f;
		Sequence sequence = DOTween.Sequence();
		Tween yTween = DOTween.To(() => target.anchoredPosition, v => target.anchoredPosition = v,
		    new Vector2(0f, jumpPower), duration / (numJumps * 2))
		    .SetOptions(AxisConstraint.Y, snapping).SetEase(Ease.OutQuad).SetRelative()
		    .SetLoops(numJumps * 2, LoopType.Yoyo).OnStart(() => startPosY = target.anchoredPosition.y);
		sequence.Append(DOTween.To(() => target.anchoredPosition, v => target.anchoredPosition = v, new Vector2(endValue.x, 0f), duration)
		    .SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear));
		sequence.Join(yTween).SetTarget(target).SetEase(DOTween.defaultEaseType);
		sequence.OnUpdate(() =>
		{
		    if (!offsetYSet)
		    {
		        offsetYSet = true;
		        offsetY = sequence.isRelative ? endValue.y : endValue.y - startPosY;
		    }
		    Vector2 pos = target.anchoredPosition;
		    pos.y += DOVirtual.EasedValue(0f, offsetY, sequence.ElapsedDirectionalPercentage(), Ease.OutQuad);
		    target.anchoredPosition = pos;
		});
		return sequence;
	}
	// RVA: 0x21EA73C
	public static Tweener DONormalizedPos(this ScrollRect target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => new Vector2(target.horizontalNormalizedPosition, target.verticalNormalizedPosition), v =>
		{
		    target.horizontalNormalizedPosition = v.x;
		    target.verticalNormalizedPosition = v.y;
		}, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21EA894
	public static Tweener DOHorizontalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.horizontalNormalizedPosition, v => target.horizontalNormalizedPosition = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21EA9DC
	public static Tweener DOVerticalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.verticalNormalizedPosition, v => target.verticalNormalizedPosition = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21EAB24
	public static Tweener DOValue(this Slider target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.value, v => target.value = v, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21EAC6C
	public static Tweener DOColor(this Text target, Color endValue, float duration)
	{
		return DOTween.To(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21EADCC
	public static Tweener DOFade(this Text target, float endValue, float duration)
	{
		return DOTween.ToAlpha(() => target.color, v => target.color = v, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21EAF04
	public static Tweener DOText(this Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = default)
	{
		return DOTween.To(() => target.text, v => target.text = v, endValue, duration).SetOptions(richTextEnabled, scrambleMode, scrambleChars).SetTarget(target);
	}
	// RVA: 0x21EB06C
	public static Tweener DOBlendableColor(this Graphic target, Color endValue, float duration)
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
	// RVA: 0x21EB260
	public static Tweener DOBlendableColor(this Image target, Color endValue, float duration)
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
	// RVA: 0x21EB454
	public static Tweener DOBlendableColor(this Text target, Color endValue, float duration)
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
