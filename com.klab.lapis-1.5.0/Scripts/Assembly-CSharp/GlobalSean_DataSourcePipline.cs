// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  DataSourcePipline（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-core.json）
//  注意：Prepare 尚未还原，见方法注释。
// =============================================================================

using System.Text;
using SeanLib.PostProcessV2;
using UnityEngine;

public class DataSourcePipline : EffectRenderWithSetting<PiplineSetting>
{
    // RVA: 0x12CDB98
    public override bool Enable
    {
        get => true;
        // RVA: 0x12CDBA0
        set { }
    }

    // RVA: 0x12CDBA4
    public override PiplineSetting Setting => Context.setting.DataSource;

    // RVA: 0x12CDAE8
    public DataSourcePipline() : base() { }

    // RVA: 0x12CDB38
    public DataSourcePipline(SeanPostProcessContext context) : base(context) { }

    // RVA: 0x12CDBCC
    public override string SupportInfo()
    {
        var builder = new StringBuilder();
        builder.Append("ARGBHalf ");
        builder.Append(SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf));
        builder.Append(System.Environment.NewLine);
        builder.Append("DefaultHDR ");
        builder.Append(SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.DefaultHDR));
        builder.Append(System.Environment.NewLine);
        builder.Append("MRT ");
        builder.Append(SystemInfo.supportsMultisampledTextures);
        builder.Append(System.Environment.NewLine);
        return builder.ToString();
    }

    // RVA: 0x12CDD48
    public override void OnSettingChanged()
    {
        base.OnSettingChanged();
        PiplineSetting setting = Setting;
        // 0x12CDDB4：4→UnityPipline，2 与 1→ZBufferPipline，其余→UnityPipline。
        switch (setting.piplineType)
        {
            case PiplineType.ZBuffer:
            case PiplineType.Unity:
                Context.pipline = new ZBufferPipline();
                break;
            default:
                Context.pipline = new UnityPipline();
                break;
        }
        Context.pipline.OnSettingChanged(setting, Context);
    }

    // RVA: 0x12CE8D0
    public override void PostRender()
    {
        Context.pipline.PostRender();
    }

    // RVA: 0x12CE8FC
    public override void DebugRender()
    {
        base.DebugRender();
        Context.pipline.RenderDebug();
    }

    // RVA: 0x12CE93C
    public override void RenderImage()
    {
        Context.pipline.RenderImage();
        base.RenderImage();
    }

    // RVA: 0x12CE9AC
    public override void Release()
    {
        Context.pipline.Release();
    }

    // RVA: 0x12CDE68
    public override void Prepare()
    {
        float screenRatio = (float)Screen.width / Screen.height;
        PiplineSetting s = Setting;
        if (Mathf.Abs(screenRatio - s.ratio) > float.Epsilon)
        {
            s.ratio = screenRatio;
            s.Changed = true;
        }

        if (GlobleSetting.Resolution.width != 0 && GlobleSetting.Resolution.height != 0)
        {
            if (Context.height != GlobleSetting.Resolution.height
                || Context.width != GlobleSetting.Resolution.width)
            {
                Context.height = GlobleSetting.Resolution.height;
                Context.width = GlobleSetting.Resolution.width;
                s.Changed = true;
            }
        }
        else
        {
            Context.height = Screen.height;
            Context.width = Screen.width;
            s.Changed = true;
        }

        if (s.AntiAilas == AntiAilasing.fxaa)
        {
            PostEffectRender smaa = Context.process.PostFX.Find(e => e is BuiltinSMAA);
            if (smaa != null)
            {
                Context.process.PostFX.Remove(smaa);
                s.Changed = true;
            }
            if (!Context.process.PostFX.Exists(e => e is BuiltinFXAA))
                Context.process.PostFX.Add(new BuiltinFXAA());
        }
        else if (s.AntiAilas == AntiAilasing.smaa)
        {
            PostEffectRender fxaa = Context.process.PostFX.Find(e => e is BuiltinFXAA);
            if (fxaa != null)
            {
                Context.process.PostFX.Remove(fxaa);
                s.Changed = true;
            }
            if (!Context.process.PostFX.Exists(e => e is BuiltinSMAA))
                Context.process.PostFX.Add(new BuiltinSMAA());
        }
        else
        {
            PostEffectRender fxaa = Context.process.PostFX.Find(e => e is BuiltinFXAA);
            if (fxaa != null)
            {
                Context.process.PostFX.Remove(fxaa);
                s.Changed = true;
            }
            PostEffectRender smaa = Context.process.PostFX.Find(e => e is BuiltinSMAA);
            if (smaa != null)
            {
                Context.process.PostFX.Remove(smaa);
                s.Changed = true;
            }
        }

        Context.camera.nearClipPlane = s.CameraClipping.value.x;
        Context.camera.farClipPlane = s.CameraClipping.value.y;

        if (Context.pipline != null)
        {
            bool currentHDR = Context.pipline.CurrentHDR;
            if (GlobleSetting.HDR && s.AllowHDR.value != currentHDR) s.Changed = true;
        }

        base.Prepare();
        Context.pipline.Prepare(Setting, Context);
    }
}
