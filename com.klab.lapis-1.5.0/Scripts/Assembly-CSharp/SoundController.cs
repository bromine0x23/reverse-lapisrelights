// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SoundController
//  UIController 音频事件转发：经 ScenarioKit.Sounds 调用 ScenarioSounds。
// =============================================================================

public class SoundController : UIController
{
    // RVA: 0x17D96DC
    public void Pause(string EventName)
    {
        Kit.Sounds.Pause(EventName);
    }

    // RVA: 0x17D9718
    public void Resume(string EventName)
    {
        Kit.Sounds.Resume(EventName);
    }

    // RVA: 0x17D9754
    public void Play(string EventName)
    {
        Kit.Sounds.Play(EventName);
    }

    // RVA: 0x17D9790
    public void StopAll(string EventName)
    {
        Kit.Sounds.StopAll();
    }

    // RVA: 0x17D97BC
    public void Stop(string EventName)
    {
        Kit.Sounds.Stop(EventName);
    }

    // RVA: 0x17D97F8
    public SoundController()
    {
    }
}
