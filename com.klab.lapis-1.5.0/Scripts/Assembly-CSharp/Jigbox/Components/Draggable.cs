// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.Draggable / DraggableEventData / DragAndDropEventData
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//
//  说明：Draggable 本身不实现 EventSystem 的拖拽接口（dump 未列出接口）；
//  其拖拽回调由同物体上的 ButtonBase 通过 AddEvent(InputEventType.*) 转发。
// =============================================================================

using Jigbox.Delegatable;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public abstract class DragAndDropEventData
    {
        [System.Runtime.CompilerServices.CompilerGenerated]
        private Draggable draggable;   // 0x10（<Draggable>k__BackingField）
        [System.Runtime.CompilerServices.CompilerGenerated]
        private Droppable droppable;   // 0x18（<Droppable>k__BackingField）
        [System.Runtime.CompilerServices.CompilerGenerated]
        private PointerEventData eventData; // 0x20（<EventData>k__BackingField）

        public Draggable Draggable
        {
            // RVA: 0x1E13D18
            get { return draggable; }
            // RVA: 0x1E13D20
            set { draggable = value; }
        }

        public Droppable Droppable
        {
            // RVA: 0x1E13D28
            get { return droppable; }
            // RVA: 0x1E13D30
            set { droppable = value; }
        }

        public PointerEventData EventData
        {
            // RVA: 0x1E13D38
            get { return eventData; }
            // RVA: 0x1E13D40
            set { eventData = value; }
        }

        // RVA: 0x1E13D48（仅调用 Object..ctor）
        protected DragAndDropEventData()
        {
        }
    }

    public class DraggableEventData : DragAndDropEventData
    {
        [System.Runtime.CompilerServices.CompilerGenerated]
        private bool isSucceedDrop; // 0x28（<IsSucceedDrop>k__BackingField）

        public bool IsSucceedDrop
        {
            // RVA: 0x1E158A0
            get { return isSucceedDrop; }
            // RVA: 0x1E158A8
            set { isSucceedDrop = value; }
        }

        // RVA: 0x1E15898
        public DraggableEventData()
        {
        }
    }

    public class Draggable : UIBehaviour
    {
        // dump 中的 [RequireComponent] 未携带组件类型，无法恢复具体参数，此处省略。

        public enum BeginDragPermissiveDirection
        {
            All = 0,
            Left = 1,
            Right = 2,
            Up = 3,
            Down = 4,
            Vetical = 5,
            Horizontal = 6,
        }

        // dump 中该嵌套枚举无访问修饰符（internal），但 protected 字段要求类型可见，故提升为 public。
        protected enum DragState
        {
            None = 0,
            Standby = 1,
            Dragging = 2,
            Fumble = 3,
        }

        public enum PositionRestoreType
        {
            None = 0,
            Always = 1,
            FailedDrop = 2,
        }

        [HideInInspector]
        [SerializeField]
        protected bool isEnable; // 0x18

        [HideInInspector]
        [SerializeField]
        protected ButtonBase button; // 0x20

        [HideInInspector]
        [SerializeField]
        protected RectTransform dragArea; // 0x28

        [HideInInspector]
        [SerializeField]
        protected PositionRestoreType restoreType; // 0x30

        [HideInInspector]
        [SerializeField]
        protected float threshold; // 0x34

        [HideInInspector]
        [SerializeField]
        protected BeginDragPermissiveDirection permissiveDirection; // 0x38

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onBeginDrag; // 0x40

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onDrag; // 0x48

        [HideInInspector]
        [SerializeField]
        protected DelegatableList onEndDrag; // 0x50

        protected DragState state;       // 0x58
        protected Transform dragObject;  // 0x60
        protected Vector3 basePosition;  // 0x68
        protected Transform baseParent;  // 0x78
        protected int baseSiblingIndex;  // 0x80
        protected IDragHandler parentDraggableObject; // 0x88
        protected DraggableEventData dragEventData;   // 0x90

        public bool IsEnable
        {
            // RVA: 0x1E146A4
            get { return isEnable; }
            // RVA: 0x1E146AC
            set { isEnable = value; }
        }

        public RectTransform DragArea
        {
            // RVA: 0x1E146B8
            get { return dragArea; }
            // RVA: 0x1E146C0
            set { dragArea = value; }
        }

        public PositionRestoreType RestoreType
        {
            // RVA: 0x1E146C8
            get { return restoreType; }
            // RVA: 0x1E146D0
            set { restoreType = value; }
        }

        public float Threshold
        {
            // RVA: 0x1E146D8
            get { return threshold; }
            // RVA: 0x1E146E0
            set { threshold = value; }
        }

        public BeginDragPermissiveDirection PermissiveDirection
        {
            // RVA: 0x1E146E8
            get { return permissiveDirection; }
            // RVA: 0x1E146F0
            set { permissiveDirection = value; }
        }

        public DelegatableList OnBeginDragDelegates
        {
            // RVA: 0x1E146F8
            get { return onBeginDrag; }
        }

        public DelegatableList OnDragDelegates
        {
            // RVA: 0x1E14700
            get { return onDrag; }
        }

        public DelegatableList OnEndDragDelegates
        {
            // RVA: 0x1E14708
            get { return onEndDrag; }
        }

        public bool IsDragging
        {
            // RVA: 0x1E14710
            get { return state == DragState.Dragging; }
        }

        // RVA: 0x1E14720
        public void AddBeginDragEvent(EventDelegate<DraggableEventData>.Callback callback)
        {
            onBeginDrag.Add(new DraggableEventDelegate(callback));
        }

        // RVA: 0x1E14800
        public void AddDragEvent(EventDelegate<DraggableEventData>.Callback callback)
        {
            onDrag.Add(new DraggableEventDelegate(callback));
        }

        // RVA: 0x1E14880
        public void AddEndDragEvent(EventDelegate<DraggableEventData>.Callback callback)
        {
            onEndDrag.Add(new DraggableEventDelegate(callback));
        }

        // RVA: 0x1E14900
        public virtual void OnEnterDroppable(Droppable droppable)
        {
            dragEventData.Droppable = droppable;
        }

        // RVA: 0x1E1491C
        public virtual void OnExitDroppable()
        {
            dragEventData.Droppable = null;
        }

        // RVA: 0x1E14938
        public virtual void OnSucceedDrop()
        {
            dragEventData.IsSucceedDrop = true;
        }

        // RVA: 0x1E14958
        protected virtual void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (isEnable)
            {
                basePosition = transform.position;
                dragEventData.Draggable = this;
                dragEventData.Droppable = null;
                dragEventData.EventData = eventData;
            }

            (parentDraggableObject as IInitializePotentialDragHandler)?.OnInitializePotentialDrag(eventData);
        }

        // RVA: 0x1E14A84
        protected virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (isEnable)
            {
                state = DragState.Standby;
                dragEventData.EventData = eventData;
                BeginDrag();
                return;
            }

            state = DragState.Fumble;
            (parentDraggableObject as IBeginDragHandler)?.OnBeginDrag(eventData);
        }

        // RVA: 0x1E14B98
        protected virtual void OnDrag(PointerEventData eventData)
        {
            dragEventData.EventData = eventData;

            switch (state)
            {
                case DragState.Fumble:
                    (parentDraggableObject as IDragHandler)?.OnDrag(eventData);
                    break;
                case DragState.Dragging:
                    UpdateDrag();
                    break;
                case DragState.Standby:
                    TryBeginDrag(eventData);
                    break;
            }
        }

        // RVA: 0x1E14CC0
        protected virtual void OnEndDrag(PointerEventData eventData)
        {
            dragEventData.EventData = eventData;

            if (state == DragState.Dragging)
            {
                EndDrag();
            }

            if (state == DragState.Fumble)
            {
                (parentDraggableObject as IEndDragHandler)?.OnEndDrag(eventData);
            }
        }

        // RVA: 0x1E14DD4
        protected virtual void TryBeginDrag(PointerEventData eventData)
        {
            Vector2 delta = eventData.position - eventData.pressPosition;
            if (delta.sqrMagnitude < threshold * threshold)
            {
                return;
            }

            VectorDirectionUtils.Direction direction = GetDirection(delta);
            bool canBegin;
            switch (permissiveDirection)
            {
                case BeginDragPermissiveDirection.Left:
                    canBegin = direction == VectorDirectionUtils.Direction.Left;
                    break;
                case BeginDragPermissiveDirection.Right:
                    canBegin = direction == VectorDirectionUtils.Direction.Right;
                    break;
                case BeginDragPermissiveDirection.Up:
                    canBegin = direction == VectorDirectionUtils.Direction.Up;
                    break;
                case BeginDragPermissiveDirection.Down:
                    canBegin = direction == VectorDirectionUtils.Direction.Down;
                    break;
                case BeginDragPermissiveDirection.Vetical:
                    canBegin = direction == VectorDirectionUtils.Direction.Up ||
                               direction == VectorDirectionUtils.Direction.Down;
                    break;
                case BeginDragPermissiveDirection.Horizontal:
                    canBegin = direction == VectorDirectionUtils.Direction.Left ||
                               direction == VectorDirectionUtils.Direction.Right;
                    break;
                default:
                    canBegin = true;
                    break;
            }

            if (canBegin)
            {
                BeginDrag();
                return;
            }

            state = DragState.Fumble;
            (parentDraggableObject as IBeginDragHandler)?.OnBeginDrag(eventData);
        }

        // RVA: 0x1E14FBC
        protected virtual void BeginDrag()
        {
            state = DragState.Dragging;
            button.RaycastArea.enabled = false;

            GetDragObject();

            if ((Object)dragObject == transform)
            {
                baseParent = transform.parent;
                baseSiblingIndex = transform.GetSiblingIndex();
            }

            if ((Object)dragArea != null)
            {
                dragObject.SetParent(dragArea, false);
            }

            dragObject.position = PointerEventDataUtils.GetWorldPoint(dragEventData.EventData);

            if (onBeginDrag.Count >= 1)
            {
                onBeginDrag.Execute(dragEventData);
            }
        }

        // RVA: 0x1E15174
        protected virtual void UpdateDrag()
        {
            dragObject.position = PointerEventDataUtils.GetWorldPoint(dragEventData.EventData);

            if (onDrag.Count >= 1)
            {
                onDrag.Execute(dragEventData);
            }
        }

        // RVA: 0x1E1521C
        protected virtual void EndDrag()
        {
            if (onEndDrag.Count >= 1)
            {
                onEndDrag.Execute(dragEventData);
            }

            if ((Object)dragObject == transform && (Object)dragArea != null)
            {
                dragObject.SetParent(baseParent, false);
                dragObject.SetSiblingIndex(baseSiblingIndex);
            }

            switch (restoreType)
            {
                case PositionRestoreType.FailedDrop:
                    if ((Object)dragEventData.Droppable == null)
                    {
                        dragObject.position = basePosition;
                    }
                    break;
                case PositionRestoreType.Always:
                    dragObject.position = basePosition;
                    break;
            }

            ReleaseDragObject();

            button.RaycastArea.enabled = true;
            state = DragState.None;
            dragEventData.Droppable = null;
            dragEventData.IsSucceedDrop = false;
        }

        // RVA: 0x1E153F8
        protected virtual VectorDirectionUtils.Direction GetDirection(Vector2 vector)
        {
            return VectorDirectionUtils.GetDirection(vector);
        }

        // RVA: 0x1E15470
        protected virtual void GetDragObject()
        {
            dragObject = transform;
        }

        // RVA: 0x1E15498
        protected virtual void ReleaseDragObject()
        {
            dragObject = null;
        }

        // RVA: 0x1E154A0
        protected override void OnTransformParentChanged()
        {
            parentDraggableObject = null;

            Transform parent = transform.parent;
            if (parent != null)
            {
                parentDraggableObject = transform.parent.GetComponentInParent<IDragHandler>();
            }
        }

        // RVA: 0x1E1556C
        protected override void Awake()
        {
            Transform parent = transform.parent;
            if (parent != null)
            {
                parentDraggableObject = transform.parent.GetComponentInParent<IDragHandler>();
            }

            button.AddEvent(InputEventType.OnInitDrag, OnInitializePotentialDrag);
            button.AddEvent(InputEventType.OnBeginDrag, OnBeginDrag);
            button.AddEvent(InputEventType.OnDrag, OnDrag);
            button.AddEvent(InputEventType.OnEndDrag, OnEndDrag);
        }

        // RVA: 0x1E15734
        protected virtual void OnApplicationPause(bool pause)
        {
            if (pause && isEnable && state == DragState.Dragging)
            {
                OnExitDroppable();
                EndDrag();
            }
        }

        // RVA: 0x1E15798
        public Draggable()
        {
            isEnable = true;
            restoreType = PositionRestoreType.FailedDrop;
            onBeginDrag = new DelegatableList();
            onDrag = new DelegatableList();
            onEndDrag = new DelegatableList();
            basePosition = Vector3.zero;
            dragEventData = new DraggableEventData();
        }

        public class DraggableEventDelegate : EventDelegate<DraggableEventData>
        {
            // RVA: 0x1E147A0
            public DraggableEventDelegate(EventDelegate<DraggableEventData>.Callback eventDelegate) : base(eventDelegate)
            {
            }
        }
    }
}
