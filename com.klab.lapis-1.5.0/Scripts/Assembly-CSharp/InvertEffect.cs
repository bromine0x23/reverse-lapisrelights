// Assembly-CSharp 1.5.0 — TypeDef 7367/7368，IDA ARM64
using UnityEngine;

public class InvertEffect : PostEffectRender<InvertSetting>
{
    public override bool Enable
    {
        // RVA: 0x1763898
        get => GlobleEnable && Setting.enable;
        // RVA: 0x1763920
        set => Setting.enable = value;
    }

    // RVA: 0x1763990
    public override Material Operation => Context.materialFactory.Get("Hidden/invert");

    // RVA: 0x17639F4
    public override void RenderImage()
    {
        Context.command.Blit(Source.texture, Destination.texture, Operation);
        base.RenderImage();
    }

    // RVA: 0x1763AD0
    public InvertEffect() : base() { }
}

// 属性构造器 0x114ECB4
[System.Serializable, BindEffectRender(typeof(InvertEffect))]
[CreateAssetMenu(fileName = "Invert", menuName = "SeanPostProcessV2/PostFX/Invert")]
public class InvertSetting : PostEffectSetting<InvertSetting>
{
    // RVA: 0x1763B20
    public override string EffectName => "Invert";

    // RVA: 0x1763B68
    public override InvertSetting Clone() => base.Clone();

    // RVA: 0x1763BB8
    internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
    {
        base.Interp(from, to, t);
    }

    // RVA: 0x1763BC0
    public override int DebugStepCount => 0;

    // RVA: 0x1763BC8
    public InvertSetting() : base() { }
}
