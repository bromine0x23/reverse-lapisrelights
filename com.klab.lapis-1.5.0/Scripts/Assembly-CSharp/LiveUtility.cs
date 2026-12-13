// Assembly-CSharp 1.5.0 — TypeDef 7171，IDA ARM64
using Oz.ActorModule;
using Oz.Framework.SoundModule;
using Oz.Timeline;
using UnityEngine;

public class LiveUtility : MonoBehaviour
{
    private string eventName;
    private uint playingID;
    private Timeline timeline;
    private bool bPauseLive = true; // .ctor RVA: 0x133BB2C

    // RVA: 0x133B8D4 / 0x133B8DC
    public float time { get; private set; }

    // RVA: 0x133B8E4
    private void Update()
    {
        if (!bPauseLive)
        {
            Evaluate();
        }
    }

    // RVA: 0x133B8F4
    private void Evaluate()
    {
        SoundManager.GetSourcePlayPosition(playingID, out int position);
        time = position / 1000f;
        timeline.time = time;
        timeline.Evaluate();
    }

    // RVA: 0x133B964
    public void Init(string eventName, Timeline timeline)
    {
        this.eventName = eventName;
        this.timeline = timeline;
    }

    // RVA: 0x133B970
    public void Play()
    {
        time = 0f;
        bPauseLive = false;
        playingID = SoundManager.PostEvent(eventName, null, 0x100001, EventCallback, null);
    }

    // RVA: 0x133BA14 — ARM64 未读取 lipSyncActors。
    public void PlayWithLipSync(Actor[] lipSyncActors)
    {
        time = 0f;
        bPauseLive = false;
        playingID = SoundManager.PostEvent(eventName, null, 0x100001, EventCallback, null);
        timeline.time = time;
        timeline.Evaluate();
    }

    // RVA: 0x133BAE4 — RET
    public void EventCallback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) { }

    // RVA: 0x133BAE8
    public void PauseLive() => bPauseLive = true;

    // RVA: 0x133BAF4
    public void ResumeLive()
    {
        bPauseLive = false;
        Evaluate();
    }

    // RVA: 0x133BAFC
    public void PauseMusic() =>
        SoundManager.ExecuteActionOnEvent(eventName, AkActionOnEventType.AkActionOnEventType_Pause);

    // RVA: 0x133BB0C
    public void ResumeMusic() =>
        SoundManager.ExecuteActionOnEvent(eventName, AkActionOnEventType.AkActionOnEventType_Resume);

    // RVA: 0x133BB1C
    public void StopMusic() =>
        SoundManager.ExecuteActionOnEvent(eventName, AkActionOnEventType.AkActionOnEventType_Stop);
}
