// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using System.Runtime.InteropServices;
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
			return default(Vector2);
		}
	}
// RVA: 0x21E7B0C
	public static Tweener DOFade(this CanvasGroup target, float endValue, float duration)
	{
		return DOTween.To(() => target.alpha, a => target.alpha = a, endValue, duration).SetTarget(target);
	}
// RVA: 0x21E7C44
	public static Tweener DOColor(this Graphic target, Color endValue, float duration)
	{
		return DOTween.To(() => target.color, c => target.color = c, endValue, duration).SetTarget(target);
	}
// RVA: 0x21E7DA4
	public static Tweener DOFade(this Graphic target, float endValue, float duration)
	{
		return DOTween.ToAlpha(() => target.color, c => target.color = c, endValue, duration).SetTarget(target);
	}
// RVA: 0x21E7EDC
	public static Tweener DOColor(this Image target, Color endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E803C
	public static Tweener DOFade(this Image target, float endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E8174
	public static Tweener DOFillAmount(this Image target, float endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E82D0
	public static Sequence DOGradientColor(this Image target, Gradient gradient, float duration)
	{
		return null;
	}
// RVA: 0x21E8498
	public static Tweener DOFlexibleSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E85F0
	public static Tweener DOMinSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E8748
	public static Tweener DOPreferredSize(this LayoutElement target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E88A0
	public static Tweener DOColor(this Outline target, Color endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E8A00
	public static Tweener DOFade(this Outline target, float endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E8B38
	public static Tweener DOScale(this Outline target, Vector2 endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E8C80
	public static Tweener DOAnchorPos(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E8DD8
	public static Tweener DOAnchorPosX(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E8F48
	public static Tweener DOAnchorPosY(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E90B8
	public static Tweener DOAnchorPos3D(this RectTransform target, Vector3 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E9218
	public static Tweener DOAnchorPos3DX(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E9394
	public static Tweener DOAnchorPos3DY(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E9510
	public static Tweener DOAnchorPos3DZ(this RectTransform target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E968C
	public static Tweener DOAnchorMax(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E97E4
	public static Tweener DOAnchorMin(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E993C
	public static Tweener DOPivot(this RectTransform target, Vector2 endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E9A84
	public static Tweener DOPivotX(this RectTransform target, float endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E9BE8
	public static Tweener DOPivotY(this RectTransform target, float endValue, float duration)
	{
		return null;
	}
// RVA: 0x21E9D4C
	public static Tweener DOSizeDelta(this RectTransform target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21E9EA4
	public static Tweener DOPunchAnchorPos(this RectTransform target, Vector2 punch, float duration, int vibrato = 10, float elasticity = 1f, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21EA05C
	public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, float strength = 100f, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
	{
		return null;
	}
// RVA: 0x21EA1E4
	public static Tweener DOShakeAnchorPos(this RectTransform target, float duration, Vector2 strength, int vibrato = 10, float randomness = 90f, bool snapping = false, bool fadeOut = true)
	{
		return null;
	}
// RVA: 0x21EA3B8
	public static Sequence DOJumpAnchorPos(this RectTransform target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21EA73C
	public static Tweener DONormalizedPos(this ScrollRect target, Vector2 endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21EA894
	public static Tweener DOHorizontalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21EA9DC
	public static Tweener DOVerticalNormalizedPos(this ScrollRect target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21EAB24
	public static Tweener DOValue(this Slider target, float endValue, float duration, bool snapping = false)
	{
		return null;
	}
// RVA: 0x21EAC6C
	public static Tweener DOColor(this Text target, Color endValue, float duration)
	{
		return null;
	}
// RVA: 0x21EADCC
	public static Tweener DOFade(this Text target, float endValue, float duration)
	{
		return null;
	}
// RVA: 0x21EAF04
	public static Tweener DOText(this Text target, string endValue, float duration, bool richTextEnabled = true, ScrambleMode scrambleMode = ScrambleMode.None, string scrambleChars = default)
	{
		return null;
	}
// RVA: 0x21EB06C
	public static Tweener DOBlendableColor(this Graphic target, Color endValue, float duration)
	{
		return null;
	}
// RVA: 0x21EB260
	public static Tweener DOBlendableColor(this Image target, Color endValue, float duration)
	{
		return null;
	}
// RVA: 0x21EB454
	public static Tweener DOBlendableColor(this Text target, Color endValue, float duration)
	{
		return null;
	}
}

}
