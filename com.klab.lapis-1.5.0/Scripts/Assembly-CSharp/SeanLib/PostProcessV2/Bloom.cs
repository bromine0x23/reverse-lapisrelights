// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using SeanLib.PostProcessV2.Tools;
using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class Bloom : EffectRenderWithSetting<BloomSetting>
{
	public enum Passes
	{
		Prefilter,
		PrefilterAntiflicker,
		FirstDownsampler,
		FirstDownsamplerAntiflicker,
		SecondDownsampler,
		Upssampler,
		UpssamplerHighQuality,
		Combiner,
		CombinerHighQuality,
		CombinerdirtTex,
		CombinerdirtTexHighQuality,
		MRTPrefilter
	}
	public static class Keys
	{
		public static readonly int m_Threshold;
		public static readonly int m_Curve;
		public static readonly int m_PrefilterOffs;
		public static readonly int m_SampleScale;
		public static readonly int m_Intensity;
		public static readonly int m_DirtTex;
		public static readonly int m_DirtIntensity;
		public static readonly int m_BaseTex;
		public static readonly int _Tint;
		public const string BrightnessTex = "Bloom_Brightness";
		public const string BloomFinalTex = "Bloom_Final";
		// RVA: 0x1954740
		static Keys()
		{
			m_Threshold = Shader.PropertyToID("_Threshold");
			m_Curve = Shader.PropertyToID("_Curve");
			m_PrefilterOffs = Shader.PropertyToID("_PrefilterOffs");
			m_SampleScale = Shader.PropertyToID("_SampleScale");
			m_Intensity = Shader.PropertyToID("_Intensity");
			m_DirtTex = Shader.PropertyToID("_DirtTex");
			m_DirtIntensity = Shader.PropertyToID("_DirtIntensity");
			m_BaseTex = Shader.PropertyToID("_BaseTex");
			_Tint = Shader.PropertyToID("_Tint");
		}
	}
	public RenderTextureManager.RenderTextureReference BloomTexture_Brightness;
	public RenderTextureManager.RenderTextureReference BloomTexture_Final;
	private const int kMaxIterations = 8;
	private int[] downbuffers;
	private int[] upbuffers;
	public override BloomSetting Setting
	{
// RVA: 0x19531F0
		get
		{
			return Context.setting.Bloom;
		}
	}
	public override string KeyWords
	{
// RVA: 0x1953218
		get
		{
			return "BLOOM";
		}
	}
	public override bool Enable
	{
// RVA: 0x1953260
		get
		{
			return GlobleEnable && Setting.enable;
		}
// RVA: 0x19532C0
		set
		{
			Setting.enable = value;
		}
	}
	public Material Operation
	{
// RVA: 0x1953300
		get
		{
			return Context.materialFactory.Get("Hidden/Sean/BuiltIn/Bloom");
		}
	}
// RVA: 0x1953140
	public Bloom()
	{
	}
// RVA: 0x1953190
	public Bloom(SeanPostProcessContext context) : base(context)
	{
	}
// RVA: 0x1953364
	public override void Prepare()
	{
		int w = Context.width / 2, h = Context.height / 2;
		float logHeight = Mathf.Log(h, 2f) + Setting.radius.value - 8f;
		int iterations = Mathf.Clamp((int)logHeight, 1, kMaxIterations);
		float threshold = Setting.thresholdLinear;
		if (Setting.Changed)
		{
			OnSettingChanged();
			Release();
			Setting.Changed = false;
			BloomTexture_Brightness = Context.renderTextureFactory.Get(Keys.BrightnessTex, w, h);
			BloomTexture_Brightness.belongTo = KeyWords;
			BloomTexture_Final = Context.renderTextureFactory.Get(Keys.BloomFinalTex, w, h);
			BloomTexture_Final.belongTo = KeyWords;
			downbuffers = new int[iterations];
			for (int i = 0; i < iterations; i++)
				downbuffers[i] = Shader.PropertyToID("down_" + i);
			upbuffers = new int[iterations - 1];
			for (int i = 0; i < iterations - 1; i++)
				upbuffers[i] = Shader.PropertyToID("up_" + i);
		}
		Operation.SetFloat(Keys.m_Threshold, threshold);
		float knee = threshold * Setting.softKnee.value + 0.00001f;
		Operation.SetVector(Keys.m_Curve, new Vector3(threshold - knee, knee * 2f, 0.25f / knee));
		Operation.SetFloat(Keys.m_PrefilterOffs, !Setting.highQuality.value && Setting.antiFlicker.value ? -0.5f : 0f);
		Operation.SetFloat(Keys.m_SampleScale, logHeight + 0.5f - (int)logHeight);
		Operation.SetFloat(Keys.m_Intensity, Mathf.Max(0f, Setting.intensity.value));
	}
// RVA: 0x1953A68
	public override void Release()
	{
		base.Release();
		if (BloomTexture_Brightness != null)
		{
			Context.renderTextureFactory.Release(BloomTexture_Brightness, KeyWords);
			BloomTexture_Brightness = null;
		}
		if (BloomTexture_Final != null)
		{
			Context.renderTextureFactory.Release(BloomTexture_Final, KeyWords);
			BloomTexture_Final = null;
		}
	}
// RVA: 0x1953B20
	public override void RenderImage()
	{
		Context.command.BeginSample("Bloom");
		int combine = (int)Passes.Combiner;
		if (Setting.dirtTexture != null)
		{
			Operation.SetTexture(Keys.m_DirtTex, Setting.dirtTexture);
			Operation.SetFloat(Keys.m_DirtIntensity, Setting.dirtIntensity.value);
			combine = (int)Passes.CombinerdirtTex;
		}
		if (Context.pipline.setting.piplineType == PiplineType.MRT &&
			(Context.pipline.setting.MRTTexture & MRTDataTexture.ColorHDR) != 0)
		{
			var hdr = Context.pipline.GetDataTexture("_ColorHDRTexture");
			if (hdr != null) Operation.SetTexture("_ColorHDRTexture", hdr.texture);
		}
		Context.command.Blit(Context.Last.texture, BloomTexture_Brightness.texture, Operation,
			(int)(Setting.antiFlicker.value ? Passes.PrefilterAntiflicker : Passes.Prefilter));
		int w = BloomTexture_Brightness.texture.width, h = BloomTexture_Brightness.texture.height;
		for (int i = 0; i < downbuffers.Length; i++)
		{
			w /= 2;
			h /= 2;
			Context.command.GetTemporaryRT(downbuffers[i], w, h, 0, FilterMode.Bilinear, Context.Last.texture.format);
		}
		w = BloomTexture_Brightness.texture.width;
		h = BloomTexture_Brightness.texture.height;
		for (int i = 0; i < downbuffers.Length - 1; i++)
		{
			w /= 2;
			h /= 2;
			Context.command.GetTemporaryRT(upbuffers[i], w, h, 0, FilterMode.Bilinear, Context.Last.texture.format);
		}
		Context.command.Blit(BloomTexture_Brightness.texture, downbuffers[0], Operation,
			(int)(Setting.antiFlicker.value ? Passes.FirstDownsamplerAntiflicker : Passes.FirstDownsampler));
		int last = downbuffers[0];
		for (int i = 1; i < downbuffers.Length; i++)
		{
			Context.command.Blit(last, downbuffers[i], Operation, (int)Passes.SecondDownsampler);
			last = downbuffers[i];
		}
		for (int i = downbuffers.Length - 2; i >= 0; i--)
		{
			Context.command.SetGlobalTexture(Keys.m_BaseTex, downbuffers[i]);
			Context.command.Blit(last, upbuffers[i], Operation,
				(int)(Setting.highQuality.value ? Passes.UpssamplerHighQuality : Passes.Upssampler));
			last = upbuffers[i];
		}
		if (Setting.highQuality.value) combine++;
		Operation.SetColor(Keys._Tint, Setting.Tint.value);
		Context.command.Blit(last, BloomTexture_Final.texture, Operation, combine);
		Context.FinnalCompose.composeMat.SetTexture(FinalCompose.Keys._BloomTex, BloomTexture_Final.texture);
		foreach (var id in downbuffers) Context.command.ReleaseTemporaryRT(id);
		foreach (var id in upbuffers) Context.command.ReleaseTemporaryRT(id);
		Context.command.EndSample("Bloom");
		base.RenderImage();
	}
// RVA: 0x1954638
	public override void DebugRender()
	{
		base.DebugRender();
		switch (Setting.debugShow)
		{
			case 1: Context.command.Blit(BloomTexture_Brightness.texture, Context.destination.texture); break;
			case 2: Context.command.Blit(BloomTexture_Final.texture, Context.destination.texture); break;
		}
	}
}

}
