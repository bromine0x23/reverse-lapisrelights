// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using System.Runtime.CompilerServices;
public class DirectInterp : ISettingInterp
{
	public virtual SeanPostProcessSetting From { get; set; }
	public virtual SeanPostProcessSetting To { get; set; }
	public SeanPostProcessSetting output { get; set; }
	public Action OnStart { get; set; }
	public Action OnEnd { get; set; }
// RVA: 0x1743E94
	public void Start()
	{
	}
// RVA: 0x1743EA8
	public virtual void UpdateSettingInterp()
	{
	}
// RVA: 0x1743F5C
	public void End()
	{
	}
// RVA: 0x1743FBC
	public DirectInterp()
	{
	}
}
