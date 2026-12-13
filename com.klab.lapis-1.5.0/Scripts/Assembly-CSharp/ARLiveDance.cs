// Assembly-CSharp 1.5.0 — TypeDef 7094，IDA ARM64，默认构造 RVA: 0x162D6D4
using Oz.Framework.SoundModule;
using Oz.Timeline;
using UnityEngine;

public class ARLiveDance : MonoBehaviour
{
    public LiveUtility liveUtility;
    public SceneTimelineRebinder rebinder;
    public string SoundBank;
    public string PlayEvent;
    private Timeline timeline;

    // RVA: 0x162D568
    public void Play()
    {
        rebinder.Rebind();
        SoundManager.LoadBank(SoundBank, false, false);
        timeline = new Timeline(null);
        timeline.gameObject = gameObject;
        timeline.playableDirector = rebinder.Director;
        liveUtility.Init(PlayEvent, timeline);
        liveUtility.Play();
    }

    // RVA: 0x162D644
    public void Stop()
    {
        liveUtility.StopMusic();
        Destroy(gameObject);
    }
}
