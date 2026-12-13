// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GlitchSetting
//  来源：dump_model.json + IDA ARM64（smallbatch10.json）
// =============================================================================

using UnityEngine;

// 属性构造器 0x114EB7C
[System.Serializable, BindEffectRender(typeof(GlitchEffect))]
[CreateAssetMenu(fileName = "Glitch", menuName = "SeanPostProcessV2/PostFX/Glitch")]
public class GlitchSetting : PostEffectSetting<GlitchSetting>
{
    [Tooltip("Automatically activate/deactivate the effect randomly.")]
    public bool RandomActivation;                    // 0x20
    public Vector2 RandomEvery = new Vector2(1f, 2f);    // 0x24
    public Vector2 RandomDuration = new Vector2(1f, 2f); // 0x2C
    [Tooltip("Glitch type.")]
    public GlitchingMode Mode;                       // 0x34
    public InterferenceSettings SettingsInterferences = new InterferenceSettings(); // 0x38
    public TearingSettings SettingsTearing = new TearingSettings(); // 0x40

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
    public GlitchSetting() : base() { }
}
