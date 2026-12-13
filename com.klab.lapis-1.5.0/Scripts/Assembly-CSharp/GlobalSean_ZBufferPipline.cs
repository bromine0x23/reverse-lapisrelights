// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ZBufferPipline（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-pipelines.json）
// =============================================================================

using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
using UnityEngine.Rendering;

public class ZBufferPipline : Pipline
{
    public RenderTextureManager.RenderTextureReference Color;         // 0x30
    public RenderTextureManager.RenderTextureReference DepthZBuffer;  // 0x38

    // RVA: 0x2C77568
    public override Material Operation => context.materialFactory.Get("Sean/BuiltIn/DataSourceZBuffer");

    // RVA: 0x2C775CC
    public override void OnSettingChanged(PiplineSetting setting, SeanPostProcessContext context)
    {
        base.OnSettingChanged(setting, context);
        Shader.EnableKeyword("SOURCE_ZBUFFER");
        if (Application.isPlaying && QualitySettings.antiAliasing != 0)
            QualitySettings.antiAliasing = 0;
        if (context == null) return;

        context.camera.allowMSAA = false;
        context.camera.allowHDR = CurrentHDR;

        Color = context.renderTextureFactory.Get("_ColorTexture", context.width, context.height, 0,
            CurrentHDR ? context.GetHDRFormat() : RenderTextureFormat.Default);
        DepthZBuffer = context.renderTextureFactory.Get("_DepthTexture", context.width, context.height,
            18, RenderTextureFormat.Depth);
        Color.belongTo = "ZBuffer";
        DepthZBuffer.belongTo = "ZBuffer";
        context.camera.SetTargetBuffers(Color.texture.colorBuffer, DepthZBuffer.texture.depthBuffer);
    }

    // RVA: 0x2C777D4
    public override void Prepare(PiplineSetting setting, SeanPostProcessContext context)
    {
        base.Prepare(setting, context);
        if (DepthZBuffer != null && DepthZBuffer.texture != null)
            Shader.SetGlobalTexture(Shader.PropertyToID("_DepthTexture"), DepthZBuffer.texture);
    }

    // RVA: 0x2C778AC
    public override void Release()
    {
        base.Release();
        if (Color != null)
        {
            context.renderTextureFactory.Release(Color, "ZBuffer");
            Color = null;
        }
        if (DepthZBuffer != null)
        {
            context.renderTextureFactory.Release(DepthZBuffer, "ZBuffer");
            DepthZBuffer = null;
        }
        if (context.camera.targetTexture == null)
            context.camera.targetTexture = null;
    }

    // RVA: 0x2C779D4
    public override void RenderImage()
    {
        context.Last = Color;
    }

    // RVA: 0x2C779F4
    public override void RenderDebug()
    {
        if (setting == null) return;
        switch (setting.debugShow)
        {
            case 1:
                if (Color == null) return;
                Graphics.Blit(Color.texture, (RenderTexture)null);
                return;
            case 2:
                // [推断] 元数据 DLL 缺 Blit(Texture, Material, int)，以空目标表述同一调用。
                Graphics.Blit(context.source.texture, (RenderTexture)null, Operation, 2);
                return;
        }
    }

    // RVA: 0x2C77B18
    public ZBufferPipline() : base() { }

    public static class Keys
    {
        public const string KeyWords = "ZBuffer";
    }

    public enum Passes
    {
        blit = 0,
        encodeDepth = 1,
        decodeDepth = 2,
    }
}
