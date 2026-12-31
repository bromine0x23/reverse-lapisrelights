using System;
using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public class BasicAccordionListTransition : AccordionListTransitionBase
    {
        protected BasicAccordionListTransitionSetting transitionSetting; // 0x18
        private readonly TweenSingle expandTween;   // 0x20
        private readonly TweenSingle collapseTween; // 0x28

        // RVA: 0x22B0544
        protected virtual TweenSingle ExpandTween => expandTween;
        // RVA: 0x22B054C
        protected virtual TweenSingle CollapseTween => collapseTween;

        // RVA: 0x22B0554
        private void Awake()
        {
            transitionSetting = GetComponent<BasicAccordionListTransitionSetting>();
        }

        // RVA: 0x22B05AC
        public override void SetHandler(AccordionListTransitionHandlerBase transitionHandler)
        {
            // 捕获 transitionHandler 的闭包构造器：0x22B083C。
            ExpandTween.OnStart(t => transitionHandler.OnStartExpand()); // RVA: 0x22B0C44
            ExpandTween.OnUpdate(t => transitionHandler.OnUpdateExpand(t.Value, t.DeltaTime / t.Duration)); // RVA: 0x22B0C64
            ExpandTween.OnComplete(t => transitionHandler.OnCompleteExpand(t.Value)); // RVA: 0x22B0E24
            CollapseTween.OnStart(t => transitionHandler.OnStartCollapse()); // RVA: 0x22B0EF8
            CollapseTween.OnUpdate(t => transitionHandler.OnUpdateCollapse(t.Value, t.DeltaTime / t.Duration)); // RVA: 0x22B0F1C
            CollapseTween.OnComplete(t => transitionHandler.OnCompleteCollapse(t.Value)); // RVA: 0x22B10DC
        }

        // RVA: 0x22B0844
        public override void ExpandTransition(float begin, float final)
        {
            ExpandTween.Kill();
            ExpandTween.Begin = begin;
            ExpandTween.Final = final;
            ExpandTween.Duration = transitionSetting.ExpandDuration;
            ExpandTween.MotionType = transitionSetting.ExpandMotionType;
            ExpandTween.EasingType = transitionSetting.ExpandEasingType;
            ExpandTween.Start();
        }

        // RVA: 0x22B0A00
        public override void CollapseTransition(float begin, float final)
        {
            CollapseTween.Kill();
            CollapseTween.Begin = begin;
            CollapseTween.Final = final;
            CollapseTween.Duration = transitionSetting.CollapseDuration;
            CollapseTween.MotionType = transitionSetting.CollapseMotionType;
            CollapseTween.EasingType = transitionSetting.CollapseEasingType;
            CollapseTween.Start();
        }

        // RVA: 0x22B0BBC
        public BasicAccordionListTransition()
        {
            expandTween = new TweenSingle();
            collapseTween = new TweenSingle();
        }

    }
}
