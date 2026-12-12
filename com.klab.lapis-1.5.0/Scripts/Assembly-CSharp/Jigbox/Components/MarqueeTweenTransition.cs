// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeTweenTransition
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class MarqueeTweenTransition : MarqueeTransitionBase
    {
        protected TweenSingle tween; // 0x38

        // RVA: 0x1C13B18
        public override void EnableTransition()
        {
            if (isPause)
            {
                return;
            }

            if (tween.State == TweenState.Paused)
            {
                tween.Resume();
            }
        }

        // RVA: 0x1C13BA4
        public override void DisableTransition()
        {
            if (isPause)
            {
                return;
            }

            if (tween.State == TweenState.Working)
            {
                tween.Pause();
            }
        }

        // RVA: 0x1C13C30
        public override void PauseMovement()
        {
            if (stateMachine.StateType == MarqueeState.Idle || isPause)
            {
                return;
            }

            if (tween.State == TweenState.Working)
            {
                tween.Pause();
            }

            base.PauseMovement();
        }

        // RVA: 0x1C13CD8
        public override void ResumeMovement()
        {
            if (stateMachine.StateType == MarqueeState.Idle || !isPause)
            {
                return;
            }

            if (gameObject.activeInHierarchy && tween.State == TweenState.Paused)
            {
                tween.Resume();
            }

            base.ResumeMovement();
        }

        // RVA: 0x1C13D9C
        public override void Kill()
        {
            if (stateMachine.StateType == MarqueeState.Idle)
            {
                return;
            }

            tween.Kill();
            base.Kill();
        }

        // RVA: 0x1C13DF8
        protected override void OnEnterStartDelay()
        {
            tween.Duration = transitionProperty.StartDelay;
            SetTweenOnComplete(OnCompleteStartDelay, null);
            StartTween();
        }

        // RVA: 0x1C13EC8
        protected override void OnEnterDuration()
        {
            tween.Duration = CalculateDurationTime();
            SetTweenOnComplete(OnCompleteDuration, OnUpdateTweenDuration);
            tween.Begin = CalculateBeginPositionAxis();
            tween.Final = CalculateEndPositionAxis();
            StartTween();
        }

        // RVA: 0x1C14020
        protected override void OnEnterInterval()
        {
            tween.Duration = transitionProperty.Interval;
            SetTweenOnComplete(OnCompleteInterval, null);
            StartTween();
        }

        // RVA: 0x1C140F0
        protected override void OnEnterLoopStartDelay()
        {
            tween.Duration = transitionProperty.LoopStartDelay;
            SetTweenOnComplete(OnCompleteLoopStartDelay, null);
            StartTween();
        }

        // RVA: 0x1C141C4
        protected virtual void SetTweenOnComplete(Action<ITween<float>> onComplete,
            Action<ITween<float>> onUpdate)
        {
            tween.OnComplete(onComplete);
            if (onUpdate != null)
            {
                tween.OnUpdate(onUpdate);
            }
        }

        // RVA: 0x1C14290
        protected virtual void StartTween()
        {
            tween.Start();

            if (!isPause && gameObject.activeInHierarchy)
            {
                return;
            }

            tween.Pause();
        }

        // RVA: 0x1C1430C
        protected virtual void OnCompleteStartDelay(ITween<float> t)
        {
            CompleteStartDelay();
        }

        // RVA: 0x1C1431C
        protected virtual void OnCompleteDuration(ITween<float> t)
        {
            CompleteDuration();
        }

        // RVA: 0x1C1432C
        protected virtual void OnCompleteInterval(ITween<float> t)
        {
            CompleteInterval();
        }

        // RVA: 0x1C1433C
        protected virtual void OnCompleteLoopStartDelay(ITween<float> t)
        {
            CompleteLoopStartDelay();
        }

        // RVA: 0x1C1434C
        protected virtual float CalculateDurationTime()
        {
            return MarqueeTransitionUtil.CalculateDuration(
                transitionProperty.Speed,
                transitionProperty.Length,
                ViewportLength,
                transitionProperty.StartPositionRate,
                transitionProperty.EndPositionRate,
                transitionProperty.ScrollType);
        }

        // RVA: 0x1C1443C
        protected virtual float CalculateBeginPosition()
        {
            return MarqueeTransitionUtil.CalculateBeginPosition(
                transitionProperty.Length,
                ViewportLength,
                transitionProperty.StartPositionRate,
                transitionProperty.ScrollType);
        }

        // RVA: 0x1C144D4
        protected virtual float CalculateEndPosition()
        {
            return MarqueeTransitionUtil.CalculateEndPosition(
                transitionProperty.Length,
                ViewportLength,
                transitionProperty.EndPositionRate,
                transitionProperty.ScrollType);
        }

        protected abstract float CalculateBeginPositionAxis();

        protected abstract float CalculateEndPositionAxis();

        protected abstract void OnUpdateTweenDuration(ITween<float> t);

        // RVA: 0x1C1367C
        protected MarqueeTweenTransition()
        {
            tween = new TweenSingle();
        }
    }
}
