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
			return default(T);
		}
// RVA: 0x1E44898
		set
		{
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
	}
// RVA: 0x1E44A30
	public override void RenderImage()
	{
	}
// RVA: 0x1E44B44
	protected PostEffectRender()
	{
	}
}
