// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GlitchSetting
//  来源：dump_model.json + IDA ARM64（smallbatch10.json）
// =============================================================================

using UnityEngine;

public class GlitchSetting : PostEffectSetting<GlitchSetting>
{
    public bool RandomActivation;                    // 0x20
    public Vector2 RandomEvery;                      // 0x24
    public Vector2 RandomDuration;                   // 0x2C
    public GlitchingMode Mode;                       // 0x34
    public InterferenceSettings SettingsInterferences; // 0x38
    public TearingSettings SettingsTearing;          // 0x40

    // RVA: 0x1931DEC
    public override string EffectName
    {
        get { return "Glitch"; }
    }

    // RVA: 0x1931E34
    public override int DebugStepCount
    {
        get { return 0; }
    }

    // RVA: 0x1931E3C
    public GlitchSetting() : base()
    {
        RandomEvery = new Vector2(1f, 2f);
        RandomDuration = new Vector2(1f, 2f);
        SettingsInterferences = new InterferenceSettings();
        SettingsTearing = new TearingSettings();
    }
}
