// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class SplitRGB : PostEffectRender<SplitRGBSetting>
{
	public override bool Enable
	{
// RVA: 0x17C5194
		get
		{
			return GlobleEnable && Setting.enable;
		}
// RVA: 0x17C521C
		set
		{
			Setting.enable = value;
		}
	}
	public override Material Operation
	{
// RVA: 0x17C528C
		get
		{
			return Context.materialFactory.Get("Hidden/SplitRGB");
		}
	}
// RVA: 0x17C52F0
	public override void RenderImage()
	{
		if (Setting.Strength.value <= 0f)
		{
			Graphics.Blit(Source.texture, Destination.texture);
			return;
		}
		int samples = Setting.Quality == SplitRGBSetting.QualityPreset.Custom
			? Setting.Samples.value : (int)Setting.Quality;
		Operation.SetVector("_Center", Setting.Center);
		Operation.SetVector("_Params", new Vector4(Setting.Strength.value, samples,
			Setting.Sharpness.value * 0.01f, Setting.Darkness.value * 0.02f));
		Context.command.Blit(Source.texture, Destination.texture, Operation, Setting.EnableVignette.value ? 1 : 0);
		base.RenderImage();
	}
// RVA: 0x17C562C
	public SplitRGB()
	{
	}
}

}
