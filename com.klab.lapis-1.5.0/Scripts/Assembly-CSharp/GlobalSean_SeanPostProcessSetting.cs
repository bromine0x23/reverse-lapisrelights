// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SeanLib 依赖的全局类型
// =============================================================================

using System;
using System.Collections.Generic;
using SeanLib.PostProcessV2;

[Serializable]
public class SeanPostProcessSetting
{
	[NonSerialized]
	private bool _changed;
	public PiplineSetting DataSource;
	public BloomSetting Bloom;
	public BlurSetting Blur;
	public ColorSetting Color;
	public VignetteSetting Vignette;
	public GlowSetting Glow;
	public ToneMappingSetting ToneMapping;
	public List<PostEffectSetting> PostEffectSettings;
	public bool MarkAllSettingChanged
	{
// RVA: 0x17CE41C
		get
		{
			return default(bool);
		}
// RVA: 0x17C3988
		set
		{
		}
	}
// RVA: 0x17C363C
	public SeanPostProcessSetting Clone()
	{
		return null;
	}
// RVA: 0x17CE424
	public void Interp(SeanPostProcessSetting from, SeanPostProcessSetting to, float t)
	{
	}
// RVA: 0x17C503C
	public SeanPostProcessSetting()
	{
	}
}
