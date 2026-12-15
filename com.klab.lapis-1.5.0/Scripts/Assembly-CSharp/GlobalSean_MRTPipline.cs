// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  MRTPipline（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-pipelines.json）
// =============================================================================

using System.Collections.Generic;
using SeanLib.PostProcessV2;
using SeanLib.PostProcessV2.Tools;
using UnityEngine;
using UnityEngine.Rendering;

public class MRTPipline : Pipline
{
    protected RenderTextureManager.RenderTextureReference Color;         // 0x30
    protected RenderTextureManager.RenderTextureReference ColorHDR;      // 0x38
    protected RenderTextureManager.RenderTextureReference DepthZBuffer;  // 0x40
    private CommandBuffer clearColorHDR;                                 // 0x48

    // RVA: 0x1F84AB0
    public override Material Operation => context.materialFactory.Get("Sean/BuiltIn/DataSourceMRT");

    // RVA: 0x1F84CFC
    public override void OnSettingChanged(PiplineSetting setting, SeanPostProcessContext context)
    {
        base.OnSettingChanged(setting, context);
        Shader.DisableKeyword("MRT_COLORHDR");
        Shader.EnableKeyword("SOURCE_MRT");
        if (Application.isPlaying && QualitySettings.antiAliasing != 0)
            QualitySettings.antiAliasing = 0;
        if (context == null) return;

        context.camera.allowMSAA = false;
        context.camera.allowHDR = false;

        Color = context.renderTextureFactory.Get("_ColorTexture", context.width, context.height);
        Color.belongTo = "MRT";

        DepthZBuffer = context.renderTextureFactory.Get("_DepthTexture", context.width, context.height,
            10, RenderTextureFormat.Depth);
        DepthZBuffer.belongTo = "MRT";
        Shader.SetGlobalTexture(Shader.PropertyToID("_DepthTexture"), DepthZBuffer.texture);

        var buffers = new List<RenderBuffer> { Color.texture.colorBuffer };
        if ((setting.MRTTexture & MRTDataTexture.ColorHDR) != 0)
        {
            Shader.EnableKeyword("MRT_COLORHDR");
            ColorHDR = context.renderTextureFactory.Get("_ColorHDRTexture", context.width, context.height);
            ColorHDR.belongTo = "MRT";
            buffers.Add(ColorHDR.texture.colorBuffer);
            clearColorHDR.SetRenderTarget(ColorHDR.texture);
            clearColorHDR.ClearRenderTarget(false, true, UnityEngine.Color.clear);
            context.camera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, clearColorHDR);
        }
        context.camera.SetTargetBuffers(buffers.ToArray(), DepthZBuffer.texture.depthBuffer);
    }

    // RVA: 0x1F85084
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
                Graphics.Blit(context.source.texture, (RenderTexture)null, Operation, 1);
                return;
            case 3:
                if (ColorHDR == null) return;
                Graphics.Blit(ColorHDR.texture, (RenderTexture)null);
                return;
        }
    }

    // RVA: 0x1F851BC
    public override void Prepare(PiplineSetting setting, SeanPostProcessContext context)
    {
        base.Prepare(setting, context);
    }

    // RVA: 0x1F851C4
    public override void PostRender()
    {
        base.PostRender();
    }

    // RVA: 0x1F851CC
    public override void RenderImage()
    {
    }

    // RVA: 0x1F851D0
    public override void Release()
    {
        base.Release();
        if (Color != null)
        {
            context.renderTextureFactory.Release(Color, "MRT");
            Color = null;
        }
        if (ColorHDR != null)
        {
            context.renderTextureFactory.Release(ColorHDR, "MRT");
            // 0x1F8521C 仍写入 0x30：保留原始重复赋值。
            Color = null;
        }
        if (DepthZBuffer != null)
        {
            context.renderTextureFactory.Release(DepthZBuffer, "MRT");
            DepthZBuffer = null;
        }
        Shader.DisableKeyword("MRT_COLORHDR");
        context.camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, clearColorHDR);
    }

    // RVA: 0x1F852E0
    public MRTPipline() : base()
    {
        clearColorHDR = new CommandBuffer { name = "clearColorHDR" };
    }

    public enum Passes
    {
        blit = 0,
        decodeDepth = 1
    }

    public static class Keys
    {
        public const string KeyWords = "MRT";
        public const string KW_MRT_COLORHDR = "MRT_COLORHDR";
    }
}
