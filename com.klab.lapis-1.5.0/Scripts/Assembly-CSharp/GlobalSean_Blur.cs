// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Blur / Blur.Keys（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-pipelines.json / blur-keys.json）
//  注意：RenderImage / OnSettingChanged / Prepare / Release 尚未还原，见各方法注释。
// =============================================================================

using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;

public class Blur : EffectRenderWithSetting<BlurSetting>
{
    public static class Keys
    {
        public const string _BlurTex = "Blur_Final";
        public const string _CocTex = "DOF_COC";
        public static readonly int vert_Offset;
        public const string GrainyParams = "_Params";
        public const string DofParams = "_CurveParams";

        // RVA: 0x199F778
        static Keys()
        {
            vert_Offset = Shader.PropertyToID("vert_Offset");
        }
    }

    public RenderTextureManager.RenderTextureReference Blur_Final;   // 0x18
    private float focalDistance;                                     // 0x20
    public RenderTextureManager.RenderTextureReference COC;          // 0x28
    private int rt1;                                                 // 0x30
    private int rt2;                                                 // 0x34

    // RVA: 0x199DEA0
    public override BlurSetting Setting => Context.setting.Blur;

    // RVA: 0x199DEC8
    public override string KeyWords => "BLUR";

    public override bool Enable
    {
        // RVA: 0x199DF10
        get => GlobleEnable && Setting.enable;
        // RVA: 0x199DF70
        set => Setting.enable = value;
    }

    // RVA: 0x199DFB0
    public Blur() : base()
    {
        focalDistance = 10f;
        rt1 = Shader.PropertyToID("r1");
        rt2 = Shader.PropertyToID("r2");
    }

    // RVA: 0x199E038
    public Blur(SeanPostProcessContext context) : base(context)
    {
        focalDistance = 10f;
        rt1 = Shader.PropertyToID("r1");
        rt2 = Shader.PropertyToID("r2");
    }

    // RVA: 0x199E0D0
    private float FocalDistance01(float worldDist)
    {
        Camera camera = Context.camera;
        float near = camera.nearClipPlane;
        Vector3 point = camera.transform.position
            + camera.transform.forward * (worldDist - near);
        Vector3 viewport = camera.WorldToViewportPoint(point);
        return viewport.z / (camera.farClipPlane - camera.nearClipPlane);
    }

    // RVA: 0x199E6C0
    private Material Operation => Context.materialFactory.Get("Hidden/Sean/BuiltIn/Blur");

    // RVA: 0x199E724
    private Material DofOperation => Context.materialFactory.Get("Hidden/Sean/BuiltIn/DepthOfFiled");

    // RVA: 0x199F670
    public override void DebugRender()
    {
        base.DebugRender();
        if (Setting.debugShow == 1)
        {
            if (Blur_Final != null)
                Graphics.Blit(Blur_Final.texture, (RenderTexture)null);
        }
        else if (Setting.debugShow == 2)
        {
            if (COC != null) Graphics.Blit(COC.texture, (RenderTexture)null);
        }
    }

    // RVA: 0x199E254
    public override void OnSettingChanged()
    {
        base.OnSettingChanged();
        BlurSetting setting = Setting;
        int width = Context.width / 2;
        int height = Context.height / 2;
        Blur_Final = Context.renderTextureFactory.Get(Keys._BlurTex, width, height);
        Blur_Final.belongTo = KeyWords;
        if (setting.blurType == BlurSetting.BlurType.depthOfField)
        {
            COC = Context.renderTextureFactory.Get(Keys._CocTex, width, height);
            COC.belongTo = KeyWords;
        }
    }

    // RVA: 0x199E3EC
    public override void Prepare()
    {
        base.Prepare();
        BlurSetting setting = Setting;
        if (setting.blurType == BlurSetting.BlurType.depthOfField)
        {
            Transform focus = setting.DofFocal.Resolve<Transform>();
            if (focus != null)
            {
                Vector3 viewport = Context.camera.WorldToViewportPoint(focus.position);
                focalDistance = viewport.z / Context.camera.farClipPlane;
                return;
            }
        }
        focalDistance = FocalDistance01(setting.focalLength.value);
    }

