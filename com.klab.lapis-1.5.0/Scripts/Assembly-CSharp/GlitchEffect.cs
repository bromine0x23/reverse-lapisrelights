// Assembly-CSharp 1.5.0 — TypeDef 7360，IDA ARM64
using UnityEngine;

public class GlitchEffect : PostEffectRender<GlitchSetting>
{
    protected bool m_Activated = true;
    protected float m_EveryTimer;
    protected float m_EveryTimerEnd;
    protected float m_DurationTimer;
    protected float m_DurationTimerEnd;

    public override bool Enable
    {
        // RVA: 0x19316D4
        get => GlobleEnable && Setting.enable;
        // RVA: 0x193175C
        set => Setting.enable = value;
    }

    // RVA: 0x19317CC
    public override Material Operation => Context.materialFactory.Get("Hidden/Colorful/Glitch");

    // RVA: 0x1931830
    public override void Prepare()
    {
        base.Prepare();
        // 0x19318B4 在检查 RandomActivation 之前就重新采样。
        m_DurationTimerEnd = Random.Range(Setting.RandomDuration.x, Setting.RandomDuration.y);
        if (!Setting.RandomActivation) return;

        if (m_Activated)
        {
            m_DurationTimer += Time.deltaTime;
            if (m_DurationTimer >= m_DurationTimerEnd)
            {
                m_DurationTimer = 0f;
                m_Activated = false;
                m_EveryTimerEnd = Random.Range(Setting.RandomEvery.x, Setting.RandomEvery.y);
            }
        }
        else
        {
            m_EveryTimer += Time.deltaTime;
            if (m_EveryTimer >= m_EveryTimerEnd)
            {
                m_EveryTimer = 0f;
                m_Activated = true;
                m_DurationTimerEnd = Random.Range(Setting.RandomDuration.x, Setting.RandomDuration.y);
            }
        }
    }

    // RVA: 0x19319B8
    public override void RenderImage()
    {
        if (!m_Activated)
        {
            Destination = Source;
            return;
        }

        if (Setting.Mode == GlitchingMode.Interferences)
        {
            DoInterferences(Source.texture, Destination.texture, Setting.SettingsInterferences);
        }
        else if (Setting.Mode == GlitchingMode.Tearing)
        {
            DoTearing(Source.texture, Destination.texture, Setting.SettingsTearing);
        }
        base.RenderImage();
    }

    // RVA: 0x1931AF4
    protected virtual void DoInterferences(RenderTexture source, RenderTexture destination,
        InterferenceSettings settings)
    {
        Operation.SetVector("_Params", new Vector3(settings.Speed, settings.Density, settings.MaxDisplacement));
        Context.command.Blit(source, destination, Operation, 0);
    }

    // RVA: 0x1931C44
    protected virtual void DoTearing(RenderTexture source, RenderTexture destination, TearingSettings settings)
    {
        Operation.SetVector("_Params", new Vector4(settings.Speed, settings.Intensity,
            settings.MaxDisplacement, settings.YuvOffset));
        int pass = 1 + (settings.AllowFlipping ? 1 : 0) + (settings.YuvColorBleeding ? 2 : 0);
        Context.command.Blit(source, destination, Operation, pass);
    }

    // RVA: 0x1931D94
    public GlitchEffect() : base() { }
}
