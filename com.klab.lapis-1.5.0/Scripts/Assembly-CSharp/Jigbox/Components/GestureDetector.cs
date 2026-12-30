using System;
using System.Collections.Generic;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class GestureDetector : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [UnityEngine.SerializeField] protected bool isEnable = true;                 // 0x18
        [UnityEngine.SerializeField] protected RaycastArea raycastArea;              // 0x20
        [UnityEngine.SerializeField] protected SubmitColleague colleague;            // 0x28
        [UnityEngine.SerializeField] protected List<GestureUmpireBehaviour> umpires; // 0x30
        protected HashSet<PointerEventData> pressedPointers; // 0x38
        protected bool isRelease;                       // 0x40

        // RVA: 0x1E184D8 / 0x1E184E0
        public bool IsEnable
        {
            get => isEnable;
            set
            {
                if (isEnable == value) return;
                isEnable = value;
                if (raycastArea != null) raycastArea.raycastTarget = value;
            }
        }

        // RVA: 0x1E185AC
        public RaycastArea RaycastArea => raycastArea;

        // RVA: 0x1E185B4 / 0x1E185D0
        public Vector2 Size
        {
            get => raycastArea == null ? Vector2.zero : raycastArea.Size;
            set
            {
                if (raycastArea != null) raycastArea.Size = value;
            }
        }

        // RVA: 0x1E185EC
        public int PressedCount => pressedPointers == null ? 0 : pressedPointers.Count;

        // RVA: 0x1E1863C
        public virtual void OnPointerDown(PointerEventData eventData)
        {
            if (!isEnable) return;
            if (colleague == null) return;

            if (!colleague.IsEnable) colleague.GetLock();
            if (!colleague.IsEnable) return;

            isRelease = false;
            pressedPointers.Add(eventData);

            foreach (var umpire in umpires)
            {
                if (umpire == null || !umpire.IsEnable) continue;
                umpire.OnPress(eventData, pressedPointers);
            }
        }

        // RVA: 0x1E187EC
        public virtual void OnPointerUp(PointerEventData eventData)
        {
            if (!isEnable || colleague == null || !colleague.IsEnable) return;

            isRelease = true;
            pressedPointers.RemoveWhere(pointer => pointer == eventData);

            bool anyUpdate = false;
            foreach (var umpire in umpires)
            {
                if (umpire == null || !umpire.IsEnable) continue;
                umpire.OnRelease(eventData, pressedPointers);
                anyUpdate |= umpire.IsEnableUpdate;
            }
            if (!anyUpdate) isRelease = false;
        }

        // RVA: 0x1E18A14
        protected void AutoUnlock()
        {
            foreach (var umpire in umpires)
            {
                if (umpire == null || !umpire.IsEnable) continue;
                umpire.OnAutoUnlock();
            }
        }

        // RVA: 0x1E18B60
        protected virtual void Awake()
        {
            if (colleague == null) colleague = new SubmitColleague(this);
            colleague = new SubmitColleague(this, colleague.Group, colleague.CoolTime);
            colleague.SetAutoUnlockCallback(AutoUnlock);
        }

        // RVA: 0x1E18C24
        protected virtual void Update()
        {
            foreach (var umpire in umpires)
            {
                if (umpire == null || !umpire.IsEnable || !umpire.IsEnableUpdate) continue;
                umpire.OnUpdate(pressedPointers);
            }
        }

        // RVA: 0x1E18D8C
        protected virtual void LateUpdate()
        {
            if (!isRelease || colleague == null || !colleague.IsEnable) return;
            colleague.Unlock();
            pressedPointers.Clear();
            isRelease = false;
        }

        // RVA: 0x1E18E0C
        protected virtual void OnDisable()
        {
            if (colleague != null && colleague.IsEnable) colleague.Unlock();
            pressedPointers.Clear();
            isRelease = false;

            foreach (var umpire in umpires)
            {
                if (umpire == null || !umpire.IsEnable) continue;
                umpire.OnAutoUnlock();
            }
        }

        // RVA: 0x1E18F8C
        public GestureDetector()
        {
            isEnable = true;
            umpires = new List<GestureUmpireBehaviour>();
            pressedPointers = new HashSet<PointerEventData>();
        }
    }
}
