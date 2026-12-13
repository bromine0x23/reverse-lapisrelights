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
			return null;
		}
	}
	public override string KeyWords
	{
// RVA: 0x1956428
		get
		{
			return null;
		}
	}
	public override bool Enable
	{
// RVA: 0x1956470
		get
		{
			return default(bool);
		}
// RVA: 0x19564F8
		set
		{
		}
	}
	private Material Operation
	{
// RVA: 0x1956700
		get
		{
			return null;
		}
	}
// RVA: 0x1956538
	public Glow(SeanPostProcessContext context)
	{
	}
// RVA: 0x1956598
	public override void OnSettingChanged()
	{
	}
// RVA: 0x195668C
	public override void Release()
	{
	}
// RVA: 0x1956764
	public override void Prepare()
	{
	}
// RVA: 0x1956978
	public override void RenderImage()
	{
	}
// RVA: 0x1956EB8
	public override void DebugRender()
	{
	}
}

}
