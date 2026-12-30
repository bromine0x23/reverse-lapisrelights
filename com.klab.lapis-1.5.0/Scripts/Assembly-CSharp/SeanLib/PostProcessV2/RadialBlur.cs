// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class RadialBlur : PostEffectRender<RadialBlurSetting>
{
	public override bool Enable
	{
// RVA: 0x17C2918
		get
		{
			return GlobleEnable && Setting.enable;
		}
// RVA: 0x17C29A0
		set
		{
			Setting.enable = value;
		}
	}
	public override Material Operation
	{
// RVA: 0x17C2A10
		get
		{
			return Context.materialFactory.Get("Hidden/RadialBlur");
		}
	}
// RVA: 0x17C2A74
	public override void RenderImage()
	{
		if (Setting.Strength.value <= 0f)
		{
			Destination = Source;
			return;
		}
		int samples = Setting.Quality == RadialBlurSetting.QualityPreset.Custom
			? Setting.Samples.value : (int)Setting.Quality;
		Operation.SetVector("_Center", Setting.Center);
		Operation.SetVector("_Params", new Vector4(Setting.Strength.value, samples,
			Setting.Sharpness.value * 0.01f, Setting.Darkness.value * 0.02f));
		Context.command.Blit(Source.texture, Destination.texture, Operation, Setting.EnableVignette.value ? 1 : 0);
		base.RenderImage();
	}
// RVA: 0x17C2D70
	public RadialBlur()
	{
	}
}

}
