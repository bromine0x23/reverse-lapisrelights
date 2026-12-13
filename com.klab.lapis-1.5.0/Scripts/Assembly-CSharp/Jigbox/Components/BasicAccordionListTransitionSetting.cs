using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicAccordionListTransitionSetting : MonoBehaviour
    {
        [SerializeField] private float expandDuration; // 0x18
        [SerializeField] private EasingType expandEasingType; // 0x1C
        [SerializeField] private MotionType expandMotionType; // 0x20
        [SerializeField] private float collapseDuration; // 0x24
        [SerializeField] private EasingType collapseEasingType; // 0x28
        [SerializeField] private MotionType collapseMotionType; // 0x2C

        // RVA: 0x22B11B0
        public virtual float ExpandDuration => expandDuration;
        // RVA: 0x22B11B8
        public virtual EasingType ExpandEasingType => expandEasingType;
        // RVA: 0x22B11C0
        public virtual MotionType ExpandMotionType => expandMotionType;
        // RVA: 0x22B11C8
        public virtual float CollapseDuration => collapseDuration;
        // RVA: 0x22B11D0
        public virtual EasingType CollapseEasingType => collapseEasingType;
        // RVA: 0x22B11D8
        public virtual MotionType CollapseMotionType => collapseMotionType;

        // RVA: 0x22B11E0
        public BasicAccordionListTransitionSetting()
        {
            expandDuration = 0.2f;
            expandMotionType = MotionType.Quadratic;
            collapseDuration = 0.2f;
            collapseEasingType = EasingType.EaseOut;
            collapseMotionType = MotionType.Quadratic;
        }
    }
}
