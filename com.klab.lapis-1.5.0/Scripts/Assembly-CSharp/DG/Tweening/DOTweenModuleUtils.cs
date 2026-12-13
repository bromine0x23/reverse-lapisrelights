// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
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
		}
// RVA: 0x21ED374
		public static bool HasRigidbody2D(Component target)
		{
			return default(bool);
		}
// RVA: 0x21ED404
		public static bool HasRigidbody(Component target)
		{
			return default(bool);
		}
// RVA: 0x21ED494
		public static TweenerCore<Vector3, Path, PathOptions> CreateDOTweenPathTween(MonoBehaviour target, bool tweenRigidbody, bool isLocal, Path path, float duration, PathMode pathMode)
		{
			return null;
		}
	}
	private static bool _initialized;
// RVA: 0x21ED1C8
	public static void Init()
	{
	}
}

}
