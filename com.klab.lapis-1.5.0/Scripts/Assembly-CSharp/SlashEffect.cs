// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SlashEffect
//  斩击后处理渲染：设置扭曲纹理并 Blit 到目标后调用基类调试渲染。
// =============================================================================

using UnityEngine;

public class SlashEffect : PostEffectRender<SlashSetting>
{
    public override bool Enable
    {
        // RVA: 0x17D7344
        get { return GlobleEnable && Setting.enable; }
        // RVA: 0x17D73CC
        set { Setting.enable = value; }
    }

    // RVA: 0x17D743C
    public override Material Operation
    {
        get { return Context.materialFactory.Get("Hidden/Slash"); }
    }

    // RVA: 0x17D74A0
    public override void RenderImage()
    {
        Operation.SetTexture("_DistortiondeTexture", Setting.distortionTexture);
        Context.command.Blit(Source.texture, Destination.texture, Operation);
        base.RenderImage();
    }

    // RVA: 0x17D75C8
    public SlashEffect()
    {
    }
}
