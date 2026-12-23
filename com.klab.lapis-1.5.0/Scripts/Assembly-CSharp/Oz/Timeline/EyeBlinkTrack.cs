// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Timeline.EyeBlinkTrack
//  来源：libil2cpp.so (ARM64) Hex-Rays 伪代码 + IDA 反汇编核对
//        0x13D82C8: bindingComponent；0x13D8408、0x13D8410: ClipIdx、Mixer
// =============================================================================

using Oz.ActorModule;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Oz.Timeline
{
    /// <summary>眨眼轨：为每个片段的 asset 记录序号，并创建眨眼 Mixer。</summary>
    public class EyeBlinkTrack : TrackAsset
    {
        // RVA: 0x13D8194
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            ScriptPlayable<EyeBlinkMixerPlayableBehaviour> playable =
                ScriptPlayable<EyeBlinkMixerPlayableBehaviour>.Create(graph, inputCount);
            EyeBlinkMixerPlayableBehaviour behaviour = playable.GetBehaviour();

            Actor actor = TrackAssetExtensions.GetBindingComponent<Actor>(this, go.GetComponent<PlayableDirector>());
            if (actor != null) behaviour.bindingComponent = actor.ExpressionSystem.ExpressionAnimator;

            int index = 0;
            foreach (TimelineClip clip in GetClips())
            {
                EyeBlinkPlayableAsset asset = clip.asset as EyeBlinkPlayableAsset;
                asset.ClipIdx = index++;
                asset.Mixer = behaviour;
            }
            return playable;
        }

        // RVA: 0x13D8588
        public EyeBlinkTrack()
        {
        }
    }
}
