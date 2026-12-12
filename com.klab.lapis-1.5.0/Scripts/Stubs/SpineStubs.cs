// =============================================================================
//  Lapis Re:Lights 1.5.0 — Stubs
//  Spine 运行时最小桩（UIChapterGroupPannel 引用）
// =============================================================================

using System;

namespace Spine
{
    public class TrackEntry
    {
    }

    public class AnimationState
    {
        public delegate void TrackEntryDelegate(TrackEntry entry);

        public event TrackEntryDelegate Complete;
    }
}

namespace Spine.Unity
{
    public class SkeletonGraphic : UnityEngine.MonoBehaviour
    {
        public Spine.AnimationState AnimationState { get; set; }
        public bool freeze;
    }
}
