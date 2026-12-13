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
			return null;
		}
	}
	public override string KeyWords
	{
// RVA: 0x1953218
		get
		{
			return null;
		}
	}
	public override bool Enable
	{
// RVA: 0x1953260
		get
		{
			return default(bool);
		}
// RVA: 0x19532C0
		set
		{
		}
	}
	public Material Operation
	{
// RVA: 0x1953300
		get
		{
			return null;
		}
	}
// RVA: 0x1953140
	public Bloom()
	{
	}
// RVA: 0x1953190
	public Bloom(SeanPostProcessContext context)
	{
	}
// RVA: 0x1953364
	public override void Prepare()
	{
	}
// RVA: 0x1953A68
	public override void Release()
	{
	}
// RVA: 0x1953B20
	public override void RenderImage()
	{
	}
// RVA: 0x1954638
	public override void DebugRender()
	{
	}
}

}
