// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FXAA 预设（全局命名空间）
//  来源：dump_model.json + IDA ARM64（postfx-pipelines.json，cctor 0x1A372BC / 0x1A371E0）
// =============================================================================

[System.Serializable] public struct FxaaQualitySettings
{
    public float subpixelAliasingRemovalAmount;
    public float edgeDetectionThreshold;
    public float minimumRequiredLuminance;
    public static FxaaQualitySettings[] presets;

    // RVA: 0x1A372BC
    static FxaaQualitySettings()
    {
        presets = new FxaaQualitySettings[5];
        presets[0].subpixelAliasingRemovalAmount = 0f;
        presets[0].edgeDetectionThreshold = 0.333f;
        presets[0].minimumRequiredLuminance = 0.0833f;
        presets[1].subpixelAliasingRemovalAmount = 0.25f;
        presets[1].edgeDetectionThreshold = 0.25f;
        presets[1].minimumRequiredLuminance = 0.0833f;
        presets[2].subpixelAliasingRemovalAmount = 0.75f;
        presets[2].edgeDetectionThreshold = 0.166f;
        presets[2].minimumRequiredLuminance = 0.0833f;
        presets[3].subpixelAliasingRemovalAmount = 1f;
        presets[3].edgeDetectionThreshold = 0.125f;
        presets[3].minimumRequiredLuminance = 0.0625f;
        presets[4].subpixelAliasingRemovalAmount = 1f;
        presets[4].edgeDetectionThreshold = 0.063f;
        presets[4].minimumRequiredLuminance = 0.0312f;
    }
}

[System.Serializable] public struct FxaaConsoleSettings
{
    public float subpixelSpreadAmount;
    public float edgeSharpnessAmount;
    public float edgeDetectionThreshold;
    public float minimumRequiredLuminance;
    public static FxaaConsoleSettings[] presets;

    // RVA: 0x1A371E0
    static FxaaConsoleSettings()
    {
        presets = new FxaaConsoleSettings[5];
        presets[0].subpixelSpreadAmount = 0.33f;
        presets[0].edgeSharpnessAmount = 8f;
        presets[0].edgeDetectionThreshold = 0.25f;
        presets[0].minimumRequiredLuminance = 0.06f;
        presets[1].subpixelSpreadAmount = 0.33f;
        presets[1].edgeSharpnessAmount = 8f;
        presets[1].edgeDetectionThreshold = 0.125f;
        presets[1].minimumRequiredLuminance = 0.06f;
        presets[2].subpixelSpreadAmount = 0.5f;
        presets[2].edgeSharpnessAmount = 8f;
        presets[2].edgeDetectionThreshold = 0.125f;
        presets[2].minimumRequiredLuminance = 0.05f;
        presets[3].subpixelSpreadAmount = 0.5f;
        presets[3].edgeSharpnessAmount = 4f;
        presets[3].edgeDetectionThreshold = 0.125f;
        presets[3].minimumRequiredLuminance = 0.04f;
        presets[4].subpixelSpreadAmount = 0.5f;
        presets[4].edgeSharpnessAmount = 2f;
        presets[4].edgeDetectionThreshold = 0.125f;
        presets[4].minimumRequiredLuminance = 0.04f;
    }
}
