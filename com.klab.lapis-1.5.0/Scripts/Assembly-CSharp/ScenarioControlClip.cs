// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ScenarioControlClip / ScenarioControlBehaviour
//  来源：dump_model.json + IDA ARM64
//        Clip:        0x1B7AFB0 / 0x1B7AFB8 / 0x1B7B094
//        Behaviour:   0x1B7A70C / 0x1B7A79C / 0x1B7AB94 / 0x1B7AD88
// =============================================================================

using System;
using System.Collections.Generic;
using TimeLine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

[Serializable]
public class ScenarioControlClip : Oz.Timeline.ScenarioClip
{
    [Serializable]
    public class Controls
    {
        public SceneReference Reference;   // 0x10
        public bool Active;                // 0x18

        // RVA: 0x1B7B128
        public Controls()
        {
            Reference = new SceneReference();
        }
    }

    public SceneReference PlayTimeLine;              // 0x38
    public List<Controls> ApplyOnPlay;               // 0x40
    public List<Controls> ApplyOnPause;              // 0x48
    public string SectionName;                       // 0x50
    public string CoverName;                         // 0x58

    public override ClipCaps clipCaps
    {
        // RVA: 0x1B7AFB0
        get { return ClipCaps.Blending; }
    }

    // RVA: 0x1B7AFB8
    public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
    {
        ScriptPlayable<ScenarioControlBehaviour> playable =
            ScriptPlayable<ScenarioControlBehaviour>.Create(graph, 0);
        SetContext(playable.GetBehaviour());
        return playable;
    }

    // RVA: 0x1B7B094
    public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
    {
    }

    // RVA: 0x1B7B098
    public ScenarioControlClip() : base()
    {
        ApplyOnPlay = new List<Controls>();
        ApplyOnPause = new List<Controls>();
    }
}

public class ScenarioControlBehaviour : Oz.Timeline.ScenarioBehaviour
{
    // RVA: 0x1B7A70C
    private ScenarioControlClip clipData
    {
        get { return context.clip as ScenarioControlClip; }
    }

    // RVA: 0x1B7A79C
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        base.OnBehaviourPlay(playable, info);

        if (!Application.isPlaying)
        {
            return;
        }

        ScenarioControlClip clip = clipData;

        if (clip.PlayTimeLine != null)
        {
            ScenarioTimeline timeline = clip.PlayTimeLine.Resolve<ScenarioTimeline>();
            if (timeline != null)
            {
                ScenarioTimeline end = clip.PlayTimeLine != null
                    ? context.director.GetComponent<ScenarioTimeline>() : null;
                timeline.Play(end);
            }
        }

        if (clip.ApplyOnPlay != null)
        {
            for (int i = 0; i < clip.ApplyOnPlay.Count; i++)
            {
                ScenarioControlClip.Controls control = clip.ApplyOnPlay[i];
                GameObject target = control.Reference.Resolve() as GameObject;
                if (target != null)
                {
                    target.SetActive(control.Active);
                }
            }
        }

        if (ScenarioKit.Instance.UI.Section != null && !string.IsNullOrEmpty(clip.SectionName))
        {
            ScenarioKit.Instance.UI.Section.RefreshView(clip.SectionName);
        }

        if (ScenarioKit.Instance.UI.cover != null && !string.IsNullOrEmpty(clip.CoverName))
        {
            ScenarioKit.Instance.UI.cover.RefreshView(clip.CoverName);
        }
    }

    // RVA: 0x1B7AB94
    public override void PauseOnPlaying(Playable playable, FrameData info)
    {
        base.PauseOnPlaying(playable, info);

        if (!Application.isPlaying)
        {
            return;
        }

        ScenarioControlClip clip = clipData;

        if (clip.ApplyOnPause != null)
        {
            for (int i = 0; i < clip.ApplyOnPause.Count; i++)
            {
                ScenarioControlClip.Controls control = clip.ApplyOnPause[i];
                GameObject target = control.Reference.Resolve() as GameObject;
                if (target != null)
                {
                    target.SetActive(control.Active);
                }
            }
        }
    }

    // RVA: 0x1B7AD88
    public override void OnPlayableDestroy(Playable playable)
    {
        ScenarioControlClip clip = clipData;

        if (clip.PlayTimeLine != null)
        {
            clip.PlayTimeLine.ClearCache();
        }

        if (clip.ApplyOnPlay != null)
        {
            for (int i = 0; i < clip.ApplyOnPlay.Count; i++)
            {
                clip.ApplyOnPlay[i].Reference.ClearCache();
            }
        }

        if (clip.ApplyOnPause != null)
        {
            for (int i = 0; i < clip.ApplyOnPause.Count; i++)
            {
                clip.ApplyOnPause[i].Reference.ClearCache();
            }
        }

        base.OnPlayableDestroy(playable);
    }

    // RVA: 0x1B7AFA8
    public ScenarioControlBehaviour() : base() { }
}
