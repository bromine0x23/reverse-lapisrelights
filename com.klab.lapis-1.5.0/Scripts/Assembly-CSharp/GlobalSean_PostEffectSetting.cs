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
			return default(PiplineType);
		}
	}
	public bool Expend
	{
// RVA: 0x153E1E0
		get
		{
			return default(bool);
		}
// RVA: 0x153E1E8
		set
		{
		}
	}
	public bool Changed
	{
// RVA: 0x153E1F4
		get
		{
			return default(bool);
		}
// RVA: 0x153E1FC
		set
		{
		}
	}
	public bool Enable
	{
// RVA: 0x153E208
		get
		{
			return default(bool);
		}
// RVA: 0x153E210
		set
		{
		}
	}
	public int DebugShow
	{
// RVA: 0x153E21C
		get
		{
			return default(int);
		}
// RVA: 0x153E224
		set
		{
		}
	}
	public virtual int DebugStepCount
	{
// RVA: 0x153E22C
		get
		{
			return default(int);
		}
	}
	public abstract string EffectName
	{
		get;
	}
// RVA: 0x153E234
	internal virtual void Interp(PostEffectSetting from, PostEffectSetting to, float t)
	{
	}
// RVA: 0x153E27C
	protected PostEffectSetting()
	{
	}
}
