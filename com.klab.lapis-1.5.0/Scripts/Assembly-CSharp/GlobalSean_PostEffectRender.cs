// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.PostProcessV2.Tools;
public abstract class PostEffectRender : EffectRenderer
{
	public IEffectSetting _setting;
	public RenderTextureManager.RenderTextureReference Source;
	public RenderTextureManager.RenderTextureReference Destination;
// RVA: 0x153E1D0
	protected PostEffectRender()
	{
	}
}
