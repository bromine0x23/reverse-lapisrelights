// Assembly-CSharp 1.5.0 — TypeDef 7365/7366，IDA ARM64
using UnityEngine;

public class GrayEffect : PostEffectRender<GraySetting>
{
    public override bool Enable
    {
        // RVA: 0x1805584
        get => GlobleEnable && Setting.enable;
        // RVA: 0x180560C
        set => Setting.enable = value;
    }

    // RVA: 0x180567C
    public override Material Operation => Context.materialFactory.Get("Hidden/gray");

    // RVA: 0x18056E0
    public override void RenderImage()
    {
        Operation.SetFloat("_Lerp", Setting.Lerp.value);
        Context.command.Blit(Source.texture, Destination.texture, Operation);
        base.RenderImage();
    }

    // RVA: 0x1805814
    public GrayEffect() : base() { }
}

// 属性构造器 0x114EC18
[System.Serializable, BindEffectRender(typeof(GrayEffect))]
[CreateAssetMenu(fileName = "Gray", menuName = "SeanPostProcessV2/PostFX/Gray")]
public class GraySetting : PostEffectSetting<GraySetting>
{
    // 属性构造器 0x1158CB0
    [InterpRange(0f, 1f), Tooltip("Lerp")]
    public InterpFloat Lerp = new InterpFloat(1f);

    // RVA: 0x1805864
    public override string EffectName => "Gray";

    // RVA: 0x18058AC
    public override GraySetting Clone()
    {
        // 0x1805930 写入第一个副本；0x1805938 恢复 this，0x180594C 再次克隆。
        GraySetting copy = base.Clone();
        copy.Lerp = new InterpFloat(Lerp.value);
        return base.Clone();
    }

    // RVA: 0x1805954
    internal override void Interp(PostEffectSetting from, PostEffectSetting to, float t)
    {
        base.Interp(from, to, t);
        var a = from as GraySetting;
        var b = to as GraySetting;
        Lerp.Interp(a.Lerp, b.Lerp, t);
    }

    // RVA: 0x1805A68
    public override int DebugStepCount => 0;

    // RVA: 0x1805A70
    public GraySetting() : base() { }
}
