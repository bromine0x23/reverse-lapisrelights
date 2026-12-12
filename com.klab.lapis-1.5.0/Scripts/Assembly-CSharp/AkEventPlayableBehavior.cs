// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEventPlayableBehavior（Wwise Timeline 事件播放行为，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using UnityEngine;
using UnityEngine.Playables;

[Obsolete]
public class AkEventPlayableBehavior : PlayableBehaviour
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
    public bool overrideTrackEmitterObject;       // 0x5B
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

    // RVA: 0x1FD6A20
    private void CallbackHandler(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info)
    {
        if (in_type == AkCallbackType.AK_EndOfEvent)     // 0x1FD6A68
        {
            eventIsPlaying = false;   // 0x1FD6A70
            fadeinTriggered = false;
            fadeoutTriggered = false; // 0x1FD6A74（strh 0x18/0x1A）
        }
        else if (in_type == AkCallbackType.AK_Duration)  // 0x1FD6A60
        {
            // 汇编在类型判断前对 in_info 解引用（null 会抛 NRE），
            // 这里用 is 模式等价还原非空路径。
            if (in_info is AkDurationCallbackInfo)       // 0x1FD6A80–0x1FD6AB0
            {
                currentDuration =
                    ((AkDurationCallbackInfo)in_info).fEstimatedDuration
                    * currentDurationProportion / 1000f;  // 0x1FD6AB8–0x1FD6AD0
            }
        }
    }

    // RVA: 0x1FD6AE8
    private bool IsScrubbing(FrameData info)
    {
        return info.evaluationType == FrameData.EvaluationType.Evaluate;   // 0x1FD6AFC
    }

    // RVA: 0x1FD6B0C (Slot: 19)
    public override void PrepareFrame(Playable playable, FrameData info)
    {
        base.PrepareFrame(playable, info);   // 0x1FD6B7C

        if (akEvent == null)   // 0x1FD6B80
        {
            return;
        }

        bool shouldPlay = ShouldPlay(playable);   // 0x1FD6B94

        if (shouldPlay && IsScrubbing(info))   // 0x1FD6BB8 / 0x1FD6BBC
        {
            requiredActions |= Actions.Seek;   // 0x1FD6BC8

            if (!eventIsPlaying)   // 0x1FD6BD0
            {
                requiredActions |= Actions.Playback | Actions.DelayedStop | Actions.Seek;   // 0x1FD6BD4
                CheckForFadeInFadeOut(playable);   // 0x1FD6C04
            }
        }
        else if (!eventIsPlaying && (requiredActions & Actions.Playback) == 0)   // 0x1FD6BE0
        {
            requiredActions |= Actions.Retrigger;   // 0x1FD6BF0
            CheckForFadeInFadeOut(playable);        // 0x1FD6C04
        }
        else
        {
            CheckForFadeOut(playable, playable.GetTime());   // 0x1FD6C20 / 0x1FD6C30
        }
    }

    // RVA: 0x1FD6ECC (Slot: 17)
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        base.OnBehaviourPlay(playable, info);   // 0x1FD6F08

        if (akEvent == null)   // 0x1FD6F0C
        {
            return;
        }

        if (!ShouldPlay(playable))   // 0x1FD6F20
        {
            return;
        }

        requiredActions |= Actions.Playback;   // 0x1FD6F34

        if (IsScrubbing(info))   // 0x1FD6F50（evaluationType == 0）
        {
            wasScrubbingAndRequiresRetrigger = true;   // 0x1FD6F80
            requiredActions |= Actions.DelayedStop;    // 0x1FD6F84
        }
        else
        {
            if (GetProportionalTime(playable) > alph)  // 0x1FD6F60 / 0x1FD6F6C
            {
                requiredActions |= Actions.Seek;       // 0x1FD6F74
            }
        }

        CheckForFadeInFadeOut(playable);   // 0x1FD6FA0
    }

    // RVA: 0x1FD7094 (Slot: 18)
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        wasScrubbingAndRequiresRetrigger = false;   // 0x1FD70E0
        base.OnBehaviourPause(playable, info);      // 0x1FD7108

        if (eventObject != null && akEvent != null && StopEventAtClipEnd)   // 0x1FD713C
        {
            StopEvent();   // 0x1FD715C（transition = 0）
        }
    }

    // RVA: 0x1FD71B0 (Slot: 20)
    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        base.ProcessFrame(playable, info, playerData);   // 0x1FD7228

        if (akEvent == null)   // 0x1FD722C
        {
            return;
        }

        if (!overrideTrackEmitterObject)   // 0x1FD7234
        {
            GameObject go = playerData as GameObject;   // 0x1FD723C–0x1FD7254
            if (go != null)                             // 0x1FD7284
            {
                eventObject = go;                       // 0x1FD728C
            }
        }

        if (eventObject == null)   // 0x1FD72C0
        {
            return;
        }

        if ((requiredActions & Actions.Playback) != 0)   // 0x1FD72C8
        {
            if (PostEvent())   // 0x1FD72D4
            {
                currentDurationProportion = 1f;   // 0x1FD72DC
                previousEventStartTime = 0f;      // 0x1FD72E4
            }
        }

        if ((requiredActions & Actions.Seek) != 0)   // 0x1FD72EC
        {
            SeekToTime(playable);   // 0x1FD72FC
        }

        if ((retriggerEvent || wasScrubbingAndRequiresRetrigger)
            && (requiredActions & Actions.Retrigger) != 0)   // 0x1FD7300–0x1FD7314
        {
            RetriggerEvent(playable);   // 0x1FD7324
        }

        if ((requiredActions & Actions.DelayedStop) != 0)   // 0x1FD7328
        {
            StopEvent(scrubPlaybackLengthMs);   // 0x1FD7338
        }

        if (!fadeinTriggered && (requiredActions & Actions.FadeIn) != 0)   // 0x1FD733C
        {
            TriggerFadeIn(playable);   // 0x1FD7358
        }

        if (!fadeoutTriggered && (requiredActions & Actions.FadeOut) != 0)   // 0x1FD735C
        {
            TriggerFadeOut(playable);   // 0x1FD7378
        }

        requiredActions = Actions.None;   // 0x1FD737C
    }

    // RVA: 0x1FD6C4C
    private bool ShouldPlay(Playable playable)
    {
        double previousTime = playable.GetPreviousTime();   // 0x1FD6CA4
        double time = playable.GetTime();                   // 0x1FD6CC0

        if (previousTime == 0.0 && Math.Abs(time - previousTime) > 1.0)   // 0x1FD6CC4–0x1FD6CFC
        {
            return false;
        }

        if (retriggerEvent)   // 0x1FD6D00
        {
            return true;
        }

        float eventDuration;
        if (eventDurationMax == eventDurationMin && eventDurationMin != -1f)   // 0x1FD6D18–0x1FD6D2C
        {
            eventDuration = eventDurationMin;   // 0x1FD6D68（s0 = eventDurationMax/Min）
        }
        else
        {
            eventDuration = currentDuration;    // 0x1FD6D34
            if (eventDuration == -1f)           // 0x1FD6D40
            {
                eventDuration = (float)playable.GetDuration();   // 0x1FD6D60
            }
        }

        return time - previousEventStartTime < eventDuration;   // 0x1FD6D70
    }

    // RVA: 0x1FD6D88
    private void CheckForFadeInFadeOut(Playable playable)
    {
        double time = playable.GetTime();   // 0x1FD6DDC

        if (time < blendInDuration     // 0x1FD6DEC
            || time < easeInDuration)  // 0x1FD6DFC
        {
            requiredActions |= Actions.FadeIn;   // 0x1FD6E00
        }

        CheckForFadeOut(playable, time);   // 0x1FD6E24
    }

    // RVA: 0x1FD6E28
    private void CheckForFadeOut(Playable playable, double currentClipTime)
    {
        double remainingClipTime = playable.GetDuration() - currentClipTime;   // 0x1FD6E84

        if (remainingClipTime <= blendOutDuration    // 0x1FD6E98
            || remainingClipTime > easeOutDuration)  // 0x1FD6EA8
        {
            requiredActions |= Actions.FadeOut;   // 0x1FD6EAC
        }
    }

    // RVA: 0x1FD753C
    private void TriggerFadeIn(Playable playable)
    {
        double time = playable.GetTime();   // 0x1FD7598
        double fadeDuration = Mathf.Max(easeInDuration, blendInDuration) - time;   // 0x1FD75D4

        if (fadeDuration > 0.0)   // 0x1FD75E0
        {
            fadeinTriggered = true;   // 0x1FD75F0

            akEvent.ExecuteAction(eventObject,
                AkActionOnEventType.AkActionOnEventType_Pause, 0, blendInCurve);   // 0x1FD760C

            akEvent.ExecuteAction(eventObject,
                AkActionOnEventType.AkActionOnEventType_Resume,
                (int)(fadeDuration * 1000.0), blendInCurve);   // 0x1FD764C
        }
    }

    // RVA: 0x1FD766C
    private void TriggerFadeOut(Playable playable)
    {
        fadeoutTriggered = true;                // 0x1FD76B4
        double duration = playable.GetDuration();   // 0x1FD76CC
        double time = playable.GetTime();           // 0x1FD76E8

        akEvent.ExecuteAction(eventObject,
            AkActionOnEventType.AkActionOnEventType_Stop,
            (int)((duration - time) * 1000.0), blendOutCurve);   // 0x1FD7728
    }

    // RVA: 0x1FD7178
    private void StopEvent(int transition = 0)
    {
        if (!eventIsPlaying)   // 0x1FD7178
        {
            return;
        }

        akEvent.Stop(eventObject, transition,
            AkCurveInterpolation.AkCurveInterpolation_Linear);   // 0x1FD719C
    }

    // RVA: 0x1FD7730
    private bool PostEvent()
    {
        fadeinTriggered = false;    // 0x1FD7768
        fadeoutTriggered = false;   // 0x1FD7768（sturh 覆盖 0x19/0x1A）

        uint playingId = akEvent.Post(eventObject, CallbackFlags,
            new AkCallbackManager.EventCallback(CallbackHandler), null);   // 0x1FD77B8

        eventIsPlaying = playingId != 0;   // 0x1FD77C0
        return eventIsPlaying;
    }

    // RVA: 0x1FD7398
    private void PlayEvent()
    {
        if (PostEvent())   // 0x1FD73A8
        {
            currentDurationProportion = 1f;   // 0x1FD73B0
            previousEventStartTime = 0f;      // 0x1FD73B8
        }
    }

    // RVA: 0x1FD74A0
    private void RetriggerEvent(Playable playable)
    {
        wasScrubbingAndRequiresRetrigger = false;   // 0x1FD74E4

        if (PostEvent())   // 0x1FD74E8
        {
            currentDurationProportion = 1f - SeekToTime(playable);   // 0x1FD7504
            previousEventStartTime = (float)playable.GetTime();       // 0x1FD7524
        }
    }

    // RVA: 0x1FD6FB8
    private float GetProportionalTime(Playable playable)
    {
        float time;
        float eventDuration;

        double playableTime = playable.GetTime();   // 0x1FD7014

        if (eventDurationMax == eventDurationMin && eventDurationMin != -1f)   // 0x1FD7018–0x1FD7028
        {
            time = (float)playableTime;     // 0x1FD7030
            eventDuration = eventDurationMax;   // 0x1FD702C
        }
        else
        {
            time = (float)playableTime - previousEventStartTime;   // 0x1FD704C
            eventDuration = currentDuration;                       // 0x1FD7038
            if (eventDuration == -1f)                              // 0x1FD7048
            {
                eventDuration = (float)playable.GetDuration();     // 0x1FD7068
            }
        }

        // 汇编调用 0xe7cc00（fmodf），对应 C# 的 float 取余。
        return (time % eventDuration) / eventDuration;   // 0x1FD7078 / 0x1FD7088
    }

    // RVA: 0x1FD73C8
    private float SeekToTime(Playable playable)
    {
        float proportionalTime = GetProportionalTime(playable);   // 0x1FD7418

        if (proportionalTime >= 1f)   // 0x1FD7424
        {
            return 1f;
        }

        if (eventIsPlaying)   // 0x1FD7428
        {
            AkSoundEngine.SeekOnEvent(akEvent.Id, eventObject, proportionalTime);   // 0x1FD7480
        }

        return proportionalTime;
    }
}
