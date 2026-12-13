// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;

[Serializable]
public class ToneMappingSetting : EffectSetting<ToneMappingSetting>
{
	public InterpVector4 ABCD;
	public InterpFloat E;
	public override string EffectName
	{
// RVA: 0x1454190
		get
		{
			return null;
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x14541D8
		get
		{
			return default(int);
		}
	}
// RVA: 0x14541E0
	public ToneMappingSetting()
	{
	}
}
