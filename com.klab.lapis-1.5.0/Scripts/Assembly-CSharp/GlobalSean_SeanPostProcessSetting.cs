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
	private bool _changed = true;
	public PiplineSetting DataSource = new PiplineSetting();
	public BloomSetting Bloom = new BloomSetting();
	public BlurSetting Blur = new BlurSetting();
	public ColorSetting Color = new ColorSetting();
	public VignetteSetting Vignette = new VignetteSetting();
	public GlowSetting Glow = new GlowSetting();
	public ToneMappingSetting ToneMapping = new ToneMappingSetting();
	public List<PostEffectSetting> PostEffectSettings = new List<PostEffectSetting>();
	public bool MarkAllSettingChanged
	{
// RVA: 0x17CE41C
		get
		{
			return _changed;
		}
// RVA: 0x17C3988
		set
		{
			if (value)
			{
				DataSource.Changed = true;
				Glow.Changed = true;
				Bloom.Changed = true;
				Blur.Changed = true;
				Color.Changed = true;
				Vignette.Changed = true;
				PostEffectSettings.RemoveAll(effect => effect == null);
				foreach (PostEffectSetting effect in PostEffectSettings) effect.changed = true;
			}
			_changed = value;
		}
	}
// RVA: 0x17C363C
	public SeanPostProcessSetting Clone()
	{
		var copy = MemberwiseClone() as SeanPostProcessSetting;
		copy.DataSource = DataSource.Clone();
		copy.Glow = Glow.Clone();
		copy.Blur = Blur.Clone();
		copy.Color = Color.Clone();
		copy.Vignette = Vignette.Clone();
		copy.Bloom = Bloom.Clone();
		copy.ToneMapping = ToneMapping.Clone();
		copy.PostEffectSettings = new List<PostEffectSetting>();
		PostEffectSettings.RemoveAll(effect => effect == null);
		foreach (PostEffectSetting effect in PostEffectSettings)
			copy.PostEffectSettings.Add(UnityEngine.Object.Instantiate(effect));
		return copy;
	}
// RVA: 0x17CE424
	public void Interp(SeanPostProcessSetting from, SeanPostProcessSetting to, float t)
	{
		DataSource.Interp(from.DataSource, to.DataSource, t);
		Glow.Interp(from.Glow, to.Glow, t);
		Blur.Interp(from.Blur, to.Blur, t);
		Color.Interp(from.Color, to.Color, t);
		Vignette.Interp(from.Vignette, to.Vignette, t);
		Bloom.Interp(from.Bloom, to.Bloom, t);
		ToneMapping.Interp(from.ToneMapping, to.ToneMapping, t);
		for (int i = 0; i < PostEffectSettings.Count; i++)
		{
			PostEffectSetting effect = PostEffectSettings[i];
			for (int j = 0; j < from.PostEffectSettings.Count; j++)
			{
				PostEffectSetting source = from.PostEffectSettings[j];
				if (source && source.GetType() == effect.GetType())
				{
					effect.Interp(source, to.PostEffectSettings[i], t);
					break;
				}
			}
		}
	}
// RVA: 0x17C503C
	public SeanPostProcessSetting()
	{
	}
}
