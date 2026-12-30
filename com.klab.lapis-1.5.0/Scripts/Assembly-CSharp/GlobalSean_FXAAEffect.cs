// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FXAAEffect / FXAASetting（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-pipelines.json）
// =============================================================================

using UnityEngine;

public class FXAAEffect : PostEffectRender<FXAASetting>
{
    public static class Keys
    {
        internal static readonly int _QualitySettings;
        internal static readonly int _ConsoleSettings;

        // RVA: 0x1754454
        static Keys()
        {
            _QualitySettings = Shader.PropertyToID("_QualitySettings");
            _ConsoleSettings = Shader.PropertyToID("_ConsoleSettings");
        }
    }

    public enum AAQuality
    {
        ExtremePerformance = 0,
        Performance = 1,
        Default = 2,
        Quality = 3,
        ExtremeQuality = 4,
    }

    // RVA: 0x1753F34
    public override string KeyWords => "AntiAliasing";

    public override bool Enable
    {
        // RVA: 0x1753F7C
        get => GlobleEnable && Setting.enable;
        // RVA: 0x1754004
        set => Setting.enable = value;
    }

    // RVA: 0x1754074
    public override Material Operation => Context.materialFactory.Get("Sean/PostFX/FXAA");

    // RVA: 0x17540D8
    public override void Prepare()
    {
        base.Prepare();
        FXAASetting setting = Setting;
        int index = (int)setting.aaQuality;
        if (index < FxaaQualitySettings.presets.Length)
        {
            FxaaQualitySettings q = FxaaQualitySettings.presets[index];
            Operation.SetVector(Keys._QualitySettings, new Vector4(q.subpixelAliasingRemovalAmount,
                q.edgeDetectionThreshold, q.minimumRequiredLuminance, 0f));
        }
        if (index < FxaaConsoleSettings.presets.Length)
        {
            FxaaConsoleSettings c = FxaaConsoleSettings.presets[index];
            Operation.SetVector(Keys._ConsoleSettings, new Vector4(c.subpixelSpreadAmount,
                c.edgeSharpnessAmount, c.edgeDetectionThreshold, c.minimumRequiredLuminance));
        }
    }

    // RVA: 0x175433C
    public override void RenderImage()
    {
        if (Source == null || Destination == null) return;
        Graphics.Blit(Source.texture, Destination.texture, Operation, 0);
        base.RenderImage();
    }

    // RVA: 0x1754404
    public FXAAEffect() : base() { }
}

[System.Serializable] public class FXAASetting : PostEffectSetting<FXAASetting>
{
    public FXAAEffect.AAQuality aaQuality;   // 0x20

    // RVA: 0x17544D8
    public override string EffectName => "FXAA";

    // RVA: 0x1754520
    internal override void Interp(FXAASetting from, FXAASetting to, float t)
    {
        base.Interp(from, to, t);
    }

    // RVA: 0x1754598
    public override FXAASetting Clone() => base.Clone();

    // RVA: 0x17545E8
    internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
    {
        base.Interp(from, to, t);
        if (to is FXAASetting target) aaQuality = target.aaQuality;
    }

    // RVA: 0x17546A0
    public override int DebugStepCount => 0;

    // RVA: 0x17546A8
    public FXAASetting() : base()
    {
        aaQuality = FXAAEffect.AAQuality.Default;
    }
}
