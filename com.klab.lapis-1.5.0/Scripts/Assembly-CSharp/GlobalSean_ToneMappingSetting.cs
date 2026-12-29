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
			return "ToneMapping";
		}
	}
	public override int DebugStepCount
	{
// RVA: 0x14541D8
		get
		{
			return 1;
		}
	}
// RVA: 0x14541E0
	public ToneMappingSetting()
	{
		ABCD = new InterpVector4(new UnityEngine.Vector4(2.51f, 0.03f, 2.43f, 0.59f));
		E = new InterpFloat(0.14f);
	}
}
