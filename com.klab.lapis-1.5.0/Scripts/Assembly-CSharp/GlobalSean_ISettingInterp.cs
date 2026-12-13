// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
public interface ISettingInterp
{
	SeanPostProcessSetting output
	{
		get;
		set;
	}
	SeanPostProcessSetting From
	{
		get;
		set;
	}
	SeanPostProcessSetting To
	{
		get;
		set;
	}
	Action OnStart
	{
		get;
		set;
	}
	Action OnEnd
	{
		get;
		set;
	}
	void UpdateSettingInterp();
	void Start();
	void End();
}
