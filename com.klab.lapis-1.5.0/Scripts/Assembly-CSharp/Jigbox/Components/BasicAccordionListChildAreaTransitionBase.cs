using System.Collections.Generic;
using Jigbox.Tween;
using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class BasicAccordionListChildAreaTransitionBase : AccordionListChildAreaTransitionBase
    {
        protected BasicAccordionListTransitionSetting transitionSetting; // 0x18
        protected TweenSingle expandTween;   // 0x20
        protected TweenSingle collapseTween; // 0x28
        protected readonly List<AccordionListCellInfo> childAreaCells; // 0x30
        protected float changeSize; // 0x38

        // RVA: 0x22AF638
        private void Awake()
        {
            transitionSetting = GetComponent<BasicAccordionListTransitionSetting>();
            expandTween = new TweenSingle();
            expandTween.OnUpdate(OnUpdateExpandTransition);
            expandTween.OnComplete(OnCompleteTransition);
            collapseTween = new TweenSingle();
            collapseTween.OnUpdate(OnUpdateCollapseTransition);
            collapseTween.OnComplete(OnCompleteTransition);
        }

        // RVA: 0x22AF7DC
        public override void StartExpand(List<AccordionListCellInfo> cellInfos, float expandSize, float changeValue)
        {
            childAreaCells.Clear();
            if (cellInfos != null)
            {
                foreach (var info in cellInfos)
                {
                    if (!info.HasCellReference) continue;
                    childAreaCells.Add(info);
                    RectTransformUtils.SetPivot(info.CellReference.RectTransform, TransitionPivot, true);
                }
            }
            changeSize = expandSize;
            if (expandTween == null) return;
            expandTween.Kill();
            expandTween.Begin = 0f;
            expandTween.Final = changeValue;
            expandTween.Duration = transitionSetting.ExpandDuration;
            expandTween.MotionType = transitionSetting.ExpandMotionType;
            expandTween.EasingType = transitionSetting.ExpandEasingType;
            expandTween.Start();
        }

        // RVA: 0x22AFAA0
        public override void StartCollapse(List<AccordionListCellInfo> cellInfos, float collapseSize)
        {
            childAreaCells.Clear();
            if (cellInfos != null)
            {
                foreach (var info in cellInfos)
                {
                    if (!info.HasCellReference) continue;
                    childAreaCells.Add(info);
                    RectTransformUtils.SetPivot(info.CellReference.RectTransform, TransitionPivot, true);
                }
            }
            changeSize = collapseSize;
            if (collapseTween == null) return;
            collapseTween.Kill();
            collapseTween.Begin = 0f;
            collapseTween.Final = changeSize;
            collapseTween.Duration = transitionSetting.CollapseDuration;
            collapseTween.MotionType = transitionSetting.CollapseMotionType;
            collapseTween.EasingType = transitionSetting.CollapseEasingType;
            collapseTween.Start();
        }

        // RVA: 0x22AFD60
        public override void ForceComplete()
        {
            expandTween.Kill();
            collapseTween.Kill();
            childAreaCells.Clear();
        }

        // RVA: 0x22AFDE8
        protected BasicAccordionListChildAreaTransitionBase()
        {
            childAreaCells = new List<AccordionListCellInfo>();
        }

        protected abstract Vector2 TransitionPivot { get; }
        protected abstract void OnUpdateExpandTransition(ITween<float> tween);
        protected abstract void OnUpdateCollapseTransition(ITween<float> tween);
        protected abstract void OnCompleteTransition(ITween tween);
    }
}
