// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  EffectBehaviour
//  时间线特效片段行为：按 EffectState 的触发类型分配/延迟释放特效实例。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using Oz.Framework.EffectModule;
using Oz.Timeline;
using UnityEngine;
using UnityEngine.Playables;

public class EffectBehaviour : ScenarioBehaviour
{
    public EffectClip Clip
    {
        // RVA: 0x1747690
        get { return context.clip as EffectClip; }
    }

    public ScenarioMixer Mixer
    {
        // RVA: 0x1747720
        get { return context.mixer as ScenarioMixer; }
    }

    public ScenarioTack Track
    {
        // RVA: 0x17477B0
        get { return context.track as ScenarioTack; }
    }

    // RVA: 0x1747840
    public override void OnSecoundFrame(Playable playable, FrameData info, object playerData)
    {
        if (!Application.isPlaying)
        {
            return;
        }

        EffectClip clip = Clip;
        foreach (EffectClip.EffectState state in clip.effectStates)
        {
            GameObject effectPrefab = state.Effect.Resolve() as GameObject;
            GameObject pos = state.Pos.Resolve() as GameObject;
            if (!effectPrefab || !pos)
            {
                continue;
            }

            switch (state.triger)
            {
                case EffectClip.EffectTriger.once:
                    state.handle = EffectManager.Alloc(effectPrefab, pos.transform, state.duration);
                    break;
                case EffectClip.EffectTriger.start:
                    if (ScenarioKit.Instance.Objects.GetEffectInstance(state.Effect.GUID) != -1)
                    {
                        continue;
                    }
                    int handle = EffectManager.Alloc(effectPrefab, pos.transform, state.duration);
                    ScenarioKit.Instance.Objects.AddEffectInstance(state.Effect.GUID, handle);
                    break;
            }
        }
    }

    // RVA: 0x1747B6C
    public override void PauseOnPlaying(Playable playable, FrameData info)
    {
        base.PauseOnPlaying(playable, info);

        if (!Application.isPlaying)
        {
            return;
        }

        EffectClip clip = Clip;
        foreach (EffectClip.EffectState state in clip.effectStates)
        {
            GameObject effectPrefab = state.Effect.Resolve() as GameObject;
            GameObject pos = state.Pos.Resolve() as GameObject;
            if (!effectPrefab || !pos)
            {
                continue;
            }

            switch (state.triger)
            {
                case EffectClip.EffectTriger.end:
                {
                    int handle = ScenarioKit.Instance.Objects.GetEffectInstance(state.Effect.GUID);
                    if (handle == -1)
                    {
                        continue;
                    }
                    EffectManager.DelayFree(handle, state.free);
                    ScenarioKit.Instance.Objects.RemoveEffectInstance(state.Effect.GUID);
                    break;
                }
                case EffectClip.EffectTriger.once:
                    EffectManager.DelayFree(state.handle, state.free);
                    break;
            }
        }
    }

    // RVA: 0x1747E78
    public EffectBehaviour()
    {
    }
}
