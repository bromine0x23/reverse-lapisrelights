using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public abstract class GestureUmpireBehaviour : MonoBehaviour
    {
        protected static readonly int DisablePointeId; // 0x0
        [UnityEngine.SerializeField] protected bool isEnable;                       // 0x18
        [UnityEngine.SerializeField] protected bool useScreenPosition;              // 0x19

        // RVA: 0x1E19070 / 0x1E19078
        public bool IsEnable { get => isEnable; set => isEnable = value; }

        // RVA: 0x1E19084 / 0x1E1908C
        public virtual bool UseScreenPosition
        {
            get => useScreenPosition;
            set => useScreenPosition = value;
        }

        // RVA: 0x1E19098
        public virtual void OnPress(PointerEventData pressedPointer,
            HashSet<PointerEventData> pressedPointers) { }

        // RVA: 0x1E1909C
        public virtual void OnRelease(PointerEventData releasedPointer,
            HashSet<PointerEventData> pressedPointers) { }

        // RVA: 0x1E190A0
        public virtual void OnUpdate(HashSet<PointerEventData> pressedPointers) { }

        // RVA: 0x1E190A4
        public virtual void OnAutoUnlock() { }

        // RVA: 0x1E190A8
        protected GestureUmpireBehaviour()
        {
            isEnable = true;
        }

        // RVA: 0x1E190B8
        static GestureUmpireBehaviour()
        {
            DisablePointeId = int.MinValue;
        }

        public abstract bool IsEnableUpdate { get; }
        public abstract bool MayUnlock { get; }
        protected abstract Vector2 GetPosition(PointerEventData eventData);
    }
}
