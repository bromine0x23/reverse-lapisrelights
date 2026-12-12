// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeTransitionBase
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class MarqueeTransitionBase : MonoBehaviour
    {
        protected IMarqueeTransitionHandler handler;                 // 0x18
        protected MarqueeTransitionProperty transitionProperty;      // 0x20
        protected MarqueeStateMachine stateMachine;                  // 0x28
        protected bool isPause;                                      // 0x30

        protected abstract float ViewportLength { get; }

        public abstract void InitPosition();

        public abstract void EnableTransition();

        public abstract void DisableTransition();

        // RVA: 0x1C122D4
        public virtual void Init(IMarqueeTransitionHandler handler, MarqueeTransitionProperty transitionProperty)
        {
            this.handler = handler;
            this.transitionProperty = transitionProperty;
            InitStates();
        }

        // RVA: 0x1C12310
        public virtual void StartMovement()
        {
            isPause = false;
            stateMachine.Set(MarqueeState.Start);
        }

        // RVA: 0x1C12334
        public virtual void Kill()
        {
            isPause = false;
            stateMachine.Set(MarqueeState.Kill);
        }

        // RVA: 0x1C12358
        public virtual void PauseMovement()
        {
            if (isPause)
            {
                return;
            }

            isPause = true;
            handler.OnPause();
        }

        // RVA: 0x1C12428
        public virtual void ResumeMovement()
        {
            if (!isPause)
            {
                return;
            }

            isPause = false;
            handler.OnResume();
        }

        // RVA: 0x1C124F4
        public virtual void OnCompleteLayout()
        {
            if (stateMachine.StateType == MarqueeState.Layout)
            {
                CompleteLayout();
            }

            if (stateMachine.StateType == MarqueeState.LoopLayout)
            {
                CompleteLoopLayout();
            }
        }

        // RVA: 0x1C1256C
        protected virtual void InitStates()
        {
            stateMachine.Add(MarqueeState.Start, OnEnterStart, null, null, 65535);
            stateMachine.Add(MarqueeState.Layout, null, null, null, (int)MarqueeState.Start);
            stateMachine.Add(MarqueeState.StartDelay, OnEnterStartDelay, null, OnExitStartDelay,
                (int)MarqueeState.Layout);
            stateMachine.Add(MarqueeState.Duration, OnEnterDuration, null, OnExitDuration,
                (int)MarqueeState.Layout | (int)MarqueeState.StartDelay);
            stateMachine.Add(MarqueeState.Interval, OnEnterInterval, null, OnExitInterval,
                (int)MarqueeState.Duration);
            stateMachine.Add(MarqueeState.LoopStart, OnEnterLoopStart, null, null,
                (int)MarqueeState.Duration | (int)MarqueeState.Interval);
            stateMachine.Add(MarqueeState.LoopLayout, null, null, null, (int)MarqueeState.LoopStart);
            stateMachine.Add(MarqueeState.LoopStartDelay, OnEnterLoopStartDelay, null, OnExitLoopStartDelay,
                (int)MarqueeState.LoopLayout);
            stateMachine.Add(MarqueeState.Kill, OnEnterKill, null, null, 255);
            stateMachine.Add(MarqueeState.Done, OnEnterDone, null, null, 65535);
            stateMachine.Add(MarqueeState.IfNeeded, OnEnterIfNeeded, null, null, (int)MarqueeState.Layout);
        }

        // RVA: 0x1C128EC
        protected virtual void OnEnterStart()
        {
            handler.OnStartTransition();
            stateMachine.Set(MarqueeState.Layout);
        }

        // RVA: 0x1C129BC
        protected virtual void CompleteLayout()
        {
            handler.OnCompleteLayout();
            handler.OnCompleteLayoutContent(true);

            if (InvalidScroll())
            {
                stateMachine.Set(MarqueeState.IfNeeded);
            }
            else if (transitionProperty.HasStartDelay)
            {
                stateMachine.Set(MarqueeState.StartDelay);
            }
            else
            {
                stateMachine.Set(MarqueeState.Duration);
            }
        }

        // RVA: 0x1C12B6C
        protected virtual void OnEnterStartDelay()
        {
        }

        // RVA: 0x1C12B70
        protected virtual void CompleteStartDelay()
        {
            handler.OnCompleteStartDelay();
            stateMachine.Set(MarqueeState.Duration);
        }

        // RVA: 0x1C12C34
        protected virtual void OnExitStartDelay()
        {
        }

        // RVA: 0x1C12C38
        protected virtual void OnEnterDuration()
        {
        }

        // RVA: 0x1C12C3C
        protected virtual void CompleteDuration()
        {
            handler.OnCompleteDuration();

            if (!transitionProperty.IsLoop)
            {
                stateMachine.Set(MarqueeState.Done);
            }
            else if (transitionProperty.HasInterval)
            {
                stateMachine.Set(MarqueeState.Interval);
            }
            else
            {
                stateMachine.Set(MarqueeState.LoopStart);
            }
        }

        // RVA: 0x1C12D54
        protected virtual void OnExitDuration()
        {
        }

        // RVA: 0x1C12D58
        protected virtual void OnEnterInterval()
        {
        }

        // RVA: 0x1C12D5C
        protected virtual void CompleteInterval()
        {
            handler.OnCompleteInterval();

            if (transitionProperty.IsLoop)
            {
                stateMachine.Set(MarqueeState.LoopStart);
            }
            else
            {
                stateMachine.Set(MarqueeState.Done);
            }
        }

        // RVA: 0x1C12E48
        protected virtual void OnExitInterval()
        {
        }

        // RVA: 0x1C12E4C
        protected virtual void OnEnterLoopStart()
        {
            handler.OnLoopStart();
            stateMachine.Set(MarqueeState.LoopLayout);
        }

        // RVA: 0x1C12F20
        protected virtual void CompleteLoopLayout()
        {
            handler.OnCompleteLoopLayout();
            handler.OnCompleteLayoutContent(true);

            if (InvalidScroll())
            {
                stateMachine.Set(MarqueeState.IfNeeded);
            }
            else if (transitionProperty.HasLoopDelay)
            {
                stateMachine.Set(MarqueeState.LoopStartDelay);
            }
            else
            {
                stateMachine.Set(MarqueeState.Duration);
            }
        }

        // RVA: 0x1C130D4
        protected virtual void OnEnterLoopStartDelay()
        {
        }

        // RVA: 0x1C130D8
        protected virtual void CompleteLoopStartDelay()
        {
            handler.OnCompleteLoopStartDelay();
            stateMachine.Set(MarqueeState.Duration);
        }

        // RVA: 0x1C1319C
        protected virtual void OnExitLoopStartDelay()
        {
        }

        // RVA: 0x1C131A0
        protected virtual void OnEnterKill()
        {
            handler.OnKillTransition();
        }

        // RVA: 0x1C13254
        protected virtual void OnEnterDone()
        {
        }

        // RVA: 0x1C13258
        protected virtual void OnEnterIfNeeded()
        {
            stateMachine.Set(MarqueeState.Done);
        }

        // RVA: 0x1C13274
        protected virtual bool InvalidScroll()
        {
            return MarqueeTransitionUtil.InvalidScroll(transitionProperty.Length, ViewportLength,
                transitionProperty.ScrollType);
        }

        // RVA: 0x1C133B0
        protected virtual void Update()
        {
            stateMachine.Update(Time.deltaTime);
        }

        // RVA: 0x1C133F4
        protected MarqueeTransitionBase()
        {
            stateMachine = new MarqueeStateMachine();
        }
    }
}
