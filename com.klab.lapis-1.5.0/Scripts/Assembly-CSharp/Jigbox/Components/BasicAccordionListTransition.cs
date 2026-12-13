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
            var display = new DisplayClass8_0 { transitionHandler = transitionHandler };
            ExpandTween.OnStart(display.SetHandler_b__0);
            ExpandTween.OnUpdate(display.SetHandler_b__1);
            ExpandTween.OnComplete(display.SetHandler_b__2);
            CollapseTween.OnStart(display.SetHandler_b__3);
            CollapseTween.OnUpdate(display.SetHandler_b__4);
            CollapseTween.OnComplete(display.SetHandler_b__5);
        }

        // RVA: 0x22B0844
        public override void ExpandTransition(float begin, float final)
        {
            if (ExpandTween == null) return;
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
            if (CollapseTween == null) return;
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

        private sealed class DisplayClass8_0
        {
            public AccordionListTransitionHandlerBase transitionHandler; // 0x10

            // RVA: 0x22B083C
            public DisplayClass8_0() { }

            // RVA: 0x22B0C44
            internal void SetHandler_b__0(ITween<float> t) => transitionHandler.OnStartExpand();

            // RVA: 0x22B0C64
            internal void SetHandler_b__1(ITween<float> t)
            {
                float value = t.Value;
                float rate = value / t.Duration;
                transitionHandler.OnUpdateExpand(value, rate);
            }

            // RVA: 0x22B0E24
            internal void SetHandler_b__2(ITween<float> t) => transitionHandler.OnCompleteExpand(t.Value);

            // RVA: 0x22B0EF8
            internal void SetHandler_b__3(ITween<float> t) => transitionHandler.OnStartCollapse();

            // RVA: 0x22B0F1C
            internal void SetHandler_b__4(ITween<float> t)
            {
                float value = t.Value;
                float rate = value / t.Duration;
                transitionHandler.OnUpdateCollapse(value, rate);
            }

            // RVA: 0x22B10DC
            internal void SetHandler_b__5(ITween<float> t) => transitionHandler.OnCompleteCollapse(t.Value);
        }
    }
}
