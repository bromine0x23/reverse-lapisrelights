// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public abstract class SettingInterp : ScriptableObject, ISettingInterp
{
	public virtual SeanPostProcessSetting From
	{
// RVA: 0x17D6024
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x17D602C
		[CompilerGenerated]
		set
		{
		}
	}
	public virtual SeanPostProcessSetting To
	{
// RVA: 0x17D6034
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x17D603C
		[CompilerGenerated]
		set
		{
		}
	}
	public SeanPostProcessSetting output
	{
// RVA: 0x17D6044
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x17D604C
		[CompilerGenerated]
		set
		{
		}
	}
	public Action OnStart
	{
// RVA: 0x17D6054
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x17D605C
		[CompilerGenerated]
		set
		{
		}
	}
	public Action OnEnd
	{
// RVA: 0x17D6064
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x17D606C
		[CompilerGenerated]
		set
		{
		}
	}
// RVA: 0x17D6074
	public virtual void Start()
	{
	}
// RVA: 0x17D6088
	public void End()
	{
	}
	public abstract void UpdateSettingInterp();
// RVA: 0x17D60E8
	protected SettingInterp()
	{
	}
}
