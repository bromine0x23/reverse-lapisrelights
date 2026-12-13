// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
public abstract class Pipline
{
	public static class PiplineKeys
	{
		public const string keyword_UNITY = "SOURCE_UNITY";
		public const string keyword_ZBuffer = "SOURCE_ZBUFFER";
		public const string keyword_MRT = "SOURCE_MRT";
		public const string Texture_Color = "_ColorTexture";
		public const string Texture_DepthNormals = "_DepthNormalsTexture";
		public const string Texture_Depth = "_DepthTexture";
		public const string Texture_ColorHDR = "_ColorHDRTexture";
	}
	protected SeanPostProcessContext context;
	private Resolution current;
	private bool currentHDR;
	public PiplineSetting setting;
	public virtual Resolution CurrentResolution
	{
// RVA: 0x15319F0
		get
		{
			return current;
		}
	}
	public virtual bool CurrentHDR
	{
// RVA: 0x1531A00
		get
		{
			return currentHDR;
		}
	}
	public abstract Material Operation
	{
		get;
	}
// RVA: 0x1531A08
	public virtual void Prepare(PiplineSetting setting, SeanPostProcessContext context)
	{
	}
// RVA: 0x1531A0C
	public virtual void OnSettingChanged(PiplineSetting setting, SeanPostProcessContext context)
	{
		if (GlobleSetting.Resolution.width != 0 && GlobleSetting.Resolution.height != 0)
		{
			current = GlobleSetting.Resolution;
		}
		else
		{
			current.width = context.width;
			current.height = context.height;
			current.refreshRate = Screen.currentResolution.refreshRate;
		}
		this.setting = setting;
		if (GlobleSetting.HDR) currentHDR = setting.AllowHDR.value;
		this.context = context;
		Shader.DisableKeyword("SOURCE_UNITY");
		Shader.DisableKeyword("SOURCE_ZBUFFER");
		Shader.DisableKeyword("SOURCE_MRT");
	}
// RVA: 0x1531BFC
	public virtual void Release()
	{
		context.camera.depthTextureMode = DepthTextureMode.None;
	}
	public abstract void RenderImage();
	public abstract void RenderDebug();
// RVA: 0x1531C28
	public virtual void PostRender()
	{
	}
// RVA: 0x1531C2C
	public virtual RenderTextureManager.RenderTextureReference GetDataTexture(string TextureKey)
	{
		return context.renderTextureFactory.Find(TextureKey);
	}
// RVA: 0x1531C54
	public void ClearRenderTexture(RenderTexture rt, Color color)
	{
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = rt;
		GL.Clear(false, true, color);
		RenderTexture.active = active;
	}
// RVA: 0x1531CD0
	protected Pipline()
	{
		currentHDR = true;
	}
}
