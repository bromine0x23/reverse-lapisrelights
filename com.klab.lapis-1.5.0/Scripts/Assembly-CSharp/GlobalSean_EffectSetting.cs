// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public abstract class EffectSetting : IEffectSetting
{
	[HideInInspector]
	public bool expend;

	[NonSerialized]
	[HideInInspector]
	private bool changed;
	[SerializeField]
	public bool enable;
	[HideInInspector]
	public int debugShow;
	public bool Expend
	{
// RVA: 0x17481E8
		get
		{
			return expend;
		}
// RVA: 0x17481F0
		set
		{
			expend = value;
		}
	}
	public bool Changed
	{
// RVA: 0x17481FC
		get
		{
			return changed;
		}
// RVA: 0x1748204
		set
		{
			changed = value;
		}
	}
	public bool Enable
	{
// RVA: 0x1748210
		get
		{
			return enable;
		}
// RVA: 0x1748218
		set
		{
			enable = value;
		}
	}
	public int DebugShow
	{
// RVA: 0x1748224
		get
		{
			return debugShow;
		}
// RVA: 0x174822C
		set
		{
			debugShow = value;
		}
	}
	public abstract string EffectName
	{
		get;
	}
	public virtual int DebugStepCount
	{
// RVA: 0x1748234
		get
		{
			return 4;
		}
	}
	public virtual PiplineType Available
	{
// RVA: 0x174823C
		get
		{
			return (PiplineType)int.MaxValue;
		}
	}
// RVA: 0x13CAE78
	internal virtual T Clone<T>() where T : EffectSetting
	{
		return ((EffectSetting<T>)this).Clone();
	}
// RVA: 0x1748244
	internal virtual void Interp(EffectSetting from, EffectSetting to, float t)
	{
		enable = (t < 1f && from.enable) || to.enable;
	}
// RVA: 0x174828C
	protected EffectSetting()
	{
		changed = true;
	}
}
