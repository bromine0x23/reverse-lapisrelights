// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
public class FinalCompose : EffectRenderWithSetting<PiplineSetting>
{
	public enum Passes
	{
		Uber,
		COLORADJUST_DEBUG,
		TONEMAPPING_DEBUG
	}
	public static class Keys
	{
		public static readonly int _BlurTex;
		public static readonly int _BlurDistance;
		public static readonly int _BloomTex;
		public static readonly int _DepthOfFieldCoc;
		public static readonly int _LutTex;
		public static readonly int _Brightness_Contrast_Gamma;
		public static readonly int _Coeffs;
		public static readonly int _VignetteTex;
		public static readonly int _GlowTex;
	}
	public RenderTextureManager.RenderTextureReference ComposeFinnal;
	public Material composeMat
	{
// RVA: 0x175482C
		get
		{
			return null;
		}
	}
	public override bool Enable
	{
// RVA: 0x1754D3C
		get
		{
			return default(bool);
		}
// RVA: 0x1754D44
		set
		{
		}
	}
	public override PiplineSetting Setting
	{
// RVA: 0x1754D48
		get
		{
			return null;
		}
	}
// RVA: 0x17547DC
	public FinalCompose()
	{
	}
// RVA: 0x1754890
	public FinalCompose(SeanPostProcessContext context)
	{
	}
// RVA: 0x17548F0
	public void ActiveBuiltinFX(string keyword, bool active)
	{
	}
// RVA: 0x1754968
	public override void Prepare()
	{
	}
// RVA: 0x1754B58
	public override void RenderImage()
	{
	}
// RVA: 0x1754CD0
	public override void Release()
	{
	}
}
