// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体与闭包：ARM64 libil2cpp.so
// =============================================================================

using UnityEngine;

namespace DG.Tweening
{
public static class DOTweenModulePhysics2D
{
	// RVA: 0x21E685C
	public static Tweener DOMove(this Rigidbody2D target, Vector2 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.position, target.MovePosition, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E69C0
	public static Tweener DOMoveX(this Rigidbody2D target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.position, target.MovePosition, new Vector2(endValue, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetTarget(target);
	}
	// RVA: 0x21E6B34
	public static Tweener DOMoveY(this Rigidbody2D target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.position, target.MovePosition, new Vector2(0f, endValue), duration).SetOptions(AxisConstraint.Y, snapping).SetTarget(target);
	}
	// RVA: 0x21E6CA8
	public static Tweener DORotate(this Rigidbody2D target, float endValue, float duration)
	{
		return DOTween.To(() => target.rotation, target.MoveRotation, endValue, duration).SetTarget(target);
	}
	// RVA: 0x21E6DE4
	public static Sequence DOJump(this Rigidbody2D target, Vector2 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
	{
		if (numJumps < 1) numJumps = 1;
		float startPosY = 0f;
		bool offsetYSet = false;
		float offsetY = -1f;
		Sequence sequence = DOTween.Sequence();
		Tween yTween = DOTween.To(() => target.position, v => target.position = v,
		    new Vector2(0f, jumpPower), duration / (numJumps * 2))
		    .SetOptions(AxisConstraint.Y, snapping).SetEase(Ease.OutQuad).SetRelative()
		    .SetLoops(numJumps * 2, LoopType.Yoyo).OnStart(() => startPosY = target.position.y);
		sequence.Append(DOTween.To(() => target.position, v => target.position = v, new Vector2(endValue.x, 0f), duration)
		    .SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear));
		sequence.Join(yTween).SetTarget(target).SetEase(DOTween.defaultEaseType);
		yTween.OnUpdate(() =>
		{
		    if (!offsetYSet)
		    {
		        offsetYSet = true;
		        offsetY = sequence.isRelative ? endValue.y : endValue.y - startPosY;
		    }
		    Vector3 pos = target.position;
		    pos.y += DOVirtual.EasedValue(0f, offsetY, yTween.ElapsedPercentage(true), Ease.OutQuad);
		    target.MovePosition(pos);
		});
		return sequence;
	}
}

}
