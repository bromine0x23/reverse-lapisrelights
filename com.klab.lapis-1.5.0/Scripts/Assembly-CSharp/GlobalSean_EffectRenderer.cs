// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System.Runtime.CompilerServices;
using SeanLib.PostProcessV2;
public abstract class EffectRenderer : IEffectRenderer
{
	public virtual string KeyWords
	{
// RVA: 0x1748064
		get
		{
			return null;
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
			return default(bool);
		}
	}
	public SeanPostProcessContext Context
	{
// RVA: 0x1748138
		[CompilerGenerated]
		get
		{
			return null;
		}
// RVA: 0x1748140
		[CompilerGenerated]
		set
		{
		}
	}
// RVA: 0x1748148
	public EffectRenderer()
	{
	}
// RVA: 0x1748150
	public EffectRenderer(SeanPostProcessContext context)
	{
	}
// RVA: 0x174817C
	public virtual bool CheckSupport()
	{
		return default(bool);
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
		return null;
	}
// RVA: 0x13CAE1C
	public virtual T GetSetting<T>() where T : EffectSetting
	{
		return null;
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
