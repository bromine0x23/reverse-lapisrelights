// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;

[Serializable]
public abstract class EffectSetting<T> : EffectSetting where T : EffectSetting
{
// RVA: 0x257A7C0
	internal virtual void Interp(T from, T to, float t)
	{
		base.Interp(from, to, t);
	}
// RVA: 0x257A7D8
	public virtual T Clone()
	{
		return MemberwiseClone() as T;
	}
// RVA: 0x257A87C
	protected EffectSetting()
	{
	}
}
