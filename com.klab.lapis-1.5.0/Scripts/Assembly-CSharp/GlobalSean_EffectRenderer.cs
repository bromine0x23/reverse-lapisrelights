// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.PostProcessV2;
public abstract class EffectRenderer : IEffectRenderer
{
	public virtual string KeyWords
	{
// RVA: 0x1748064
		get
		{
			return string.Empty;
		}
	}
	public abstract bool Enable
	{
		get;
		set;
	}
	protected virtual bool GlobleEnable
	{
// RVA: 0x17480B4
		get
		{
			return GlobleSetting.Get(KeyWords);
		}
	}
	public SeanPostProcessContext Context
	{
// RVA: 0x1748138
		get;
// RVA: 0x1748140
		set;
	}
// RVA: 0x1748148
	public EffectRenderer()
	{
	}
// RVA: 0x1748150
	public EffectRenderer(SeanPostProcessContext context)
	{
		Context = context;
	}
// RVA: 0x174817C
	public virtual bool CheckSupport()
	{
		return true;
	}
// RVA: 0x1748184
	public virtual void Finally()
	{
	}
// RVA: 0x1748188
	public virtual void Prepare()
	{
	}
// RVA: 0x174818C
	public virtual void Release()
	{
	}
	public abstract void RenderImage();
// RVA: 0x1748190
	public virtual string SupportInfo()
	{
		return string.Empty;
	}
// RVA: 0x13CAE1C
	public virtual T GetSetting<T>() where T : EffectSetting
	{
		return (this as EffectRenderWithSetting<T>)?.Setting;
	}
// RVA: 0x17481E0
	public virtual void DebugRender()
	{
	}
// RVA: 0x17481E4
	public virtual void PostRender()
	{
	}
}
