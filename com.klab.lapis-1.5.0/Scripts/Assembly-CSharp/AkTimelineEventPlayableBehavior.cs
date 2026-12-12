// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkTimelineEventPlayableBehavior（Wwise Timeline 事件播放行为，新版本实现）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;

public class AkTimelineEventPlayableBehavior : PlayableBehaviour
{
    private float currentDuration = -1f;          // 0x10
    private float currentDurationProportion = 1f; // 0x14
    private bool eventIsPlaying;                  // 0x18
    private bool fadeinTriggered;                 // 0x19
    private bool fadeoutTriggered;                // 0x1A
    private float previousEventStartTime;         // 0x1C
    private const uint CallbackFlags = 9;
    private Actions requiredActions;              // 0x20
    private const int scrubPlaybackLengthMs = 100;

    public AK.Wwise.Event akEvent;                // 0x28
    public float eventDurationMax;                // 0x30
    public float eventDurationMin;                // 0x34
    public float blendInDuration;                 // 0x38
    public float blendOutDuration;                // 0x3C
    public float easeInDuration;                  // 0x40
    public float easeOutDuration;                 // 0x44
    public AkCurveInterpolation blendInCurve;     // 0x48
    public AkCurveInterpolation blendOutCurve;    // 0x4C
    public GameObject eventObject;                // 0x50
    public bool retriggerEvent;                   // 0x58
    private bool wasScrubbingAndRequiresRetrigger; // 0x59
    public bool StopEventAtClipEnd;               // 0x5A
    private const float alph = 0.05f;

    private enum Actions
    {
        None = 0,
        Playback = 1,
        Retrigger = 2,
        DelayedStop = 4,
        Seek = 8,
        FadeIn = 16,
        FadeOut = 32,
    }

    // RVA: 0x1CB9204
    private void CallbackHandler(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
    {
        if (in_type == AkCallbackType.AK_EndOfEvent)     // 0x1CB924C
        {
            eventIsPlaying = false;   // 0x1CB9254
            fadeinTriggered = false;
            fadeoutTriggered = false; // 0x1CB9258（strh 0x18/0x1A）
        }
        else if (in_type == AkCallbackType.AK_Duration)  // 0x1CB9244
        {
            if (in_info is AkDurationCallbackInfo)       // 0x1CB9264–0x1CB9294
            {
                currentDuration =
                    ((AkDurationCallbackInfo)in_info).fEstimatedDuration
                    * currentDurationProportion / 1000f;  // 0x1CB92A0–0x1CB92B8
            }
        }
    }

    // RVA: 0x1CB92D0
    private bool IsScrubbing(FrameData info)
    {
        return info.evaluationType == FrameData.EvaluationType.Evaluate;   // 0x1CB92E0
    }

    // RVA: 0x1CB92F4 (Slot: 19)
    public override void PrepareFrame(Playable playable, FrameData info)
    {
        base.PrepareFrame(playable, info);   // 0x1CB9364

        if (akEvent == null)   // 0x1CB9368
        {
            return;
        }

        bool shouldPlay = ShouldPlay(playable);   // 0x1CB937C

        if (shouldPlay && IsScrubbing(info))   // 0x1CB93A0 / 0x1CB93A4
        {
            requiredActions |= Actions.Seek;   // 0x1CB93B0

            if (!eventIsPlaying)   // 0x1CB93B8
            {
                requiredActions |= Actions.Playback | Actions.DelayedStop | Actions.Seek;   // 0x1CB93BC
                CheckForFadeInFadeOut(playable);   // 0x1CB93EC
            }
        }
        else if (!eventIsPlaying && (requiredActions & Actions.Playback) == 0)   // 0x1CB93C8
        {
            requiredActions |= Actions.Retrigger;   // 0x1CB93D8
            CheckForFadeInFadeOut(playable);        // 0x1CB93EC
        }
        else
        {
            CheckForFadeOut(playable, playable.GetTime());   // 0x1CB9408 / 0x1CB9418
        }
    }

    // RVA: 0x1CB96B4 (Slot: 17)
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        base.OnBehaviourPlay(playable, info);   // 0x1CB96F0

        if (akEvent == null)   // 0x1CB96F4
        {
            return;
        }

        if (!ShouldPlay(playable))   // 0x1CB9708
        {
            return;
        }

        requiredActions |= Actions.Playback;   // 0x1CB971C

        if (IsScrubbing(info))   // 0x1CB9738
        {
            wasScrubbingAndRequiresRetrigger = true;   // 0x1CB9768
            requiredActions |= Actions.DelayedStop;    // 0x1CB976C
        }
        else
        {
            if (GetProportionalTime(playable) > alph)  // 0x1CB9748 / 0x1CB9754
            {
                requiredActions |= Actions.Seek;       // 0x1CB975C
            }
        }

        CheckForFadeInFadeOut(playable);   // 0x1CB9788
    }

