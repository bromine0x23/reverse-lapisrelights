// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Delegatable.EventDelegate（泛型事件委托基类族）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（泛型共享实现）
// =============================================================================

using System;
using System.Reflection;
using UnityEngine;

namespace Jigbox.Delegatable
{
    // EventDelegate.Callback<T> 的宿主（dump 中未单独列出该外壳类型）
    public static class EventDelegate
    {
        public delegate void Callback<T>(T arg);
        public delegate void Callback<T0, T1>(T0 arg0, T1 arg1);
        public delegate void Callback<T0, T1, T2>(T0 arg0, T1 arg1, T2 arg2);
    }

    public abstract class EventDelegate<T> : IEventDelegate
    {
        protected EventDelegate.Callback<T> eventDelegate;

        // RVA: 0x2B25768 (Slot: 4)
        public UnityEngine.Object Target
        {
            get { return (UnityEngine.Object)eventDelegate.Target; }
        }

        // RVA: 0x2B257C4 (Slot: 5)
        public MethodInfo Method
        {
            get { return eventDelegate.Method; }
        }

        // RVA: 0x2B257E0
        protected EventDelegate(EventDelegate.Callback<T> eventDelegate)
        {
            this.eventDelegate = eventDelegate;
        }

        // RVA: 0x2B25814 (Slot: 6)
        public bool Invoke(object[] args)
        {
            if (args == null || args.Length < 1)   // 0x2B25858
            {
                return false;
            }

            Type argType = args[0].GetType();      // 0x2B25874
            if (argType != typeof(T) && !argType.IsAssignableFrom(typeof(T)))   // 0x2B258C8
            {
                return false;
            }

            eventDelegate((T)args[0]);             // 0x2B25964
            return true;
        }

        // RVA: 0x2B25990 (Slot: 7)
        public bool Equals(IEventDelegate other)
        {
            EventDelegate<T> typed = other as EventDelegate<T>;
            return typed != null && eventDelegate == typed.eventDelegate;   // 0x2B259F0
        }
    }

    public abstract class EventDelegate<T0, T1> : IEventDelegate
    {
        protected EventDelegate.Callback<T0, T1> eventDelegate;

        // RVA: 0x2B27180 (Slot: 4)
        public UnityEngine.Object Target
        {
            get { return (UnityEngine.Object)eventDelegate.Target; }
        }

        // RVA: 0x2B271DC (Slot: 5)
        public MethodInfo Method
        {
            get { return eventDelegate.Method; }
        }

        // RVA: 0x2B271F8
        protected EventDelegate(EventDelegate.Callback<T0, T1> eventDelegate)
        {
            this.eventDelegate = eventDelegate;
        }

        // RVA: 0x2B2722C (Slot: 6)
        public bool Invoke(object[] args)
        {
            if (args == null || args.Length < 2)   // 0x2B2727C
            {
                return false;
            }

            Type t0 = args[0].GetType();   // 0x2B27290
            Type t1 = args[1].GetType();   // 0x2B272B0
            if (t0 != typeof(T0) && !t0.IsAssignableFrom(typeof(T0)))   // 0x2B27320
            {
                return false;
            }
            if (t1 != typeof(T1) && !t1.IsAssignableFrom(typeof(T1)))   // 0x2B2736C
            {
                return false;
            }

            eventDelegate((T0)args[0], (T1)args[1]);
            return true;
        }

        // RVA: 0x2B2748C (Slot: 7)
        public bool Equals(IEventDelegate other)
        {
            EventDelegate<T0, T1> typed = other as EventDelegate<T0, T1>;
            return typed != null && eventDelegate == typed.eventDelegate;
        }
    }

    public abstract class EventDelegate<T0, T1, T2> : IEventDelegate
    {
        protected EventDelegate.Callback<T0, T1, T2> eventDelegate;

        // RVA: 0x2B2795C (Slot: 4)
        public UnityEngine.Object Target
        {
            get { return (UnityEngine.Object)eventDelegate.Target; }
        }

        // RVA: 0x2B279B8 (Slot: 5)
        public MethodInfo Method
        {
            get { return eventDelegate.Method; }
        }

        // RVA: 0x2B279D4
        protected EventDelegate(EventDelegate.Callback<T0, T1, T2> eventDelegate)
        {
            this.eventDelegate = eventDelegate;
        }

        // RVA: 0x2B27A08 (Slot: 6)
        public bool Invoke(object[] args)
        {
            if (args == null || args.Length < 3)   // 0x2B27A5C
            {
                return false;
            }

            Type t0 = args[0].GetType();
            Type t1 = args[1].GetType();
            Type t2 = args[2].GetType();
            if (t0 != typeof(T0) && !t0.IsAssignableFrom(typeof(T0)))
            {
                return false;
            }
            if (t1 != typeof(T1) && !t1.IsAssignableFrom(typeof(T1)))
            {
                return false;
            }
            if (t2 != typeof(T2) && !t2.IsAssignableFrom(typeof(T2)))
            {
                return false;
            }

            eventDelegate((T0)args[0], (T1)args[1], (T2)args[2]);
            return true;
        }

        // RVA: 0x2B27D4C (Slot: 7)
        public bool Equals(IEventDelegate other)
        {
            EventDelegate<T0, T1, T2> typed = other as EventDelegate<T0, T1, T2>;
            return typed != null && eventDelegate == typed.eventDelegate;
        }
    }
}
