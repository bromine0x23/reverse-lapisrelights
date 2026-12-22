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
	public virtual SeanPostProcessSetting From { get; set; }
	public virtual SeanPostProcessSetting To { get; set; }
	public SeanPostProcessSetting output { get; set; }
	public Action OnStart { get; set; }
	public Action OnEnd { get; set; }
// RVA: 0x17D6074
	public virtual void Start()
	{
		OnStart?.Invoke();
	}
// RVA: 0x17D6088
	public void End()
	{
		From = null;
		To = null;
		OnEnd?.Invoke();
	}
	public abstract void UpdateSettingInterp();
// RVA: 0x17D60E8
	protected SettingInterp()
	{
	}
}
