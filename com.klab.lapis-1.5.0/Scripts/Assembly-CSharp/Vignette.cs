// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Vignette
//  来源：dump_model.json + IDA ARM64
//        Operation 0x2C70CDC / Setting 0x2C70DF0 / Enable 0x2C70E18 / 0x2C70E78
//        KeyWords 0x2C70EB8 / Prepare 0x2C70F00 / OnSettingChanged 0x2C71048
//        RenderImage 0x2C71198 / Release 0x2C712C0 / DebugRender 0x2C71334
// =============================================================================

using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;

public class Vignette : EffectRenderWithSetting<VignetteSetting>
{
    public static class Keys
    {
        public static readonly int _VignetteShape = Shader.PropertyToID("_VignetteShape");
        public static readonly int _VignetteColor = Shader.PropertyToID("_VignetteColor");
        public const string VignetTexture = "VignetteTex";
    }

    public bool BuildAlready;                                        // 0x18
    private Vector4 vect;                                            // 0x1C
    private Color color;                                             // 0x2C
    public RenderTextureManager.RenderTextureReference vignetteTex;  // 0x40

    // RVA: 0x2C70CDC
    public Material Operation
    {
        get { return Context.materialFactory.Get("Hidden/Sean/BuiltIn/Vignette"); }
    }

    // RVA: 0x2C70DF0
    public override VignetteSetting Setting
    {
        get { return Context.setting.Vignette; }
    }

    // RVA: 0x2C70E18 / 0x2C70E78
    public override bool Enable
    {
        get { return GlobleEnable && Setting.enable; }
        set { Setting.enable = value; }
    }

    // RVA: 0x2C70EB8
    public override string KeyWords
    {
        get { return "VIGNETTE_ON"; }
    }

    // RVA: 0x2C70F00
    public override void Prepare()
    {
        base.Prepare();

        vignetteTex = Context.renderTextureFactory.Get(Keys.VignetTexture,
            Context.width / 4, Context.height / 4);

        Material operation = Operation;
        operation.SetVector(Keys._VignetteShape, vect);
        operation.SetColor(Keys._VignetteColor, color);
    }

    // RVA: 0x2C71048
    public override void OnSettingChanged()
    {
        base.OnSettingChanged();
        Release();
        BuildAlready = false;

        float begin = Setting.vignetteBeginRadius;
        float expand = Setting.vignetteExpandRadius;
        float i = 1f / (begin + expand - begin * begin);

        vect = new Vector4(4f * i * i, -begin * begin * i, i, 4f);

        Color c = Setting.vignetteColor;
        color = new Color(c.r * c.a, c.g * c.a, c.b * c.a, c.a);
    }

    // RVA: 0x2C71198
    public override void RenderImage()
    {
        if (!BuildAlready)
        {
            BuildAlready = true;
            Graphics.Blit(null, vignetteTex.texture, Operation, 0);
        }

        Material material = Context.FinnalCompose.composeMat;
        material.SetTexture(FinalCompose.Keys._VignetteTex, vignetteTex.texture);
        base.RenderImage();
    }

    // RVA: 0x2C712C0
    public override void Release()
    {
        base.Release();

        if (vignetteTex != null)
        {
            Context.renderTextureFactory.Release(vignetteTex, KeyWords);
            vignetteTex = null;
        }
    }

    // RVA: 0x2C71334
    public override void DebugRender()
    {
        base.DebugRender();

        if (vignetteTex != null && Context.destination != null)
        {
            Graphics.Blit(vignetteTex.texture, Context.destination.texture);
        }
    }

    // RVA: 0x2C70D40
    public Vignette() : base() { }

    // RVA: 0x2C70D90
    public Vignette(SeanPostProcessContext context) : base(context) { }
}
