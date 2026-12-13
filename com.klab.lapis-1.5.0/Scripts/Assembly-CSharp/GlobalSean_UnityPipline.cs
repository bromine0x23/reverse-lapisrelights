// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UnityPipline（全局命名空间）
//  来源：dump_model.json + IDA ARM64（unity-pipeline.json）
// =============================================================================

using SeanLib.PostProcessV2;
using UnityEngine;

public class UnityPipline : Pipline
{
    // RVA: 0x24DFFC8
    public override Material Operation => context.materialFactory.Get("Sean/BuiltIn/DataSourceUnity");

    // RVA: 0x24E002C
    public override void OnSettingChanged(PiplineSetting setting, SeanPostProcessContext context)
    {
        base.OnSettingChanged(setting, context);
        Shader.EnableKeyword("SOURCE_UNITY");
    }

    // RVA: 0x24E00A0
    public override void Prepare(PiplineSetting setting, SeanPostProcessContext context)
    {
        base.Prepare(setting, context);
        // 0x24E0140：仅当目标纹理为空时再次写入 null，保留原始空操作分支。
        if (context.camera.targetTexture == null) context.camera.targetTexture = null;
        context.camera.allowHDR = CurrentHDR;
        if (setting.AllowMSAA != null) context.camera.allowMSAA = setting.AllowMSAA.value;
        context.camera.depthTextureMode = setting.depthTextureMode;
    }

    // RVA: 0x24E01C4
    public override void RenderImage()
    {
    }

    // RVA: 0x24E01C8
    public override void RenderDebug()
    {
    }

    // RVA: 0x24E01CC
    public UnityPipline() : base() { }

    public enum Passes
    {
        blit = 0,
        alpha = 1,
        depth = 2,
        normal = 3,
    }
}