    // RVA: 0x199E580
    public override void Release()
    {
        base.Release();
        if (Blur_Final != null)
        {
            Context.renderTextureFactory.Release(Blur_Final, KeyWords);
            Blur_Final = null;
        }
        if (COC != null)
        {
            Context.renderTextureFactory.Release(COC, KeyWords);
            Context.FinnalCompose.composeMat.SetTexture(FinalCompose.Keys._DepthOfFieldCoc, null);
            COC = null;
        }
    }

    // RVA: 0x199E788
    public override void RenderImage()
    {
        BlurSetting setting = Setting;
        float size = setting.BlurSize.value;
        int width = Mathf.FloorToInt((float)Context.width / Mathf.Min(2f, size));
        int height = Mathf.FloorToInt((float)Context.height / Mathf.Min(2f, size));
        Context.command.GetTemporaryRT(rt1, width, height, 0);
        Context.command.GetTemporaryRT(rt2, width, height, 0);

        switch (setting.blurType)
        {
            case BlurSetting.BlurType.simple:
            {
                Material op = Operation;
                op.SetFloat(Keys.vert_Offset, setting.BlurDistance.value);
                Context.command.Blit(Context.Last.texture, rt1, op, 0);
                Context.command.Blit(rt1, rt2, op, 0);
                for (int i = 0; i < Mathf.Max(3f, setting.BlurLevel.value) * 0.5f + 1f; i++)
                {
                    Context.command.Blit(rt2, rt1, op, 0);
                    Context.command.Blit(rt1, rt2, op, 0);
                }
                Context.command.Blit(rt2, Blur_Final.texture);
                break;
            }
            case BlurSetting.BlurType.gaussian:
            {
                Material op = Operation;
                op.SetFloat(Keys.vert_Offset, setting.BlurDistance.value);
                Context.command.Blit(Context.Last.texture, rt1, op, 1);
                Context.command.Blit(rt1, rt2, op, 1);
                for (int i = 1; i < Mathf.Max(3f, setting.BlurLevel.value) * 0.5f + 1f; i++)
                {
                    Context.command.Blit(rt2, rt1, op, 1);
                    Context.command.Blit(rt1, rt2, op, 1);
                }
                Context.command.Blit(rt2, Blur_Final.texture);
                break;
            }
            case BlurSetting.BlurType.grainy:
            {
                Material op = Operation;
                op.SetVector(Keys.GrainyParams, new Vector2(
                    setting.BlurSize.value * setting.BlurSize.value * 0.5f,
                    setting.BlurLevel.value * setting.BlurLevel.value));
                Context.command.Blit(Context.Last.texture, Blur_Final.texture, op, 3);
                break;
            }
            case BlurSetting.BlurType.depthOfField:
            {
                Material dof = DofOperation;
                dof.SetVector(Keys.DofParams, new Vector4(1f, setting.focalSize.value,
                    setting.aperture.value / 10f, focalDistance));
                Context.command.Blit(Context.Last.texture, COC.texture, dof, 0);

                Context.FinnalCompose.composeMat.SetTexture(
                    FinalCompose.Keys._DepthOfFieldCoc, COC.texture);
                Material op = Operation;
                op.SetTexture(FinalCompose.Keys._DepthOfFieldCoc, COC.texture);
                op.SetFloat(Keys.vert_Offset, setting.BlurDistance.value);
                Context.command.Blit(Context.Last.texture, rt1, op, 4);
                Context.command.Blit(rt1, rt2, op, 4);
                for (int i = 1; i < Mathf.Max(3f, setting.BlurLevel.value) * 0.5f + 1f; i++)
                {
                    Context.command.Blit(rt2, rt1, op, 4);
                    Context.command.Blit(rt1, rt2, op, 4);
                }
                Context.command.Blit(rt2, Blur_Final.texture);
                break;
            }
        }

        Context.FinnalCompose.composeMat.SetTexture(FinalCompose.Keys._BlurTex, Blur_Final.texture);
        Context.command.ReleaseTemporaryRT(rt1);
        Context.command.ReleaseTemporaryRT(rt2);
        base.RenderImage();
    }

    public enum Passes
    {
        SimpleBlur = 0,
        GaussianBlur = 1,
        GaussianDirectionBlur = 2,
        Grainy = 3,
        Hexagon = 4,
    }

    public enum DofPasses
    {
        CaptureCoc = 0,
    }
}
