using System;
using Jigbox.Tween;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class MarqueeTweenTransition : MarqueeTransitionBase
    {
        protected TweenSingle tween; // 0x38

        protected abstract float CalculateBeginPositionAxis();
        protected abstract float CalculateEndPositionAxis();
        protected abstract void OnUpdateTweenDuration(ITween<float> t);

        // RVA: 0x1C13B18
        // [推断] 启用时创建并复位 Tween
        public override void EnableTransition()
        {
            if (tween == null) tween = new TweenSingle();
            stateMachine.Set(MarqueeState.Start);
        }

        // RVA: 0x1C13BA4
        public override void DisableTransition() => tween?.Kill();

        // RVA: 0x1C13C30
        public override void PauseMovement()
        {
            base.PauseMovement();
            tween?.Pause();
        }

        // RVA: 0x1C13CD8
        public override void ResumeMovement()
        {
            base.ResumeMovement();
            tween?.Resume();
        }

        // RVA: 0x1C13D9C
        public override void Kill()
        {
            base.Kill();
            tween?.Kill();
        }

        // RVA: 0x1C13DF8
        protected override void OnEnterStartDelay()
        {
            SetTweenOnComplete(OnCompleteStartDelay, OnUpdateTweenDuration);
            StartTween(transitionProperty.StartDelay);
        }

        // RVA: 0x1C13EC8
        protected override void OnEnterDuration()
        {
            SetTweenOnComplete(OnCompleteDuration, OnUpdateTweenDuration);
            StartTween(CalculateDurationTime());
        }

        // RVA: 0x1C14020
        protected override void OnEnterInterval()
        {
            SetTweenOnComplete(OnCompleteInterval, OnUpdateTweenDuration);
            StartTween(transitionProperty.Interval);
        }

        // RVA: 0x1C140F0
        protected override void OnEnterLoopStartDelay()
        {
            SetTweenOnComplete(OnCompleteLoopStartDelay, OnUpdateTweenDuration);
            StartTween(transitionProperty.LoopStartDelay);
        }

        // RVA: 0x1C141C4
        protected virtual void SetTweenOnComplete(Action<ITween<float>> onComplete,
            Action<ITween<float>> onUpdate)
        {
            if (tween == null) tween = new TweenSingle();
            tween.OnComplete(onComplete);
            tween.OnUpdate(onUpdate);
        }

        // RVA: 0x1C14290
        protected virtual void StartTween(float duration)
        {
            if (tween == null) tween = new TweenSingle();
            tween.Begin = CalculateBeginPositionAxis();
            tween.Final = CalculateEndPositionAxis();
            tween.Duration = duration;
            tween.Start();
        }

        // RVA: 0x1C1430C
        protected virtual void OnCompleteStartDelay(ITween<float> t) => CompleteStartDelay();
        // RVA: 0x1C1431C
        protected virtual void OnCompleteDuration(ITween<float> t) => CompleteDuration();
        // RVA: 0x1C1432C
        protected virtual void OnCompleteInterval(ITween<float> t) => CompleteInterval();
        // RVA: 0x1C1433C
        protected virtual void OnCompleteLoopStartDelay(ITween<float> t) => CompleteLoopStartDelay();

        // RVA: 0x1C1434C
        // [推断] 时长按起止位置之和/速度计算
        protected virtual float CalculateDurationTime()
        {
            float speed = transitionProperty.Speed;
            return speed > 0f
                ? (CalculateBeginPosition() + CalculateEndPosition()) / speed
                : 0f;
        }

        // RVA: 0x1C1443C
        protected virtual float CalculateBeginPosition()
            => transitionProperty.Length;

        // RVA: 0x1C144D4
        protected virtual float CalculateEndPosition()
            => transitionProperty.StartPositionRate * transitionProperty.Length;

        // RVA: 0x1C1367C
        protected MarqueeTweenTransition() { }
    }
}
