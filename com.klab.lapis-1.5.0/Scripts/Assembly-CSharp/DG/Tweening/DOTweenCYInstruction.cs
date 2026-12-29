// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  签名：Cpp2IL；等待条件：ARM64 libil2cpp.so 0x21E4278–0x21E4538
// =============================================================================

using UnityEngine;

namespace DG.Tweening
{
public static class DOTweenCYInstruction
{
	public class WaitForCompletion : CustomYieldInstruction
	{
		private readonly Tween t;
		public override bool keepWaiting
		{
// RVA: 0x21E4278
			get
			{
				return t.active && !t.IsComplete();
			}
		}
// RVA: 0x21E42AC
		public WaitForCompletion(Tween tween)
		{
			t = tween;
		}
	}
	public class WaitForRewind : CustomYieldInstruction
	{
		private readonly Tween t;
		public override bool keepWaiting
		{
// RVA: 0x21E4448
			get
			{
				return t.active && (!t.playedOnce || t.position * (t.CompletedLoops() + 1) > 0f);
			}
		}
// RVA: 0x21E44AC
		public WaitForRewind(Tween tween)
		{
			t = tween;
		}
	}
	public class WaitForKill : CustomYieldInstruction
	{
		private readonly Tween t;
		public override bool keepWaiting
		{
// RVA: 0x21E4360
			get
			{
				return t.active;
			}
		}
// RVA: 0x21E437C
		public WaitForKill(Tween tween)
		{
			t = tween;
		}
	}
	public class WaitForElapsedLoops : CustomYieldInstruction
	{
		private readonly Tween t;
		private readonly int elapsedLoops;
		public override bool keepWaiting
		{
// RVA: 0x21E42D8
			get
			{
				return t.active && t.CompletedLoops() < elapsedLoops;
			}
		}
// RVA: 0x21E4324
		public WaitForElapsedLoops(Tween tween, int elapsedLoops)
		{
			t = tween;
			this.elapsedLoops = elapsedLoops;
		}
	}
	public class WaitForPosition : CustomYieldInstruction
	{
		private readonly Tween t;
		private readonly float position;
		public override bool keepWaiting
		{
// RVA: 0x21E43A8
			get
			{
				return t.active && t.position * (t.CompletedLoops() + 1) < position;
			}
		}
// RVA: 0x21E440C
		public WaitForPosition(Tween tween, float position)
		{
			t = tween;
			this.position = position;
		}
	}
	public class WaitForStart : CustomYieldInstruction
	{
		private readonly Tween t;
		public override bool keepWaiting
		{
// RVA: 0x21E44D8
			get
			{
				return t.active && !t.playedOnce;
			}
		}
// RVA: 0x21E450C
		public WaitForStart(Tween tween)
		{
			t = tween;
		}
	}
}

}
