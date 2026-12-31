using System;
using System.Collections.Generic;
using Jigbox.Components;
using Jigbox.Delegatable;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Gesture
{
    // 泛型共享实现的两组 RVA 依次为 Int32Enum 与 object。
    public interface IGestureEventData
    {
        Camera EventCamera { get; set; }
        RectTransform EventTarget { get; set; }
    }

    [System.Serializable] public class GestureEventHandler<T> where T : IConvertible
    {
        [UnityEngine.SerializeField] protected T type;                  // 0x10
        [UnityEngine.SerializeField] protected DelegatableList delegates; // 0x18

        // RVA: 0x2B28D98 / 0x2B28E2C
        public T Type => type;

        // RVA: 0x2B28DA0 / 0x2B28E34
        public DelegatableList Delegates => delegates;

        // RVA: 0x2B28DA8 / 0x2B28E3C
        public GestureEventHandler(T type)
        {
            this.type = type;
            delegates = new DelegatableList();
        }
    }

    public abstract class GestureUmpire<T, U, V> : GestureUmpireBehaviour
        where T : IConvertible
        where U : IGestureEventData
        where V : GestureEventHandler<T>
    {
        protected U data;             // 0x20
        [UnityEngine.SerializeField] protected List<V> handlers;   // 0x28

        // RVA: 0x2B29C4C / 0x2B2A540
        protected GestureUmpire()
        {
            handlers = new List<V>();
        }

        public abstract bool AddEvent(T type, EventDelegate<U>.Callback callback);

        // RVA: 0x2B29350 / 0x2B29D08
        public bool AddEvent(T type, DelegatableObject.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(callback);
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x2B29408 / 0x2B29DC0
        public bool AddEvent(T type, MonoBehaviour target, string methodName, params object[] args)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(target, methodName, args);
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x2B294D8 / 0x2B29E90
        public V GetHandler(T type)
        {
            foreach (var handler in handlers)
            {
                if (handler.Type.Equals(type)) return handler;
            }
            return null;
        }

        // RVA: 0x2B29768 / 0x2B2A0C0
        public V AddHandler(T type)
        {
            var handler = CreateHandler(type);
            handlers.Add(handler);
            return handler;
        }

        // RVA: 0x2B297CC / 0x2B2A124
        public void RemoveHandler(T type)
        {
            for (int i = 0; i < handlers.Count; i++)
            {
                if (handlers[i].Type.Equals(type))
                {
                    handlers.RemoveAt(i);
                    return;
                }
            }
        }

        // RVA: 0x2B29914 / 0x2B2A208
        // <GetHandlers>d__8 .ctor, Dispose, MoveNext, Current, Reset, Current, GetEnumerator ×2
        // RVA: 0x2B28EC0 / 0x2B28F00 / 0x2B28F04 / 0x2B28FCC / 0x2B28FD4 / 0x2B29034 / 0x2B2903C / 0x2B290E4 (Int32Enum)
        // RVA: 0x2B29108 / 0x2B29148 / 0x2B2914C / 0x2B29214 / 0x2B2921C / 0x2B2927C / 0x2B29284 / 0x2B2932C (object)
        public IEnumerable<V> GetHandlers()
        {
            for (int i = 0; i < handlers.Count; i++)
                yield return handlers[i];
        }

        // RVA: 0x2B2998C / 0x2B2A280
        protected override Vector2 GetPosition(PointerEventData eventData)
        {
            if (useScreenPosition) return eventData.position;
            var target = data.EventTarget;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                target, eventData.position, data.EventCamera, out var localPoint);
            return localPoint;
        }

        // RVA: 0x2B29B44 / 0x2B2A438
        protected void Dispatch(T type)
        {
            GetHandler(type)?.Delegates.Execute(data);
        }

        // RVA: 0x2B29BBC / 0x2B2A4B0
        protected void AddEvent(T type, DelegatableObject delegatable)
        {
            var handler = GetHandler(type) ?? AddHandler(type);
            handler.Delegates.Add(delegatable);
        }

        protected abstract V CreateHandler(T type);
    }

    public abstract class SinglePointerGestureUmpire<T, U, V> : GestureUmpire<T, U, V>
        where T : IConvertible
        where U : IGestureEventData
        where V : GestureEventHandler<T>
    {
        protected int currentPointerId; // 0x30

        // RVA: 0x2B2A5FC (VirtualPad) / 0x2B2AAC0 (object)
        public override bool IsEnableUpdate => currentPointerId != DisablePointeId;

        // RVA: 0x2B2A674 (VirtualPad) / 0x2B2AB38 (object)
        public override bool MayUnlock => !IsEnableUpdate;

        // RVA: 0x2B2A6A0 (VirtualPad) / 0x2B2AB64 (object)
        public override void OnAutoUnlock() => currentPointerId = DisablePointeId;

        // RVA: 0x2B2A710 (VirtualPad) / 0x2B2ABD4 (object)
        protected bool ValidatePress(PointerEventData pointer)
        {
            if (currentPointerId != DisablePointeId) return false;
            currentPointerId = pointer.pointerId;
            return true;
        }

        // RVA: 0x2B2A7B0 (VirtualPad) / 0x2B2AC74 (object)
        protected bool ValidateRelease(PointerEventData pointer)
        {
            if (pointer.pointerId != currentPointerId) return false;
            currentPointerId = DisablePointeId;
            return true;
        }

        // RVA: 0x2B2A850 (VirtualPad) / 0x2B2AD14 (object)
        protected PointerEventData GetCurrentPointer(HashSet<PointerEventData> pointers)
        {
            foreach (var pointer in pointers)
            {
                if (pointer.pointerId == currentPointerId) return pointer;
            }
            return null;
        }

        // RVA: 0x2B2AA28 (VirtualPad) / 0x2B2AEEC (object)
        protected SinglePointerGestureUmpire()
        {
            currentPointerId = DisablePointeId;
        }
    }

    public abstract class DualPointerGestureUmpire<T, U, V> : GestureUmpire<T, U, V>
        where T : IConvertible
        where U : IGestureEventData
        where V : GestureEventHandler<T>
    {
        protected int primaryPointerId;   // 0x30
        protected int secondaryPointerId; // 0x34

        // RVA: 0x2B27DC0 / 0x2B285AC
        public override bool IsEnableUpdate
            => primaryPointerId != DisablePointeId && secondaryPointerId != DisablePointeId;

        // RVA: 0x2B27E74 / 0x2B28660
        public override bool MayUnlock
            => primaryPointerId == DisablePointeId && secondaryPointerId == DisablePointeId;

        // RVA: 0x2B27F28 / 0x2B28714
        public override void OnAutoUnlock()
        {
            primaryPointerId = DisablePointeId;
            secondaryPointerId = DisablePointeId;
        }

        // RVA: 0x2B27FA4 / 0x2B28790
        protected bool ValidatePress(PointerEventData pointer)
        {
            if (secondaryPointerId != DisablePointeId) return false;
            if (primaryPointerId == DisablePointeId)
                primaryPointerId = pointer.pointerId;
            else
                secondaryPointerId = pointer.pointerId;
            return true;
        }

        // RVA: 0x2B28078 / 0x2B28864
        protected bool ValidateRelease(PointerEventData pointer)
        {
            if (pointer.pointerId == primaryPointerId)
                primaryPointerId = DisablePointeId;
            else if (pointer.pointerId == secondaryPointerId)
                secondaryPointerId = DisablePointeId;
            else
                return false;
            return true;
        }

        // RVA: 0x2B28158 / 0x2B28944
        protected PointerEventData GetPrimaryPointer(HashSet<PointerEventData> pointers)
        {
            foreach (var pointer in pointers)
            {
                if (pointer.pointerId == primaryPointerId) return pointer;
            }
            return null;
        }

        // RVA: 0x2B28330 / 0x2B28B1C
        protected PointerEventData GetSecondaryPointer(HashSet<PointerEventData> pointers)
        {
            foreach (var pointer in pointers)
            {
                if (pointer.pointerId == secondaryPointerId) return pointer;
            }
            return null;
        }

        // RVA: 0x2B28508 / 0x2B28CF4
        protected DualPointerGestureUmpire()
        {
            primaryPointerId = DisablePointeId;
            secondaryPointerId = DisablePointeId;
        }
    }
}
