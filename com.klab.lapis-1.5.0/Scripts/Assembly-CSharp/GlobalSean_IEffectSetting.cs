// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

public interface IEffectSetting
{
	bool Expend
	{
		get;
		set;
	}
	bool Changed
	{
		get;
		set;
	}
	bool Enable
	{
		get;
		set;
	}
	int DebugShow
	{
		get;
		set;
	}
	string EffectName
	{
		get;
	}
	int DebugStepCount
	{
		get;
	}
	PiplineType Available
	{
		get;
	}
}
