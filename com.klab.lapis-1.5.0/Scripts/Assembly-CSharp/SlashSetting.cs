// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SlashSetting
//  斩击后处理设置：保存 grabPassStrength/distortionStrength/distortionTexture。
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class SlashSetting : PostEffectSetting<SlashSetting>
{
    public InterpFloat grabPassStrength;
    public InterpFloat distortionStrength;
    public Texture2D distortionTexture;

    // RVA: 0x17D7618
    public override string EffectName => "Slash";

    // RVA: 0x17D7660
    public override SlashSetting Clone()
    {
        SlashSetting clone = base.Clone();
        clone.grabPassStrength = new InterpFloat(grabPassStrength.value);
        clone.distortionStrength = new InterpFloat(distortionStrength.value);
        clone.distortionTexture = new Texture2D(1024, 1024);
        return clone;
    }

    // RVA: 0x17D7754
    internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
    {
        base.Interp(from, to, t);
    }

    // RVA: 0x17D775C
    public override int DebugStepCount => 0;

    // RVA: 0x17D7764
    public SlashSetting()
    {
        grabPassStrength = new InterpFloat(0.1f);
        distortionStrength = new InterpFloat(0.1f);
        distortionTexture = new Texture2D(1024, 1024);
    }
}
