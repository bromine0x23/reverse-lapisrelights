// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  PostProcessMixer / PostProcessTrack
//  来源：dump_model.json + IDA ARM64
//        Mixer: 0x153E720 / 0x153E7B0 / 0x153E8A0 / 0x153E990 / 0x153EB68 / 0x153ED3C / 0x153F02C
//        Track: 0x153F234
//  说明：空引用/类型错误的路径在原生侧统一走 cast/空引用异常分支，这里以直接访问表达。
// =============================================================================

using TimeLine;
using SeanLib.PostProcessV2;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class PostProcessMixer : Mixer
{
    private SeanPostProcessLayer layer
    {
        // RVA: 0x153E720
        get { return context.BindObject as SeanPostProcessLayer; }
    }

    // RVA: 0x153E7B0
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        base.OnBehaviourPause(playable, info);

        if (layer != null)
        {
            layer.volumeMachine.interpType = VolumeMachine.InterpType.auto;
        }
    }

    // RVA: 0x153E8A0
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        base.OnBehaviourPlay(playable, info);

        if (layer != null)
        {
            layer.volumeMachine.interpType = VolumeMachine.InterpType.timeline;
        }
    }

    // RVA: 0x153E990
    public override void ProcessTwo(Playable playable, FrameData info, object playerData)
    {
        if (layer == null)
        {
            return;
        }

        TimeLineInterp interp = layer.volumeMachine.ActiveInterp as TimeLineInterp;
        if (interp == null)
        {
            return;
        }

        PostProcessClip clipA = (PostProcessClip)this.clipA.clip;
        PostProcessClip clipB = (PostProcessClip)this.clipB.clip;

        VolumeMachine volumeMachine = layer.volumeMachine;
        if (volumeMachine.SetStates(clipA.State, clipB.State))
        {
            volumeMachine.State = VolumeMachine.VolumeState.Stable;
        }

        interp.weight = this.clipB.weight;
        interp.UpdateSettingInterp();
    }

    // RVA: 0x153EB68
    public override void ProcessZero(Playable playable, FrameData info, object playerData)
    {
        if (layer == null)
        {
            return;
        }

        VolumeMachine volumeMachine = layer.volumeMachine;
        TimeLineInterp interp = volumeMachine.ActiveInterp as TimeLineInterp;
        if (interp == null)
        {
            return;
        }

        if (volumeMachine.Default == null)
        {
            return;
        }

        if (!volumeMachine.SetStates(volumeMachine.Default.setting, volumeMachine.Default.setting))
        {
            return;
        }

        volumeMachine.State = VolumeMachine.VolumeState.Stable;
        interp.weight = 1f;
        interp.UpdateSettingInterp();
    }

    // RVA: 0x153ED3C
    public override void ProcessOne(Playable playable, FrameData info, object playerData)
    {
        if (layer == null)
        {
            return;
        }

        VolumeMachine volumeMachine = layer.volumeMachine;
        volumeMachine.State = VolumeMachine.VolumeState.Stable;

        TimeLineInterp interp = volumeMachine.ActiveInterp as TimeLineInterp;
        if (interp == null)
        {
            return;
        }

        if (volumeMachine.Default == null)
        {
            return;
        }

        PostProcessClip clip = (PostProcessClip)this.clipA.clip;
        float weight = this.clipA.weight;
        TimelineClip clipInfo = clip.clipInfo;

        bool blendFromClip =
            clipInfo.hasBlendIn && !clipInfo.hasBlendOut;

        bool changed = blendFromClip
            ? volumeMachine.SetStates(clip.State, volumeMachine.Default.setting)
            : volumeMachine.SetStates(volumeMachine.Default.setting, clip.State);

        if (changed)
        {
            volumeMachine.State = VolumeMachine.VolumeState.Stable;
        }

        interp.weight = blendFromClip ? 1f - weight : weight;
        interp.UpdateSettingInterp();
    }

    // RVA: 0x153F02C
    public override void OnPlayableDestroy(Playable playable)
    {
        if (layer != null)
        {
            ISettingInterp interp = layer.volumeMachine.ActiveInterp;
            if (interp == null)
            {
                return;
            }

            if (layer.volumeMachine.Default == null)
            {
                return;
            }

            if (layer.volumeMachine.SetStates(layer.RuntimeSetting, layer.volumeMachine.Default.setting))
            {
                layer.volumeMachine.State = VolumeMachine.VolumeState.Stable;
            }

            interp.UpdateSettingInterp();
        }

        base.OnPlayableDestroy(playable);
    }

    // RVA: 0x153F22C
    public PostProcessMixer() : base() { }
}

public class PostProcessTrack : Track
{
    // RVA: 0x153F234
    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
    {
        ScriptPlayable<PostProcessMixer> playable = ScriptPlayable<PostProcessMixer>.Create(graph, inputCount);
        SetContext(playable.GetBehaviour(), go);
        return playable;
    }

    // RVA: 0x153F328
    public PostProcessTrack() : base() { }
}
