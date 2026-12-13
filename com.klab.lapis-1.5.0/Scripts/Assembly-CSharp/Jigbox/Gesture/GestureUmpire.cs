using System;
using System.Collections.Generic;
using Jigbox.Components;
using Jigbox.Delegatable;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Gesture
{
    public interface IGestureEventData
    {
        Camera EventCamera { get; set; }
        RectTransform EventTarget { get; set; }
    }

    public class GestureEventHandler<T>
    {
        protected T type;                  // 0x10
        protected DelegatableList delegates; // 0x18

        // RVA: 0x2B28E2C
        public T Type => type;

        // RVA: 0x2B28E34
        public DelegatableList Delegates => delegates;

        // RVA: 0x2B28E3C
        public GestureEventHandler(T type)
        {
            this.type = type;
            delegates = new DelegatableList();
        }
    }

    public abstract class GestureUmpire<T, U, V> : GestureUmpireBehaviour
        where U : IGestureEventData
        where V : GestureEventHandler<T>
    {
        protected U data;             // 0x20
        protected List<V> handlers;   // 0x28

        // RVA: 0x2B2A540
        protected GestureUmpire()
        {
            handlers = new List<V>();
        }

        public abstract bool AddEvent(T type, EventDelegate.Callback<U> callback);

        // RVA: 0x2B29D08
        public bool AddEvent(T type, DelegatableObject.Callback callback)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(callback);
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x2B29DC0
        public bool AddEvent(T type, MonoBehaviour target, string methodName, object[] args)
        {
            var delegatable = new DelegatableObject();
            delegatable.SetEvent(target, methodName, args);
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x2B29E90
        public V GetHandler(T type)
        {
            if (handlers == null) return null;
            foreach (var handler in handlers)
            {
                if (EqualityComparer<T>.Default.Equals(handler.Type, type)) return handler;
            }
            return null;
        }

        // RVA: 0x2B2A0C0
        public V AddHandler(T type)
        {
            var handler = CreateHandler(type);
            handlers.Add(handler);
            return handler;
        }

        // RVA: 0x2B2A124
        public void RemoveHandler(T type)
        {
            for (int i = handlers.Count - 1; i >= 0; i--)
            {
                if (EqualityComparer<T>.Default.Equals(handlers[i].Type, type))
                {
                    handlers.RemoveAt(i);
                    return;
                }
            }
        }

        // RVA: 0x2B2A208
        public IEnumerable<V> GetHandlers() => handlers;

        // RVA: 0x2B2A280
        protected override Vector2 GetPosition(PointerEventData eventData)
        {
            var target = data.EventTarget;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                target, eventData.position, data.EventCamera, out var localPoint);
            return localPoint;
        }

        // RVA: 0x2B2A438
        protected void Dispatch(T type)
        {
            GetHandler(type)?.Delegates.Execute(data);
        }

        // RVA: 0x2B2A4B0
        protected void AddEvent(T type, DelegatableObject delegatable)
        {
            GetHandler(type)?.Delegates.Add(delegatable);
        }

        protected abstract V CreateHandler(T type);
    }

    public abstract class SinglePointerGestureUmpire<T, U, V> : GestureUmpire<T, U, V>
        where U : IGestureEventData
        where V : GestureEventHandler<T>
    {
        protected int currentPointerId; // 0x30

        // RVA: 0x2B2A5FC (VirtualPad) / 0x2B2AAC0 (object)
        public override bool IsEnableUpdate => currentPointerId != DisablePointeId;

        // RVA: 0x2B2A674 (VirtualPad) / 0x2B2AB38 (object)
        // RVA: 0x2B28660 (object)
        public override bool MayUnlock => IsEnable;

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
        // RVA: 0x2B28864 (object)
        protected bool ValidateRelease(PointerEventData pointer)
        {
            if (pointer == null) return false;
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
        where U : IGestureEventData
        where V : GestureEventHandler<T>
    {
        protected int primaryPointerId;   // 0x30
        protected int secondaryPointerId; // 0x34

        // RVA: 0x2B285AC (object)
        // [推断] 双指状态机按单指模式对称还原
        public override bool IsEnableUpdate
            => primaryPointerId != DisablePointeId && secondaryPointerId != DisablePointeId;

        // RVA: 0x2B28660 (object)
        public override bool MayUnlock => IsEnable;

        // RVA: 0x2B28714 (object)
        public override void OnAutoUnlock()
        {
            primaryPointerId = DisablePointeId;
            secondaryPointerId = DisablePointeId;
        }

        // RVA: 0x2B28790 (object)
        protected bool ValidatePress(PointerEventData pointer)
        {
            if (pointer == null) return false;
            if (primaryPointerId == DisablePointeId)
            {
                primaryPointerId = pointer.pointerId;
                return false;
            }
            if (secondaryPointerId == DisablePointeId)
            {
                secondaryPointerId = pointer.pointerId;
                return true;
            }
            return false;
        }

        // RVA: 0x2B28864 (object)
        protected bool ValidateRelease(PointerEventData pointer)
        {
            if (pointer == null) return false;
            if (pointer.pointerId != primaryPointerId && pointer.pointerId != secondaryPointerId)
                return false;
            primaryPointerId = DisablePointeId;
            secondaryPointerId = DisablePointeId;
            return true;
        }

        // RVA: 0x2B28944 (object)
        protected PointerEventData GetPrimaryPointer(HashSet<PointerEventData> pointers)
        {
            foreach (var pointer in pointers)
            {
                if (pointer.pointerId == primaryPointerId) return pointer;
            }
            return null;
        }

        // RVA: 0x2B28B1C (object)
        protected PointerEventData GetSecondaryPointer(HashSet<PointerEventData> pointers)
        {
            foreach (var pointer in pointers)
            {
                if (pointer.pointerId == secondaryPointerId) return pointer;
            }
            return null;
        }

        // RVA: 0x2B28CF4 (object)
        protected DualPointerGestureUmpire()
        {
            primaryPointerId = DisablePointeId;
            secondaryPointerId = DisablePointeId;
        }
    }
}
