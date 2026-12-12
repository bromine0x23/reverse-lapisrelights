// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.Droppable / DroppableEventData
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using Jigbox.Delegatable;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class DroppableEventData : DragAndDropEventData
    {
        [System.Runtime.CompilerServices.CompilerGenerated]
        private bool draggableInRectangle; // 0x28（<DraggableInRectangle>k__BackingField）

        public bool DraggableInRectangle
        {
            // RVA: 0x1E16420
            get { return draggableInRectangle; }
            // RVA: 0x1E16428
            set { draggableInRectangle = value; }
        }

        // RVA: 0x1E16418
        public DroppableEventData()
        {
        }
    }

    public class Droppable : UIBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IDropHandler, ICanvasRaycastFilter
    {
        [HideInInspector]
        [SerializeField]
        protected bool isEnable; // 0x18

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onEnter; // 0x20

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onExit; // 0x28

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onDrop; // 0x30

        protected DroppableEventData dropEventData; // 0x38
        protected RectTransform rectTransform;      // 0x40
        protected Bounds cachedBounds;              // 0x48
        protected Vector3 cachedPosition;           // 0x60
        protected Vector3 cachedScale;              // 0x6C
        protected bool rectTransformChanged;        // 0x78

        public bool IsEnable
        {
            // RVA: 0x1E158B4
            get { return isEnable; }
            // RVA: 0x1E158BC
            set { isEnable = value; }
        }

        public DelegatableList OnEnterDelegates
        {
            // RVA: 0x1E158C8
            get { return onEnter; }
        }

        public DelegatableList OnExitDelegates
        {
            // RVA: 0x1E158D0
            get { return onExit; }
        }

        public DelegatableList OnDropDelegates
        {
            // RVA: 0x1E158D8
            get { return onDrop; }
        }

        public RectTransform RectTransform
        {
            // RVA: 0x1E158E0
            get
            {
                if ((Object)rectTransform == null)
                {
                    rectTransform = transform as RectTransform;
                }

                return rectTransform;
            }
        }

        // RVA: 0x1E1598C
        public void AddEnterEvent(EventDelegate.Callback<DroppableEventData> callback)
        {
            onEnter.Add(new DroppableEventDelegate(callback));
        }

        // RVA: 0x1E15A6C
        public void AddExitEvent(EventDelegate.Callback<DroppableEventData> callback)
        {
            onExit.Add(new DroppableEventDelegate(callback));
        }

        // RVA: 0x1E15AEC
        public void AddDropEvent(EventDelegate.Callback<DroppableEventData> callback)
        {
            onDrop.Add(new DroppableEventDelegate(callback));
        }

        // RVA: 0x1E15B6C
        public virtual void OnPointerEnter(PointerEventData eventData)
        {
            if (!isEnable)
            {
                return;
            }

            if ((Object)eventData.pointerEnter == null)
            {
                return;
            }

            Draggable draggable = eventData.pointerEnter.GetComponent<Draggable>();
            if ((Object)draggable == null)
            {
                return;
            }

            if (!draggable.IsEnable || !draggable.IsDragging)
            {
                return;
            }

            dropEventData.DraggableInRectangle = true;
            dropEventData.Draggable = draggable;
            dropEventData.Droppable = this;
            draggable.OnEnterDroppable(this);
            dropEventData.EventData = eventData;

            if (onEnter.Count >= 1)
            {
                onEnter.Execute(dropEventData);
            }
        }

        // RVA: 0x1E15CFC
        public virtual void OnPointerExit(PointerEventData eventData)
        {
            if (!isEnable || !dropEventData.DraggableInRectangle)
            {
                return;
            }

            dropEventData.DraggableInRectangle = false;
            dropEventData.Draggable?.OnExitDroppable();
            dropEventData.Draggable = null;
            dropEventData.EventData = eventData;

            if (onExit.Count >= 1)
            {
                onExit.Execute(dropEventData);
            }
        }

        // RVA: 0x1E15DE0
        public virtual void OnDrop(PointerEventData eventData)
        {
            if (!isEnable || !dropEventData.DraggableInRectangle)
            {
                return;
            }

            if ((Object)dropEventData.Draggable.gameObject != (Object)eventData.pointerDrag)
            {
                return;
            }

            dropEventData.Draggable.OnSucceedDrop();
            dropEventData.EventData = eventData;

            if (onDrop.Count >= 1)
            {
                onDrop.Execute(dropEventData);
            }

            dropEventData.DraggableInRectangle = false;
        }

        // RVA: 0x1E15F04
        public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (!isActiveAndEnabled || !isEnable)
            {
                return true;
            }

            if (rectTransformChanged ||
                RectTransform.position != cachedPosition ||
                RectTransform.lossyScale != cachedScale)
            {
                cachedBounds = RectTransformUtils.GetBounds(RectTransform);
                cachedPosition = RectTransform.position;
                cachedScale = RectTransform.lossyScale;
                rectTransformChanged = false;
            }

            Vector3 worldPoint;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)transform, screenPoint, eventCamera, out worldPoint);

            return worldPoint.x >= cachedBounds.min.x && worldPoint.x <= cachedBounds.max.x &&
                   worldPoint.y >= cachedBounds.min.y && worldPoint.y <= cachedBounds.max.y;
        }

        // RVA: 0x1E16228
        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            rectTransformChanged = true;
        }

        // RVA: 0x1E16254
        protected virtual void OnApplicationPause(bool pause)
        {
            if (!pause || !isEnable || !dropEventData.DraggableInRectangle)
            {
                return;
            }

            dropEventData.DraggableInRectangle = false;
            dropEventData.Draggable = null;

            if (onExit.Count >= 1)
            {
                onExit.Execute(dropEventData);
            }
        }

        // RVA: 0x1E16310
        public Droppable()
        {
            isEnable = true;
            onEnter = new DelegatableList();
            onExit = new DelegatableList();
            onDrop = new DelegatableList();
            dropEventData = new DroppableEventData();
            cachedPosition = Vector3.zero;
            cachedScale = Vector3.one;
        }

        public class DroppableEventDelegate : EventDelegate<DroppableEventData>
        {
            // RVA: 0x1E15A0C
            public DroppableEventDelegate(EventDelegate.Callback<DroppableEventData> eventDelegate) : base(eventDelegate)
            {
            }
        }
    }
}
