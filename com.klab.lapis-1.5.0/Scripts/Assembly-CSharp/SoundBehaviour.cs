// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SoundBehaviour
//  剧情音效片段行为：第二帧重置事件状态并播放 BGM，随后按时间轴推进触发音效事件。
// =============================================================================

using System.Collections.Generic;
using Oz.Timeline;
using UnityEngine;
using UnityEngine.Playables;

public class SoundBehaviour : ScenarioBehaviour
{
    // RVA: 0x17D9250
    private Sound clipdata
    {
        get { return context.clip as Sound; }
    }

    // RVA: 0x17D92E0
    public override void OnSecoundFrame(Playable playable, FrameData info, object playerData)
    {
        base.OnSecoundFrame(playable, info, playerData);
        if (ScenarioKit.Instance)
        {
            if (clipdata.StopAll)
            {
                ScenarioKit.Instance.Sounds.StopAll();
            }
            foreach (Sound.SoundItem sound in clipdata.Sounds)
            {
                sound.apply = false;
            }
            if (!string.IsNullOrEmpty(clipdata.BGM))
            {
                ScenarioKit.Instance.Sounds.PlayBGM(clipdata.BGM);
            }
        }
    }

    // RVA: 0x17D94E4
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        base.ProcessFrame(playable, info, playerData);
        if (ScenarioKit.Instance)
        {
            float time = Time01;
            foreach (Sound.SoundItem sound in clipdata.Sounds)
            {
                if (!sound.apply && time >= sound.LifeTime)
                {
                    ScenarioKit.Instance.Sounds.PostEvent(sound.EventName);
                    sound.apply = true;
                }
            }
        }
    }

    // RVA: 0x17D96D4
    public SoundBehaviour()
    {
    }
}
