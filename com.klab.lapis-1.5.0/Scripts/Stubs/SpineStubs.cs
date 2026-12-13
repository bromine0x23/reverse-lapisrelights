// =============================================================================
//  Lapis Re:Lights 1.5.0 — Spine 运行时最小桩
//  UIChapterGroupPannel / SpineAnimController 使用。
// =============================================================================

using System;
using System.Collections.Generic;

namespace Spine
{
    public class TrackEntry
    {
    }

    public class Animation
    {
        public string Name;
    }

    public class SkeletonData
    {
        private readonly Dictionary<string, Animation> animations = new Dictionary<string, Animation>();

        public Animation FindAnimation(string animationName)
        {
            Animation animation;
            return animations.TryGetValue(animationName, out animation) ? animation : null;
        }
    }

    public class AnimationStateData
    {
        public void SetMix(Animation from, Animation to, float duration) { }
    }

    public class AnimationState
    {
        public delegate void TrackEntryDelegate(TrackEntry entry);

        public event TrackEntryDelegate Complete;
        public AnimationStateData Data = new AnimationStateData();

        public TrackEntry SetAnimation(int trackIndex, Animation animation, bool loop)
        {
            return new TrackEntry();
        }

        public TrackEntry AddAnimation(int trackIndex, Animation animation, bool loop, float delay)
        {
            return new TrackEntry();
        }
    }
}

namespace Spine.Unity
{
    public class SkeletonGraphic : UnityEngine.MonoBehaviour
    {
        public Spine.AnimationState AnimationState { get; set; }
        public Spine.SkeletonData SkeletonData { get; set; }
        public bool freeze;
    }
}
