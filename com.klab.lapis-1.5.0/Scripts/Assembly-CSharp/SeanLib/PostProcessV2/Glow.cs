// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using SeanLib.PostProcessV2.Tools;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class Glow : EffectRenderWithSetting<GlowSetting>
{
	public static class Keys
	{
		public const string _GlowTex = "Glow_Final";
		public static readonly int vert_Offset;
		public static readonly int m_BaseTex;
		public static readonly int m_Intensity;
		// RVA: 0x1956FF0
		static Keys()
		{
			vert_Offset = Shader.PropertyToID("vert_Offset");
			m_BaseTex = Shader.PropertyToID("_BaseTex");
			m_Intensity = Shader.PropertyToID("_Intensity");
		}
	}
	public enum Passes
	{
		simpleDown,
		fastgaussian,
		decodeBilt,
		simpleUp,
		prefilter
	}
	public RenderTextureManager.RenderTextureReference Glow_Final;
	private RenderTexture[] downbuffers;
	private RenderTexture[] upbuffers;
	public override GlowSetting Setting
	{
// RVA: 0x1956400
		get
		{
			return Context.setting.Glow;
		}
	}
	public override string KeyWords
	{
// RVA: 0x1956428
		get
		{
			return "GLOW";
		}
	}
	public override bool Enable
	{
// RVA: 0x1956470
		get
		{
			return GlobleEnable && Setting.enable && Context.pipline.setting.piplineType == PiplineType.MRT
				&& (Context.pipline.setting.MRTTexture & MRTDataTexture.ColorHDR) != 0;
		}
// RVA: 0x19564F8
		set
		{
			Setting.enable = value;
		}
	}
	private Material Operation
	{
// RVA: 0x1956700
		get
		{
			return Context.materialFactory.Get("Hidden/Sean/BuiltIn/Glow");
		}
	}
// RVA: 0x1956538
	public Glow(SeanPostProcessContext context) : base(context)
	{
	}
// RVA: 0x1956598
	public override void OnSettingChanged()
	{
		base.OnSettingChanged();
		Release();
		Glow_Final = Context.renderTextureFactory.Get(Keys._GlowTex, Context.width / 2, Context.height / 2);
		Glow_Final.belongTo = KeyWords;
	}
// RVA: 0x195668C
	public override void Release()
	{
		base.Release();
		if (Glow_Final == null) return;
		Context.renderTextureFactory.Release(Glow_Final, KeyWords);
		Glow_Final = null;
	}
// RVA: 0x1956764
	public override void Prepare()
	{
		base.Prepare();
		float h = Mathf.Log(Context.height / 2, 2f) + Setting.radius.value - 8f;
		int iterations = Mathf.Clamp((int)h, 1, 8);
		if (downbuffers == null || downbuffers.Length != iterations + 1)
		{
			downbuffers = new RenderTexture[iterations + 1];
			upbuffers = new RenderTexture[iterations];
		}
		Operation.SetFloat(Keys.vert_Offset, h + 0.5f - (int)h);
		Operation.SetFloat(Keys.m_Intensity, Mathf.Max(0f, Setting.intensity.value));
	}
// RVA: 0x1956978
	public override void RenderImage()
	{
		var last = Context.renderTextureFactory.Find("_ColorHDRTexture").texture;
		int w = last.width / 4, h = last.height / 4;
		for (int i = 0; i < downbuffers.Length; i++)
		{
			var rt = downbuffers[i] = RenderTexture.GetTemporary(w, h, 0);
			w = rt.width < 2 ? 1 : rt.width / 2;
			h = rt.height < 2 ? 1 : rt.height / 2;
		}
		for (int i = 0; i < downbuffers.Length - 1; i++)
			upbuffers[i] = RenderTexture.GetTemporary(downbuffers[i].width, downbuffers[i].height, 0);
		for (int i = 0; i < downbuffers.Length; i++)
		{
			Graphics.Blit(last, downbuffers[i], Operation, (int)(i == 0 ? Passes.prefilter : Passes.simpleDown));
			last = downbuffers[i];
		}
		for (int i = downbuffers.Length - 2; i >= 0; i--)
		{
			Operation.SetTexture(Keys.m_BaseTex, downbuffers[i]);
			Graphics.Blit(last, upbuffers[i], Operation, (int)Passes.simpleUp);
			last = upbuffers[i];
		}
		Graphics.Blit(last, Glow_Final.texture, Operation, (int)Passes.decodeBilt);
		Context.FinnalCompose.composeMat.SetTexture(FinalCompose.Keys._GlowTex, Glow_Final.texture);
		foreach (var rt in downbuffers) RenderTexture.ReleaseTemporary(rt);
		foreach (var rt in upbuffers) RenderTexture.ReleaseTemporary(rt);
		base.RenderImage();
	}
// RVA: 0x1956EB8
	public override void DebugRender()
	{
		base.DebugRender();
		switch (Setting.debugShow)
		{
			case 1:
				var hdr = Context.renderTextureFactory.Find("_ColorHDRTexture");
				if (hdr != null) Graphics.Blit(hdr.texture, Context.destination.texture);
				break;
			case 2:
				Graphics.Blit(Glow_Final.texture, Context.destination.texture);
				break;
		}
	}
}

}
