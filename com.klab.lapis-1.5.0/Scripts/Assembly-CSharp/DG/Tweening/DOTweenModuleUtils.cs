// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；方法体与闭包：ARM64 libil2cpp.so
// =============================================================================

using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening
{
public static class DOTweenModuleUtils
{
	public static class Physics
	{
		// RVA: 0x21ED26C
		public static void SetOrientationOnPath(PathOptions options, Tween t, Quaternion newRot, Transform trans)
		{
			if (options.isRigidbody) ((Rigidbody)t.target).rotation = newRot;
			else trans.rotation = newRot;
		}
		// RVA: 0x21ED374
		public static bool HasRigidbody2D(Component target)
		{
			return target.GetComponent<Rigidbody2D>() != null;
		}
		// RVA: 0x21ED404
		public static bool HasRigidbody(Component target)
		{
			return target.GetComponent<Rigidbody>() != null;
		}
		// RVA: 0x21ED494
		public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(MonoBehaviour target, bool tweenRigidbody, bool isLocal, Path path, float duration, PathMode pathMode)
		{
			Rigidbody body = tweenRigidbody ? target.GetComponent<Rigidbody>() : null;
			if (body != null)
			    return isLocal ? body.DOLocalPath(path, duration, pathMode) : body.DOPath(path, duration, pathMode);
			return isLocal ? target.transform.DOLocalPath(path, duration, pathMode)
			    : target.transform.DOPath(path, duration, pathMode);
		}
	}
	private static bool _initialized;
	// RVA: 0x21ED1C8
	public static void Init()
	{
		if (_initialized) return;
		_initialized = true;
		DOTweenExternalCommand.SetOrientationOnPath += Physics.SetOrientationOnPath;
	}
}

}
