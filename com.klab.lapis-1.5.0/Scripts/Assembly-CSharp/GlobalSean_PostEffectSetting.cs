// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using UnityEngine;
public abstract class PostEffectSetting : ScriptableObject, IEffectSetting
{
	[HideInInspector]
	public bool expend;

	[NonSerialized]
	[HideInInspector]
	public bool changed;
	[SerializeField]
	public bool enable;
	[HideInInspector]
	public int debugShow;
	public virtual PiplineType Available
	{
// RVA: 0x153E1D8
		get
		{
			return (PiplineType)int.MaxValue;
		}
	}
	public bool Expend
	{
// RVA: 0x153E1E0
		get
		{
			return expend;
		}
// RVA: 0x153E1E8
		set
		{
			expend = value;
		}
	}
	public bool Changed
	{
// RVA: 0x153E1F4
		get
		{
			return changed;
		}
// RVA: 0x153E1FC
		set
		{
			changed = value;
		}
	}
	public bool Enable
	{
// RVA: 0x153E208
		get
		{
			return enable;
		}
// RVA: 0x153E210
		set
		{
			enable = value;
		}
	}
	public int DebugShow
	{
// RVA: 0x153E21C
		get
		{
			return debugShow;
		}
// RVA: 0x153E224
		set
		{
			debugShow = value;
		}
	}
	public virtual int DebugStepCount
	{
// RVA: 0x153E22C
		get
		{
			return 4;
		}
	}
	public abstract string EffectName
	{
		get;
	}
// RVA: 0x153E234
	internal virtual void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
		enable = from.enable || to.enable;
		debugShow = to.debugShow;
	}
// RVA: 0x153E27C
	protected PostEffectSetting()
	{
		changed = true;
	}
}
