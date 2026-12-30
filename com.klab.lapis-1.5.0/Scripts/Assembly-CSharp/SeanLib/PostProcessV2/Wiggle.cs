// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class Wiggle : PostEffectRender<WiggleSetting>
{
	public override bool Enable
	{
// RVA: 0x17C7278
		get
		{
			return GlobleEnable && Setting.enable;
		}
// RVA: 0x17C7300
		set
		{
			Setting.enable = value;
		}
	}
	public override Material Operation
	{
// RVA: 0x17C7370
		get
		{
			return Context.materialFactory.Get("Hidden/Wiggle");
		}
	}
// RVA: 0x17C73D4
	public override void RenderImage()
	{
		if (Setting.AutomaticTimer.value)
		{
			if (Setting.Timer.value > 1000f) Setting.Timer.value -= 1000f;
			Setting.Timer.value += Setting.Speed.value * Time.deltaTime;
		}
		float scale = Setting.Mode == WiggleSetting.Algorithm.Complex ? 0.1f : 1f;
		Operation.SetVector("_Params", new Vector3(Setting.Frequency.value,
			Setting.Amplitude.value, Setting.Timer.value * scale));
		Context.command.Blit(Source.texture, Destination.texture, Operation, (int)Setting.Mode);
		base.RenderImage();
	}
// RVA: 0x17C76A8
	public Wiggle()
	{
	}
}

}
