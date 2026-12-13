// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using UnityEngine;
public abstract class PostEffectRender<T> : PostEffectRender where T : IEffectSetting
{
	public T Setting
	{
// RVA: 0x1E4483C
		get
		{
			return (T)_setting;
		}
// RVA: 0x1E44898
		set
		{
			_setting = value;
		}
	}
	public abstract Material Operation
	{
		get;
	}
// RVA: 0x1E448A0
	public virtual void OnSettingChanged()
	{
	}
// RVA: 0x1E448A4
	public override void Prepare()
	{
		if (!Setting.Changed) return;
		OnSettingChanged();
		Setting.Changed = false;
	}
// RVA: 0x1E44A30
	public override void RenderImage()
	{
		if (Setting.DebugShow == 0) return;
		Context.Interrupt();
		DebugRender();
	}
// RVA: 0x1E44B44
	protected PostEffectRender()
	{
	}
}
