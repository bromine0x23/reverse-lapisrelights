using System;
using System.Collections.Generic;

namespace Jigbox.Tween
{
    public sealed class TweenStateMachine
    {
        private class State
        {
            private Action onEnter;       // 0x10
            private Action<float> onUpdate; // 0x18
            private Action onExit;        // 0x20
            private int validateMask;     // 0x28

            // RVA: 0x1690348
            public State(Action onEnter, Action<float> onUpdate, Action onExit, int validateMask)
            {
                this.onEnter = onEnter;
                this.onUpdate = onUpdate;
                this.onExit = onExit;
                this.validateMask = validateMask;
            }

            // RVA: 0x16904EC
            // [推断] 位掩码判定
            public bool IsValid(TweenState state)
                => (validateMask & (1 << (int)state)) != 0;

            // RVA: 0x16904FC
            public void Exit() => onExit?.Invoke();

            // RVA: 0x1690510
            public void Enter() => onEnter?.Invoke();

            // RVA: 0x169053C
            public void Update(float value) => onUpdate?.Invoke(value);
        }

        private readonly Dictionary<int, State> states; // 0x10
        private State current;                          // 0x18

        // RVA: 0x16901BC / 0x16901C4
        public TweenState StateType { get; private set; }
        // RVA: 0x16901CC / 0x16901D4
        public bool Changed { get; private set; }

        // RVA: 0x16901E0
        public TweenStateMachine()
        {
            states = new Dictionary<int, State>();
            StateType = TweenState.Idle;
        }

        // RVA: 0x1690260
        public bool Add(TweenState stateType, Action onEnter, Action<float> onUpdate,
            Action onExit, int validateMask = 65535)
        {
            int key = (int)stateType;
            if (states.ContainsKey(key)) return false;

            states.Add(key, new State(onEnter, onUpdate, onExit, validateMask));
            return true;
        }

        // RVA: 0x1690398
        public void Clear()
        {
            states.Clear();
            current = null;
        }

        // RVA: 0x16903F8
        // [推断] 状态切换与校验顺序按调用序列还原
        public bool Set(TweenState stateType)
        {
            if (StateType == stateType) return false;
            if (!states.TryGetValue((int)stateType, out State next)) return false;

            if (current != null && !current.IsValid(stateType)) return false;

            current?.Exit();
            current = next;
            current.Enter();
            StateType = stateType;
            Changed = true;
            return true;
        }

        // RVA: 0x1690524
        public void Update(float value) => current?.Update(value);
    }
}
