// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SMAAEffect / SMAASetting / BuiltinSMAA（全局命名空间）
//  来源：dump_model.json + IDA ARM64（smaa.json）
//  注意：BuiltinSMAA.RenderImage 尚未还原。
// =============================================================================

using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;

[System.Serializable] public struct SMAAQualitySettings
{
    public int passes;       // 0x0
    public int renderState;  // 0x4
    public static SMAAQualitySettings[] presets;

    // RVA: 0x1B76F20
    static SMAAQualitySettings()
    {
        presets = new SMAAQualitySettings[3];
        presets[0] = new SMAAQualitySettings { passes = 1, renderState = 3 };
        presets[1] = new SMAAQualitySettings { passes = 1, renderState = 2 };
        presets[2] = new SMAAQualitySettings { passes = 1, renderState = 1 };
    }
}

public class SMAAEffect : PostEffectRender<SMAASetting>
{
    public enum AAQuality
    {
        Default = 0,
        SecondPass = 1,
        FirstPass = 2,
    }

    // RVA: 0x1B76D2C
    public override string KeyWords => "AntiAliasing";

    public override bool Enable
    {
        // RVA: 0x1B76D74
        get => GlobleEnable && Setting.enable;
        // RVA: 0x1B76DFC
        set => Setting.enable = value;
    }

    // RVA: 0x1B76E6C
    public override Material Operation => Context.materialFactory.Get("Sean/PostFX/SMAAshader");

    // RVA: 0x1B76ED0
    public SMAAEffect() : base() { }
}

[System.Serializable] public class SMAASetting : PostEffectSetting<SMAASetting>
{
    public SMAAEffect.AAQuality aaQuality;   // 0x20

    // RVA: 0x1B76FD0
    public override string EffectName => "SMAA";

    // RVA: 0x1B77018
    internal override void Interp(SMAASetting from, SMAASetting to, float t)
    {
        base.Interp(from, to, t);
    }

    // RVA: 0x1B77090
    public override SMAASetting Clone() => base.Clone();

    // RVA: 0x1B770E0
    internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
    {
        base.Interp(from, to, t);
        if (to is SMAASetting target) aaQuality = target.aaQuality;
    }

    // RVA: 0x1B77198
    public override int DebugStepCount => 0;

    // RVA: 0x1B771A0
    public SMAASetting() : base() { }
}

public class BuiltinSMAA : SMAAEffect
{
    private AreaTexture areaTexture;    // 0x30
    private SearchTexture searchTexture; // 0x38
    private int rt1;                    // 0x40
    private int rt2;                    // 0x44

    public override bool Enable
    {
        // RVA: 0x19A29D8
        get => base.Enable;
        // RVA: 0x19A29E8
        set { }
    }

    // RVA: 0x19A29EC
    public override void Prepare()
    {
        if (areaTexture == null) areaTexture = new AreaTexture();
        if (searchTexture == null) searchTexture = new SearchTexture();
    }

    // RVA: 0x19A2A7C
    public override void RenderImage()
    {
        if (!Enable)
        {
            Destination = Source;
            return;
        }

        SMAAQualitySettings quality = SMAAQualitySettings.presets[(int)Setting.aaQuality];
        var metrics = new Vector4(1f / Screen.width, 1f / Screen.height, Screen.width, Screen.height);

        if (quality.renderState == 1)
        {
            Context.command.Blit(Source.texture, Destination.texture, Operation, 0);
            return;
        }
        if (quality.renderState < 2)
        {
            Destination = Source;
            return;
        }

        Material op = Operation;
        op.SetTexture("areaTex", areaTexture.alphaTex);
        op.SetTexture("luminTex", areaTexture.luminTex);
        op.SetTexture("searchTex", searchTexture.alphaTex);
        op.SetVector("SMAA_RT_METRICS", metrics);

        if (quality.renderState == 2)
        {
            Context.command.GetTemporaryRT(rt1, Screen.width, Screen.height, 0, FilterMode.Bilinear);
            Context.command.Blit(Source.texture, rt1, op, 0);
            Context.command.Blit(rt1, Destination.texture, op, 1);
            Context.command.ReleaseTemporaryRT(rt1);
            return;
        }

        // renderState == 3：0x19A2E7C 处第二次写入 SMAA_RT_METRICS，按原样保留。
        op.SetTexture("_SrcTex", Source.texture);
        op.SetVector("SMAA_RT_METRICS", metrics);

        Context.command.GetTemporaryRT(rt1, Screen.width, Screen.height, 0, FilterMode.Bilinear);
        Context.command.SetRenderTarget(rt1);
        Context.command.ClearRenderTarget(false, true, Color.clear);
        Context.command.Blit(Source.texture, rt1, op, 0);

        Context.command.GetTemporaryRT(rt2, Screen.width, Screen.height, 0, FilterMode.Bilinear);
        Context.command.SetRenderTarget(rt2);
        Context.command.ClearRenderTarget(false, true, Color.clear);
        Context.command.Blit(rt1, rt2, op, 1);
        Context.command.Blit(rt2, Destination.texture, op, 2);

        Context.command.ReleaseTemporaryRT(rt1);
        Context.command.ReleaseTemporaryRT(rt2);
    }

    // RVA: 0x19A31CC
    public BuiltinSMAA() : base()
    {
        rt1 = Shader.PropertyToID("SMAArt1");
        rt2 = Shader.PropertyToID("SMAArt2");
    }
}
