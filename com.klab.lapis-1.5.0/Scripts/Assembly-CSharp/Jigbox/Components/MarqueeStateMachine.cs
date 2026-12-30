// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.MarqueeStateMachine
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;

namespace Jigbox.Components
{
    public sealed class MarqueeStateMachine
    {
        private class State
        {
            private Action onEnter;        // 0x10
            private Action<float> onUpdate; // 0x18
            private Action onExit;          // 0x20
            private int validateMask;       // 0x28

            // RVA: 0x1C1206C
            public State(Action onEnter, Action<float> onUpdate, Action onExit, int validateMask)
            {
                this.onEnter = onEnter;
                this.onUpdate = onUpdate;
                this.onExit = onExit;
                this.validateMask = validateMask;
            }

            // RVA: 0x1C12234
            public void Enter()
            {
                onEnter?.Invoke();
            }

            // RVA: 0x1C12260
            public void Update(float value)
            {
                onUpdate?.Invoke(value);
            }

            // RVA: 0x1C12220
            public void Exit()
            {
                onExit?.Invoke();
            }

            // RVA: 0x1C12210
            public bool IsValid(MarqueeState state)
            {
                return (validateMask & (int)state) > 0;
            }
        }

        private Dictionary<int, State> states; // 0x10
        private State current;                  // 0x18
        [System.Runtime.CompilerServices.CompilerGenerated]
        private MarqueeState stateType;         // 0x20（<StateType>k__BackingField）
        [System.Runtime.CompilerServices.CompilerGenerated]
        private bool changed;                   // 0x24（<Changed>k__BackingField）

        public MarqueeState StateType
        {
            // RVA: 0x1C11EE0
            get { return stateType; }
            // RVA: 0x1C11EE8
            private set { stateType = value; }
        }

        public bool Changed
        {
            // RVA: 0x1C11EF0
            get { return changed; }
            // RVA: 0x1C11EF8
            private set { changed = value; }
        }

        // RVA: 0x1C11F04
        public MarqueeStateMachine()
        {
            states = new Dictionary<int, State>();
            StateType = MarqueeState.Idle;
            Changed = false;
        }

        // RVA: 0x1C11F84
        public bool Add(MarqueeState stateType, Action onEnter = null, Action<float> onUpdate = null, Action onExit = null,
            int validateMask = 65535)
        {
            int key = (int)stateType;
            if (states.ContainsKey(key))
            {
                return false;
            }

            states.Add(key, new State(onEnter, onUpdate, onExit, validateMask));
            return true;
        }

        // RVA: 0x1C120BC
        public void Clear()
        {
            states.Clear();
            current = null;
        }

        // RVA: 0x1C1211C
        public bool Set(MarqueeState stateType)
        {
            State next;
            if (!states.TryGetValue((int)stateType, out next))
            {
                return false;
            }

            if ((int)StateType == (int)stateType)
            {
                return false;
            }

            if (!next.IsValid(StateType))
            {
                return false;
            }

            current?.Exit();

            Changed = false;
            StateType = stateType;
            current = next;
            next.Enter();
            return true;
        }

        // RVA: 0x1C12248
        public void Update(float value)
        {
            changed = false;
            current?.Update(value);
        }
    }
}