    // RVA: 0x1CB987C (Slot: 18)
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        wasScrubbingAndRequiresRetrigger = false;   // 0x1CB98C8
        base.OnBehaviourPause(playable, info);      // 0x1CB98F0

        if (eventObject != null && akEvent != null && StopEventAtClipEnd)   // 0x1CB9924
        {
            StopEvent();   // 0x1CB9944（transition = 0）
        }
    }

    // RVA: 0x1CB9998 (Slot: 20)
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        base.ProcessFrame(playable, info, playerData);   // 0x1CB9A10

        if (akEvent == null)   // 0x1CB9A14
        {
            return;
        }

        GameObject go = playerData as GameObject;   // 0x1CB9A1C–0x1CB9A34
        if (go != null)                             // 0x1CB9A64
        {
            eventObject = go;                       // 0x1CB9A6C
        }

        if (eventObject == null)   // 0x1CB9A9C
        {
            return;
        }

        if ((requiredActions & Actions.Playback) != 0)   // 0x1CB9AA4
        {
            if (PostEvent())   // 0x1CB9AB0
            {
                currentDurationProportion = 1f;   // 0x1CB9AB8
                previousEventStartTime = 0f;      // 0x1CB9AC0
            }
        }

        if ((requiredActions & Actions.Seek) != 0)   // 0x1CB9AC8
        {
            SeekToTime(playable);   // 0x1CB9AD8
        }

        if ((retriggerEvent || wasScrubbingAndRequiresRetrigger)
            && (requiredActions & Actions.Retrigger) != 0)   // 0x1CB9ADC–0x1CB9AF0
        {
            RetriggerEvent(playable);   // 0x1CB9B00
        }

        if ((requiredActions & Actions.DelayedStop) != 0)   // 0x1CB9B04
        {
            StopEvent(scrubPlaybackLengthMs);   // 0x1CB9B14
        }

        if (!fadeinTriggered && (requiredActions & Actions.FadeIn) != 0)   // 0x1CB9B18
        {
            TriggerFadeIn(playable);   // 0x1CB9B34
        }

        if (!fadeoutTriggered && (requiredActions & Actions.FadeOut) != 0)   // 0x1CB9B38
        {
            TriggerFadeOut(playable);   // 0x1CB9B54
        }

        requiredActions = Actions.None;   // 0x1CB9B58
    }

    // RVA: 0x1CB9434
    private bool ShouldPlay(Playable playable)
    {
        double previousTime = playable.GetPreviousTime();   // 0x1CB948C
        double time = playable.GetTime();                   // 0x1CB94A8

        if (previousTime == 0.0 && Math.Abs(time - previousTime) > 1.0)   // 0x1CB94AC–0x1CB94E4
        {
            return false;
        }

        if (retriggerEvent)   // 0x1CB94E8
        {
            return true;
        }

        float eventDuration;
        if (eventDurationMax == eventDurationMin && eventDurationMin != -1f)   // 0x1CB9500–0x1CB9514
        {
            eventDuration = eventDurationMin;
        }
        else
        {
            eventDuration = currentDuration;    // 0x1CB951C
            if (eventDuration == -1f)           // 0x1CB9528
            {
                eventDuration = (float)playable.GetDuration();   // 0x1CB9548
            }
        }

        return time - previousEventStartTime < eventDuration;   // 0x1CB9558
    }

    // RVA: 0x1CB9570
    private void CheckForFadeInFadeOut(Playable playable)
    {
        double time = playable.GetTime();   // 0x1CB95C4

        if (time < blendInDuration     // 0x1CB95D4
            || time < easeInDuration)  // 0x1CB95E4
        {
            requiredActions |= Actions.FadeIn;   // 0x1CB95E8
        }

        CheckForFadeOut(playable, time);   // 0x1CB960C
    }

    // RVA: 0x1CB9610
    private void CheckForFadeOut(Playable playable, double currentClipTime)
    {
        double remainingClipTime = playable.GetDuration() - currentClipTime;   // 0x1CB966C

        if (remainingClipTime <= blendOutDuration    // 0x1CB9680
            || remainingClipTime > easeOutDuration)  // 0x1CB9690
        {
            requiredActions |= Actions.FadeOut;   // 0x1CB9694
        }
    }

    // RVA: 0x1CB9D18
    private void TriggerFadeIn(Playable playable)
    {
        double time = playable.GetTime();   // 0x1CB9D74
        double fadeDuration = Mathf.Max(easeInDuration, blendInDuration) - time;   // 0x1CB9DB0

        if (fadeDuration > 0.0)   // 0x1CB9DBC
        {
            fadeinTriggered = true;   // 0x1CB9DCC

            akEvent.ExecuteAction(eventObject,
                AkActionOnEventType.AkActionOnEventType_Pause, 0, blendInCurve);   // 0x1CB9DE8

            akEvent.ExecuteAction(eventObject,
                AkActionOnEventType.AkActionOnEventType_Resume,
                (int)(fadeDuration * 1000.0), blendInCurve);   // 0x1CB9E28
        }
    }

    // RVA: 0x1CB9E48
    private void TriggerFadeOut(Playable playable)
    {
        fadeoutTriggered = true;                    // 0x1CB9E90
        double duration = playable.GetDuration();   // 0x1CB9EA8
        double time = playable.GetTime();           // 0x1CB9EC4

        akEvent.ExecuteAction(eventObject,
            AkActionOnEventType.AkActionOnEventType_Stop,
            (int)((duration - time) * 1000.0), blendOutCurve);   // 0x1CB9F04
    }

    // RVA: 0x1CB9960
    private void StopEvent(int transition = 0)
    {
        if (!eventIsPlaying)   // 0x1CB9960
        {
            return;
        }

        akEvent.Stop(eventObject, transition,
            AkCurveInterpolation.AkCurveInterpolation_Linear);   // 0x1CB9984
    }

    // RVA: 0x1CB9F0C
    private bool PostEvent()
    {
        fadeinTriggered = false;    // 0x1CB9F44
        fadeoutTriggered = false;   // 0x1CB9F44（sturh 覆盖 0x19/0x1A）

        uint playingId = akEvent.Post(eventObject, CallbackFlags,
            new AkCallbackManager.EventCallback(CallbackHandler), null);   // 0x1CB9F98

        eventIsPlaying = playingId != 0;   // 0x1CB9FA0
        return eventIsPlaying;
    }

    // RVA: 0x1CB9B74
    private void PlayEvent()
    {
        if (PostEvent())   // 0x1CB9B84
        {
            currentDurationProportion = 1f;   // 0x1CB9B8C
            previousEventStartTime = 0f;      // 0x1CB9B94
        }
    }

    // RVA: 0x1CB9C7C
    private void RetriggerEvent(Playable playable)
    {
        wasScrubbingAndRequiresRetrigger = false;   // 0x1CB9CC0

        if (PostEvent())   // 0x1CB9CC4
        {
            currentDurationProportion = 1f - SeekToTime(playable);   // 0x1CB9CE0
            previousEventStartTime = (float)playable.GetTime();       // 0x1CB9D00
        }
    }

    // RVA: 0x1CB97A0
    private float GetProportionalTime(Playable playable)
    {
        float time;
        float eventDuration;

        double playableTime = playable.GetTime();   // 0x1CB97FC

        if (eventDurationMax == eventDurationMin && eventDurationMin != -1f)   // 0x1CB9800–0x1CB9810
        {
            time = (float)playableTime;         // 0x1CB9818
            eventDuration = eventDurationMax;   // 0x1CB9814
        }
        else
        {
            time = (float)playableTime - previousEventStartTime;   // 0x1CB9834
            eventDuration = currentDuration;                       // 0x1CB9820
            if (eventDuration == -1f)                              // 0x1CB9830
            {
                eventDuration = (float)playable.GetDuration();     // 0x1CB9850
            }
        }

        // 汇编调用 0xe7cc00（fmodf），对应 C# 的 float 取余。
        return (time % eventDuration) / eventDuration;   // 0x1CB9860 / 0x1CB9870
    }

    // RVA: 0x1CB9BA4
    private float SeekToTime(Playable playable)
    {
        float proportionalTime = GetProportionalTime(playable);   // 0x1CB9BF4

        if (proportionalTime >= 1f)   // 0x1CB9C00
        {
            return 1f;
        }

        if (eventIsPlaying)   // 0x1CB9C04
        {
            AkSoundEngine.SeekOnEvent(akEvent.Id, eventObject, proportionalTime);   // 0x1CB9C5C
        }

        return proportionalTime;
    }
}
