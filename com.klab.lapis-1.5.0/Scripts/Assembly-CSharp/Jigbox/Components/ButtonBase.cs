// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.ButtonBase / ButtonBase.EventEntry
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//
//  说明：ButtonBase 自身实现 EventSystem 指针/拖拽接口，并把事件转发给
//  按 InputEventType 分组的 DelegatableList。Draggable 通过 AddEvent 挂接。
// =============================================================================

using System.Collections.Generic;
using Jigbox.Delegatable;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public class ButtonBase : InputBehaviour
    {
        [HideInInspector]
        [SerializeField]
        protected RaycastArea raycastArea; // 0x18

        [HideInInspector]
        [SerializeField]
        protected bool clickable; // 0x20

        [HideInInspector]
        [SerializeField]
        // dump 中另有 [FormerlySerializedAs]，但参数值不可恢复，此处省略。
        protected SubmitColleague colleague; // 0x28

        [HideInInspector]
        [SerializeField]
        protected List<EventEntry> entries; // 0x30

        [HideInInspector]
        [SerializeField]
        protected GraphicGroup graphicGroup; // 0x38

        protected GraphicComponentInfo imageInfo; // 0x40
        protected bool isRelease;                 // 0x48
        protected bool isSelected;                // 0x49
        protected int pointerId;                  // 0x4C

        public RaycastArea RaycastArea
        {
            // RVA: 0x1E0E120
            get { return raycastArea; }
        }

        public Vector2 Size
        {
            // RVA: 0x1E0E128
            get { return raycastArea.Size; }
            // RVA: 0x1E0E144
            set { raycastArea.Size = value; }
        }

        public virtual bool Clickable
        {
            // RVA: 0x1E0E160
            get { return clickable; }
            // RVA: 0x1E0E168
            set
            {
                if (clickable == value)
                {
                    return;
                }

                clickable = value;

                if ((Object)raycastArea != null)
                {
                    raycastArea.raycastTarget = clickable;
                }
            }
        }

        public List<EventEntry> Entries
        {
            // RVA: 0x1E0E234
            get { return entries; }
        }

        public GraphicComponentInfo ImageInfo
        {
            // RVA: 0x1E0E23C
            get
            {
                if ((Object)graphicGroup != null)
                {
                    return graphicGroup.GraphicInfo;
                }

                if (imageInfo == null)
                {
                    imageInfo = new GraphicComponentInfo();
                    imageInfo.FindGraphicComponents(gameObject, true);
                }

                return imageInfo;
            }
        }

        // RVA: 0x1E0E324
        public bool AddEvent(InputEventType type, DelegatableObject.Callback callback)
        {
            DelegatableObject delegatable = new DelegatableObject();
            delegatable.SetEvent(callback);
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1E0E524
        public bool AddEvent(InputEventType type, MonoBehaviour target, string methodName, params object[] args)
        {
            DelegatableObject delegatable = new DelegatableObject();
            delegatable.SetEvent(target, methodName, args);
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1E0E5D4
        public bool AddEvent(InputEventType type, EventDelegate<PointerEventData>.Callback callback)
        {
            DelegatableObject delegatable = new DelegatableObject();
            delegatable.SetEvent(new ButtonDelegate(callback));
            AddEvent(type, delegatable);
            return true;
        }

        // RVA: 0x1E0E6F0
        public override void OnPointerDown(PointerEventData eventData)
        {
            if (!Clickable)
            {
                return;
            }

            if (colleague.IsEnable)
            {
                return;
            }

            if (isRelease)
            {
                return;
            }

            colleague.GetLock();

            if (!colleague.IsEnable)
            {
                return;
            }

            isRelease = false;
            pointerId = eventData.pointerId;
            Execute(InputEventType.OnPress, eventData);
            OnSelect();
            PressStart();
        }

        // RVA: 0x1E0E804
        public override void OnPointerUp(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                isRelease = true;
                OnDeselect();
                Execute(InputEventType.OnRelease, eventData);
                return;
            }

            if (IsValidReflesh(eventData) && !Clickable)
            {
                isRelease = true;
                isSelected = false;
            }
        }

        // RVA: 0x1E0E998
        public override void OnPointerClick(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                Execute(InputEventType.OnClick, eventData);
            }
        }

        // RVA: 0x1E0EA38
        public override void OnPointerEnter(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                OnSelect();
            }
        }

        // RVA: 0x1E0EA78
        public override void OnPointerExit(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                OnDeselect();
                return;
            }

            if (IsValidReflesh(eventData) && !Clickable)
            {
                isSelected = false;
            }
        }

        // RVA: 0x1E0EAE8
        public override void OnDrop(PointerEventData eventData)
        {
            if (!Clickable)
            {
                return;
            }

            if ((Object)eventData.pointerPress == null)
            {
                return;
            }

            ButtonBase button = eventData.pointerPress.GetComponent<ButtonBase>();
            if ((Object)button == null)
            {
                return;
            }

            if (!button.colleague.IsEnable)
            {
                return;
            }

            Execute(InputEventType.OnDrop, eventData);
        }

        // RVA: 0x1E0EC30
        public override void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                Execute(InputEventType.OnInitDrag, eventData);
            }
        }

        // RVA: 0x1E0ECD0
        public override void OnBeginDrag(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                Execute(InputEventType.OnBeginDrag, eventData);
            }
        }

        // RVA: 0x1E0ED70
        public override void OnDrag(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                Execute(InputEventType.OnDrag, eventData);
            }
        }

        // RVA: 0x1E0EE10
        public override void OnEndDrag(PointerEventData eventData)
        {
            if (IsValidEvent(eventData))
            {
                Execute(InputEventType.OnEndDrag, eventData);
            }
        }

        // RVA: 0x1E0E8F0
        protected bool IsValidEvent(PointerEventData eventData)
        {
            if (!Clickable)
            {
                return false;
            }

            if (!colleague.IsEnable)
            {
                return false;
            }

            return pointerId == eventData.pointerId;
        }

        // RVA: 0x1E0E958
        protected bool IsValidReflesh(PointerEventData eventData)
        {
            if (!colleague.IsEnable)
            {
                return false;
            }

            return pointerId == eventData.pointerId;
        }

        // RVA: 0x1E0EEB0
        protected void DisableRaycastInChildren()
        {
            foreach (Graphic graphic in ImageInfo.GetGraphics())
            {
                graphic.raycastTarget = graphic.gameObject == gameObject;
            }
        }

        // RVA: 0x1E0F1A0
        protected EventEntry GetEntry(InputEventType type)
        {
            foreach (EventEntry entry in entries)
            {
                if (entry.Type == type)
                {
                    return entry;
                }
            }

            return null;
        }

        // RVA: 0x1E0F2B4
        protected bool IsExistEvent(InputEventType type)
        {
            EventEntry entry = GetEntry(type);
            return entry != null && entry.Delegates.Count > 0;
        }

        // RVA: 0x1E0E3BC
        protected void AddEvent(InputEventType type, DelegatableObject delegatable)
        {
            EventEntry entry = GetEntry(type);
            if (entry == null)
            {
                entry = new EventEntry(type);
                entries.Add(entry);
            }

            entry.Delegates.Add(delegatable);
        }

        // RVA: 0x1E0F364
        protected virtual bool Execute(InputEventType type)
        {
            EventEntry entry = GetEntry(type);
            if (entry == null || entry.Delegates.Count < 1)
            {
                return false;
            }

            entry.Delegates.Execute();
            return true;
        }

        // RVA: -1（泛型共享 0x271A608）
        protected virtual bool Execute<T>(InputEventType type, T data)
        {
            EventEntry entry = GetEntry(type);
            if (entry == null || entry.Delegates.Count < 1)
            {
                return false;
            }

            entry.Delegates.Execute(data);
            return true;
        }

        // RVA: 0x1E0F3C0
        protected virtual void PressStart()
        {
        }

        // RVA: 0x1E0F3C4
        protected virtual void PressEnd()
        {
        }

        // RVA: 0x1E0F3C8
        protected virtual void AutoUnlock()
        {
            isRelease = false;
            isSelected = false;
            pointerId = int.MinValue;
        }

        // RVA: 0x1E0F3D8
        protected virtual void OnLongPress()
        {
        }

        // RVA: 0x1E0F3DC
        protected virtual void OnKeyRepeat()
        {
        }

        // RVA: 0x1E0F3E0
        protected virtual void OnSelect()
        {
            if (isSelected)
            {
                return;
            }

            isSelected = true;
            Execute(InputEventType.OnSelect);
        }

        // RVA: 0x1E0F408
        protected virtual void OnDeselect()
        {
            if (!isSelected)
            {
                return;
            }

            isSelected = false;
            Execute(InputEventType.OnDeselect);
        }

        // RVA: 0x1E0F42C
        protected virtual void OnUpdateSelected()
        {
        }

        // RVA: 0x1E0F430
        protected virtual void Init()
        {
            if ((Object)raycastArea == null)
            {
                raycastArea = GetComponent<RaycastArea>();
            }

            DisableRaycastInChildren();
            colleague.SetAutoUnlockCallback(AutoUnlock);
        }

        // RVA: 0x1E0F508
        protected virtual void Awake()
        {
            colleague = new SubmitColleague(this, colleague.Group, colleague.CoolTime);
            Init();
        }

        // RVA: 0x1E0F5A8
        protected virtual void LateUpdate()
        {
            if (!isRelease)
            {
                return;
            }

            if (!colleague.IsEnable)
            {
                return;
            }

            if (Clickable)
            {
                PressEnd();
            }

            colleague.Unlock();
            isRelease = false;
            isSelected = false;
            pointerId = int.MinValue;
        }

        // RVA: 0x1E0F628
        protected virtual void OnDisable()
        {
            if (!colleague.IsEnable)
            {
                return;
            }

            colleague.Unlock();
            isRelease = false;
            isSelected = false;
            pointerId = int.MinValue;
        }

        // RVA: 0x1E0F66C
        protected virtual void OnDestroy()
        {
            if (!colleague.IsEnable)
            {
                return;
            }

            colleague.Unlock();
            isRelease = false;
            isSelected = false;
            pointerId = int.MinValue;
        }

        // RVA: 0x1E0F6B0
        public ButtonBase()
        {
            clickable = true;
            entries = new List<EventEntry>();
            pointerId = int.MinValue;
        }

        [System.Serializable] public class EventEntry
        {
            [HideInInspector]
            [SerializeField]
            private InputEventType type; // 0x10

            [HideInInspector]
            [SerializeField]
            private DelegatableList delegates; // 0x18

            public InputEventType Type
            {
                // RVA: 0x1E0F738
                get { return type; }
            }

            public DelegatableList Delegates
            {
                // RVA: 0x1E0F740
                get { return delegates; }
            }

            // RVA: 0x1E0F2E8
            public EventEntry(InputEventType type)
            {
                this.type = type;
                delegates = new DelegatableList();
            }
        }

        public class ButtonDelegate : EventDelegate<PointerEventData>
        {
            // RVA: 0x1E0E690
            public ButtonDelegate(EventDelegate<PointerEventData>.Callback eventDelegate) : base(eventDelegate)
            {
            }
        }
    }
}
