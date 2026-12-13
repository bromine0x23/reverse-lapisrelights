// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ColorAdjust
//  来源：dump_model.json + IDA ARM64
//        .ctor 0x210CCF4 / .ctor(Context) 0x210CD44 / Setting 0x210CDA4
//        Enable 0x210CDCC / 0x210CE2C / KeyWords 0x210CE6C
//        RenderImage 0x210CEB4 / DebugRender 0x210D090
// =============================================================================

using SeanLib.PostProcessV2;
using UnityEngine;

public class ColorAdjust : EffectRenderWithSetting<ColorSetting>
{
    // RVA: 0x210CDA4
    public override ColorSetting Setting
    {
        get { return Context.setting.Color; }
    }

    // RVA: 0x210CDCC / 0x210CE2C
    public override bool Enable
    {
        get { return GlobleEnable && Setting.enable; }
        set { Setting.enable = value; }
    }

    // RVA: 0x210CE6C
    public override string KeyWords
    {
        get { return "COLORADJUST"; }
    }

    // RVA: 0x210CEB4
    public override void RenderImage()
    {
        Material material = Context.FinnalCompose.composeMat;
        material.SetVector(FinalCompose.Keys._Brightness_Contrast_Gamma, new Vector4(
            (Setting.Brightness + 100f) * 0.01f,
            (Setting.Contrast + 100f) * 0.01f,
            1f / Setting.Gamma,
            1f));
        material.SetVector(FinalCompose.Keys._Coeffs, Setting.ContrastCoeff);
        base.RenderImage();
    }

    // RVA: 0x210D090
    public override void DebugRender()
    {
        base.DebugRender();
        Context.command.Blit(Context.Last.texture, Context.destination.id,
            Context.FinnalCompose.composeMat, 1);
    }

    // RVA: 0x210CCF4
    public ColorAdjust() : base() { }

    // RVA: 0x210CD44
    public ColorAdjust(SeanPostProcessContext context) : base(context) { }
}
