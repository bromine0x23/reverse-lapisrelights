// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.PostProcessV2;
public abstract class EffectRenderWithSetting<T> : EffectRenderer where T : EffectSetting
{
	public abstract T Setting
	{
		get;
	}
// RVA: 0x257A6B0
	public EffectRenderWithSetting()
	{
	}
// RVA: 0x147F25C
	public override T1 GetSetting<T1>()
	{
		return null;
	}
// RVA: 0x257A6C8
	public EffectRenderWithSetting(SeanPostProcessContext context)
	{
	}
// RVA: 0x257A6E0
	public override void RenderImage()
	{
	}
// RVA: 0x257A74C
	public virtual void OnSettingChanged()
	{
	}
// RVA: 0x257A750
	public override void Prepare()
	{
	}
}
