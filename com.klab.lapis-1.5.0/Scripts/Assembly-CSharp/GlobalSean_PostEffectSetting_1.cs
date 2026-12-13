// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

public abstract class PostEffectSetting<T> : PostEffectSetting where T : PostEffectSetting
{
// RVA: 0x1E44B5C
	internal virtual void Interp(T from, T to, float t)
	{
	}
// RVA: 0x1E44B74
	public virtual T Clone()
	{
		return null;
	}
// RVA: 0x1E44C68
	protected PostEffectSetting()
	{
	}
}
