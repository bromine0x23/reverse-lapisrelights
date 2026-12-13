// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FinalCompose（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-core.json）
// =============================================================================

using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
using UnityEngine.Rendering;

public class FinalCompose : EffectRenderWithSetting<PiplineSetting>
{
    public static class Keys
    {
        public static readonly int _BlurTex;
        public static readonly int _BlurDistance;
        public static readonly int _BloomTex;
        public static readonly int _DepthOfFieldCoc;
        public static readonly int _LutTex;
        public static readonly int _Brightness_Contrast_Gamma;
        public static readonly int _Coeffs;
        public static readonly int _VignetteTex;
        public static readonly int _GlowTex;

        // RVA: 0x1754D70
        static Keys()
        {
            _BlurTex = Shader.PropertyToID("_BlurTex");
            _BlurDistance = Shader.PropertyToID("_BlurDistance");
            _BloomTex = Shader.PropertyToID("_BloomTex");
            _DepthOfFieldCoc = Shader.PropertyToID("_DepthOfFieldCoc");
            _LutTex = Shader.PropertyToID("_LutTex");
            _Brightness_Contrast_Gamma = Shader.PropertyToID("_BCG");
            _Coeffs = Shader.PropertyToID("_Coeffs");
            _VignetteTex = Shader.PropertyToID("_VignetteTex");
            _GlowTex = Shader.PropertyToID("_GlowTex");
        }
    }

    public RenderTextureManager.RenderTextureReference ComposeFinnal;   // 0x18

    // RVA: 0x175482C
    public Material composeMat => Context.materialFactory.Get("Hidden/Sean/BuiltIn/FinalCompose");

    // RVA: 0x1754D48
    public override PiplineSetting Setting => Context.setting.DataSource;

    // RVA: 0x1754D3C
    public override bool Enable
    {
        get => true;
        // RVA: 0x1754D44
        set { }
    }

    // RVA: 0x17547DC
    public FinalCompose() : base() { }

    // RVA: 0x1754890
    public FinalCompose(SeanPostProcessContext context) : base(context) { }

    // RVA: 0x17548F0
    public void ActiveBuiltinFX(string keyword, bool active)
    {
        if (string.IsNullOrEmpty(keyword)) return;
        Material material = composeMat;
        if (active) material.EnableKeyword(keyword);
        else material.DisableKeyword(keyword);
    }

    // RVA: 0x1754CD0
    public override void Release()
    {
        RenderTextureManager.RenderTextureReference reference = ComposeFinnal;
        if (reference == null) return;
        Context.renderTextureFactory.Release(reference, KeyWords);
        ComposeFinnal = null;
    }

    // RVA: 0x1754968
    public override void Prepare()
    {
        base.Prepare();
        bool anyEnabled = false;
        foreach (var effect in Context.process.PostFX)
        {
            if (effect.Enable)
            {
                anyEnabled = true;
                break;
            }
        }
        if (anyEnabled || Context.process.forceRenderTexture)
        {
            if (ComposeFinnal == null)
            {
                ComposeFinnal = Context.renderTextureFactory.Get("ComposeFinnal",
                    Screen.width, Screen.height);
                ComposeFinnal.belongTo = KeyWords;
            }
        }
        else
        {
            // 0x1754B0C / klass 偏移 0x290 为 vtable 第 22 项 Release。
            Release();
        }
    }

    // RVA: 0x1754B58
    public override void RenderImage()
    {
        base.RenderImage();
        if (Context.interrupted) return;
        ZBufferPipline pipline = Context.pipline as ZBufferPipline;
        if (ComposeFinnal != null)
        {
            Context.command.Blit(pipline.Color.texture, ComposeFinnal.texture, composeMat, 0);
            Context.Last = ComposeFinnal;
        }
        else
        {
            Context.command.Blit(pipline.Color.texture, (BuiltinRenderTextureType)0, composeMat, 0);
        }
    }

    public enum Passes
    {
        Uber = 0,
        COLORADJUST_DEBUG = 1,
        TONEMAPPING_DEBUG = 2,
    }
}
