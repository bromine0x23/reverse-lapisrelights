// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ToneMapping
//  来源：dump_model.json + IDA ARM64
//        .ctor 0x1453E60 / Setting 0x1453EC0 / Enable 0x1453EE8 / 0x1453F80
//        KeyWords 0x1453F84 / RenderImage 0x1453FCC / DebugRender 0x14540DC
// =============================================================================

using SeanLib.PostProcessV2;
using UnityEngine;

public class ToneMapping : EffectRenderWithSetting<ToneMappingSetting>
{
    // RVA: 0x1453EC0
    public override ToneMappingSetting Setting
    {
        get { return Context.setting.ToneMapping; }
    }

    // RVA: 0x1453EE8 / 0x1453F80
    public override bool Enable
    {
        get { return Setting.enable && Context.pipline.setting.AllowHDR.value; }
        set { }
    }

    // RVA: 0x1453F84
    public override string KeyWords
    {
        get { return "TONEMAPPING"; }
    }

    // RVA: 0x1453FCC
    public override void RenderImage()
    {
        Material material = Context.FinnalCompose.composeMat;
        material.SetVector("ABCD", Setting.ABCD);
        material.SetFloat("E", Setting.E);
        base.RenderImage();
    }

    // RVA: 0x14540DC
    public override void DebugRender()
    {
        base.DebugRender();
        Context.command.Blit(Context.Last.texture, Context.destination.texture,
            Context.FinnalCompose.composeMat, 2);
    }

    // RVA: 0x1453E60
    public ToneMapping(SeanPostProcessContext context) : base(context) { }
}
