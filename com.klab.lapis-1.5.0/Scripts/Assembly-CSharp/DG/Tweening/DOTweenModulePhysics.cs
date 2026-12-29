// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体与闭包：ARM64 libil2cpp.so
// =============================================================================

using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins;
using UnityEngine;

namespace DG.Tweening
{
public static class DOTweenModulePhysics
{
	// RVA: 0x21E4F0C
	public static Tweener DOMove(this Rigidbody target, Vector3 endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.position, target.MovePosition, endValue, duration).SetOptions(snapping).SetTarget(target);
	}
	// RVA: 0x21E5078
	public static Tweener DOMoveX(this Rigidbody target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.position, target.MovePosition, new Vector3(endValue, 0f, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetTarget(target);
	}
	// RVA: 0x21E5200
	public static Tweener DOMoveY(this Rigidbody target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.position, target.MovePosition, new Vector3(0f, endValue, 0f), duration).SetOptions(AxisConstraint.Y, snapping).SetTarget(target);
	}
	// RVA: 0x21E5388
	public static Tweener DOMoveZ(this Rigidbody target, float endValue, float duration, bool snapping = false)
	{
		return DOTween.To(() => target.position, target.MovePosition, new Vector3(0f, 0f, endValue), duration).SetOptions(AxisConstraint.Z, snapping).SetTarget(target);
	}
	// RVA: 0x21E5510
	public static Tweener DORotate(this Rigidbody target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast)
	{
		var tween = DOTween.To(() => target.rotation, target.MoveRotation, endValue, duration).SetTarget(target);
		tween.plugOptions.rotateMode = mode;
		return tween;
	}
	// RVA: 0x21E5684
	public static Tweener DOLookAt(this Rigidbody target, Vector3 towards, float duration, AxisConstraint axisConstraint = AxisConstraint.None, Vector3? up = default)
	{
		var tween = DOTween.To(() => target.rotation, target.MoveRotation, towards, duration)
		    .SetTarget(target).SetSpecialStartupMode(SpecialStartupMode.SetLookAt);
		tween.plugOptions.axisConstraint = axisConstraint;
		tween.plugOptions.up = up ?? Vector3.up;
		return tween;
	}
	// RVA: 0x21E5870
	public static Sequence DOJump(this Rigidbody target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
	{
		if (numJumps < 1) numJumps = 1;
		float startPosY = 0f;
		bool offsetYSet = false;
		float offsetY = -1f;
		Sequence sequence = DOTween.Sequence();
		Tween yTween = DOTween.To(() => target.position, target.MovePosition,
		    new Vector3(0f, jumpPower, 0f), duration / (numJumps * 2))
		    .SetOptions(AxisConstraint.Y, snapping).SetEase(Ease.OutQuad).SetRelative()
		    .SetLoops(numJumps * 2, LoopType.Yoyo).OnStart(() => startPosY = target.position.y);
		sequence.Append(DOTween.To(() => target.position, target.MovePosition, new Vector3(endValue.x, 0f, 0f), duration)
		    .SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear));
		sequence.Join(DOTween.To(() => target.position, target.MovePosition, new Vector3(0f, 0f, endValue.z), duration)
		    .SetOptions(AxisConstraint.Z, snapping).SetEase(Ease.Linear));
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
	// RVA: 0x21E5CEC
	public static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, Color? gizmoColor = default)
	{
		if (resolution < 1) resolution = 1;
		var tween = DOTween.To(PathPlugin.Get(), () => target.position, target.MovePosition,
		    new Path(pathType, path, resolution, gizmoColor), duration).SetTarget(target).SetUpdate(UpdateType.Fixed);
		tween.plugOptions.isRigidbody = true;
		tween.plugOptions.mode = pathMode;
		return tween;
	}
	// RVA: 0x21E5EE0
	public static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Vector3[] path, float duration, PathType pathType = PathType.Linear, PathMode pathMode = PathMode.Full3D, int resolution = 10, Color? gizmoColor = default)
	{
		if (resolution < 1) resolution = 1;
		Transform transform = target.transform;
		var tween = DOTween.To(PathPlugin.Get(), () => transform.localPosition,
		    v => target.MovePosition(transform.parent == null ? v : transform.parent.TransformPoint(v)),
		    new Path(pathType, path, resolution, gizmoColor), duration).SetTarget(target).SetUpdate(UpdateType.Fixed);
		tween.plugOptions.isRigidbody = true;
		tween.plugOptions.mode = pathMode;
		tween.plugOptions.useLocalPosition = true;
		return tween;
	}
	// RVA: 0x21E60E8
	internal static TweenerCore<Vector3, Path, PathOptions> DOPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
	{
		var tween = DOTween.To(PathPlugin.Get(), () => target.position, target.MovePosition,
		    path, duration).SetTarget(target);
		tween.plugOptions.isRigidbody = true;
		tween.plugOptions.mode = pathMode;
		return tween;
	}
	// RVA: 0x21E6268
	internal static TweenerCore<Vector3, Path, PathOptions> DOLocalPath(this Rigidbody target, Path path, float duration, PathMode pathMode = PathMode.Full3D)
	{
		Transform transform = target.transform;
		var tween = DOTween.To(PathPlugin.Get(), () => transform.localPosition,
		    v => target.MovePosition(transform.parent == null ? v : transform.parent.TransformPoint(v)),
		    path, duration).SetTarget(target);
		tween.plugOptions.isRigidbody = true;
		tween.plugOptions.mode = pathMode;
		tween.plugOptions.useLocalPosition = true;
		return tween;
	}
}

}
