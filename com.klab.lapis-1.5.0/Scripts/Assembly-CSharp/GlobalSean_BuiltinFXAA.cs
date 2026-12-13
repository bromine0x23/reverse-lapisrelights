// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BuiltinFXAA（全局命名空间）
//  来源：dump_model.json + IDA ARM64（builtin-fxaa.json）
// =============================================================================

using UnityEngine;

public class BuiltinFXAA : FXAAEffect
{
    public override bool Enable
    {
        // RVA: 0x19A26E0
        get => base.Enable;
        // RVA: 0x19A26F0
        set { }
    }

    // RVA: 0x19A26F4
    public override void Prepare()
    {
        const int index = 2;
        FxaaQualitySettings quality = FxaaQualitySettings.presets[index];
        Operation.SetVector(Keys._QualitySettings, new Vector3(quality.subpixelAliasingRemovalAmount,
            quality.edgeDetectionThreshold, quality.minimumRequiredLuminance));
        FxaaConsoleSettings console = FxaaConsoleSettings.presets[index];
        Operation.SetVector(Keys._ConsoleSettings, new Vector4(console.subpixelSpreadAmount,
            console.edgeSharpnessAmount, console.edgeDetectionThreshold, console.minimumRequiredLuminance));
    }

    // RVA: 0x19A2908
    public override void RenderImage()
    {
        if (!Enable)
        {
            Destination = Source;
            return;
        }
        Context.command.Blit(Source.texture, Destination.texture, Operation, 0);
    }

    // RVA: 0x19A29D0
    public BuiltinFXAA() : base() { }
}
