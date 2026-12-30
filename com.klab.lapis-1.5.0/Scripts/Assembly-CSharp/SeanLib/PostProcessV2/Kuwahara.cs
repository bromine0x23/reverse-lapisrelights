// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  由 Cpp2IL Assembly-CSharp.dll + ICSharpCode.Decompiler 还原
// =============================================================================

using UnityEngine;

namespace SeanLib.PostProcessV2
{
public class Kuwahara : PostEffectRender<KuwaharaSetting>
{
	public override bool Enable
	{
// RVA: 0x17C1B20
		get
		{
			return GlobleEnable && Setting.enable;
		}
// RVA: 0x17C1BA8
		set
		{
			Setting.enable = value;
		}
	}
	public override Material Operation
	{
// RVA: 0x17C1C18
		get
		{
			return Context.materialFactory.Get("Hidden/Kuwahara");
		}
	}
// RVA: 0x17C1C7C
	public override void Prepare()
	{
		base.Prepare();
		Setting.Radius.value = Mathf.Clamp(Setting.Radius.value, 1, 6);
		Operation.SetVector("_PSize", new Vector2(1f / Context.width, 1f / Context.height));
	}
// RVA: 0x17C1DE0
	public override void RenderImage()
	{
		Context.command.Blit(Source.texture, Destination.texture, Operation, Setting.Radius.value - 1);
		base.RenderImage();
	}
// RVA: 0x17C1EE8
	public Kuwahara()
	{
	}
}

}
