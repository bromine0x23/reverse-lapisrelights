using System;
using Jigbox.Delegatable;
using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Components
{
    public abstract class ScrollSelectViewBase : VirtualCollectionView<IScrollSelectLayout>
    {
        public enum ScrollSelectLoopType
        {
            None = 0,
            Loop = 1,
        }

        protected static float DefaultVelocityToAdjustCoefficient; // 0x0

        [UnityEngine.SerializeField] protected ScrollSelectViewTransition transition;                 // 0x80
        [UnityEngine.SerializeField] protected ScrollSelectViewInputProxy inputProxy;                 // 0x88
        [UnityEngine.SerializeField] protected RaycastValidator raycastValidator;                     // 0x90
        [UnityEngine.SerializeField] protected DelegatableList onSelect;                              // 0x98
        [UnityEngine.SerializeField] protected DelegatableList onDeselect;                            // 0xA0
        [UnityEngine.SerializeField] protected DelegatableList onAdjustComplete;                      // 0xA8
        protected Scrollbar cachedScrollBar;                             // 0xB0
        protected ScrollSelectViewScrollBarInputProxy scrollBarInputProxy; // 0xB8

        // RVA: 0x1C1E4D4 / 0x1C1E594
        public ScrollSelectLoopType LoopType
        {
            get => Model.LoopType;
            set => Model.LoopType = value;
        }

        // RVA: 0x1C1E668 / 0x1C1E728
        public float CellSize { get => Model.CellSize; set => Model.CellSize = value; }

        // RVA: 0x1C1E7FC
        public Vector2 CellPivot => Model.CellPivot;

        // RVA: 0x1C1E8C0 / 0x1C1E984
        public float Spacing { get => Model.Spacing; set => Model.Spacing = value; }

        // RVA: 0x1C1EA58 / 0x1C1EB1C
        public float SelectedCellPositionRate
        {
            get => Model.SelectedCellPositionRate;
            set => Model.SelectedCellPositionRate = value;
        }

        // RVA: 0x1C1EBF0
        public int SelectedCellIndex => Model.SelectedCellIndex;

        // RVA: 0x1C1ECB4
        protected virtual float VelocityToAdjustCoefficient => DefaultVelocityToAdjustCoefficient;

        // RVA: 0x1C1ED1C
        public DelegatableList OnSelect => onSelect;
        // RVA: 0x1C1ED24
        public DelegatableList OnDeselect => onDeselect;
        // RVA: 0x1C1ED2C
        public DelegatableList OnAdjustComplete => onAdjustComplete;

        // RVA: 0x1C1ED34
        public override Vector2 ScrollOriginPoint => Model.ScrollOriginPoint;

        // RVA: 0x1C1EDF8
        protected sealed override Vector2 HeaderFooterSize => Vector2.zero;
        // RVA: 0x1C1EE58
        protected sealed override Vector2 HeaderSize => Vector2.zero;

        // RVA: 0x1C1EEB8 / 0x1C1EF7C
        public float SelectedCellHeadSpacing
        {
            get => Model.SelectedCellHeadSpacing;
            set => Model.SelectedCellHeadSpacing = value;
        }

        // RVA: 0x1C1F050 / 0x1C1F114
        public float SelectedCellTailSpacing
        {
            get => Model.SelectedCellTailSpacing;
            set => Model.SelectedCellTailSpacing = value;
        }

        // RVA: 0x1C1F1E8
        protected virtual bool IsDraggingInputProxy
            => inputProxy.IsDragging || (scrollBarInputProxy != null && scrollBarInputProxy.IsDragging);

        // RVA: 0x1C1F2A0
        public override void BatchSerializeField()
        {
            Model.Padding = Padding;
            Model.ViewportSize = Viewport.rect.size;
            Content.sizeDelta = ContentFitSizeDelta;
        }

        // RVA: 0x1C1F490
        public override void MoveToOriginPoint() => RelayoutByIndex(0);

        // RVA: 0x1C1F4A4
        public override void FillCells(Func<GameObject> generator)
        {
            base.FillCells(generator);
            Model.UpdateCellIndex(cachedUpdateCell, true);
            OnSelectCell(Model.SelectedCell);
        }

        // RVA: 0x1C1F62C
        public override void RelayoutAllCells()
        {
            if (ScrollBar != null && cachedScrollBar != null && LoopType == ScrollSelectLoopType.Loop)
            {
                ScrollBar = null;
                cachedScrollBar.gameObject.SetActive(false);
            }
            if (ScrollBar == null && cachedScrollBar != null && LoopType == ScrollSelectLoopType.None)
            {
                ScrollBar = cachedScrollBar;
                ScrollBar.gameObject.SetActive(true);
            }

            Content.sizeDelta = ContentFitSizeDelta;
            RelayoutByIndex(0);
        }

        // RVA: 0x1C1F858
        public virtual void RelayoutAllCells(bool isLoop)
        {
            Model.LoopType = isLoop ? ScrollSelectLoopType.Loop : ScrollSelectLoopType.None;
            RelayoutAllCells();
        }

        // RVA: 0x1C1F944
        public virtual void JumpByIndex(int index)
        {
            if (gameObject.activeInHierarchy) RelayoutByIndex(index);
        }

        // RVA: 0x1C1F9A0
        public virtual void MoveByIndex(int index, float duration)
        {
            if (!gameObject.activeInHierarchy || !Model.HasManagedCells || VirtualCellCount < 1) return;

            if (duration > 0f)
            {
                StopAdjustTransition();
                ScrollRect.StopMovement();
                int offset = Model.GetNearIndexOffset(Model.SetMoveToCellIndex(index));
                AdjustSelectedCell(CalculateChangeSelectCellDistance(offset), duration);
                if (raycastValidator != null) raycastValidator.IsValid = false;
                return;
            }

            JumpByIndex(index);
        }

        // RVA: 0x1C1FCB8
        public virtual void MoveByOffset(int offsetIndex, float duration)
        {
            if (!gameObject.activeInHierarchy || !Model.HasManagedCells || VirtualCellCount < 1) return;

            int offset = Model.GetValidCellOffset(offsetIndex);
            if (offset == 0) return;

            if (duration > 0f)
            {
                StopAdjustTransition();
                ScrollRect.StopMovement();
                AdjustSelectedCell(CalculateChangeSelectCellDistance(offset), duration);
                if (raycastValidator != null) raycastValidator.IsValid = false;
                return;
            }

            JumpByIndex(Model.SelectedCellIndex + offset);
        }

        // RVA: 0x1C1FFC4
        public void AddSelectEvent(EventDelegate<GameObject, int>.Callback callback)
            => onSelect.Add(new VirtualCollectionUpdateDelegate(callback));

        // RVA: 0x1C20050
        public void AddDeselectEvent(EventDelegate<GameObject, int>.Callback callback)
            => onDeselect.Add(new VirtualCollectionUpdateDelegate(callback));

        // RVA: 0x1C200DC
        public void AddAdjustCompleteEvent(EventDelegate<GameObject, int>.Callback callback)
            => onAdjustComplete.Add(new VirtualCollectionUpdateDelegate(callback));

        // RVA: 0x1C20168
        public virtual void SlideContent()
        {
            if (LoopType == ScrollSelectLoopType.None) return;

            Vector3 origin = (Vector3)ScrollOriginPoint;
            Vector3 delta = origin - Content.localPosition;
            Model.SlideScrollPosition(ScrollPosition);
            Content.localPosition = (Vector3)ScrollOriginPoint;

            foreach (var cell in Model.ManagedCells)
            {
                cell.RectTransform.localPosition -= delta;
            }

            if (transition != null) transition.UpdateBasePosition();
        }

        // RVA: 0x1C2059C
        public virtual void AdjustPositionIfNeeded()
        {
            if (!Model.HasManagedCells || VirtualCellCount < 1) return;
            float velocity = Velocity;
            if (velocity == 0f) return;
            if (Math.Abs(velocity) * VelocityToAdjustCoefficient > CellSize)
            {
                if (LoopType == ScrollSelectLoopType.Loop) return;
                if (Model.SelectedCellIndex >= 1 && Model.SelectedCellIndex < Model.VirtualCellCount - 1) return;
            }
            AdjustPosition();
        }

        // RVA: 0x1C208CC
        public virtual void AdjustPosition()
        {
            if (!Model.HasManagedCells || VirtualCellCount < 1) return;
            Model.SetMoveToCellIndex(Model.SelectedCellIndex);
            ScrollRect.StopMovement();
            AdjustSelectedCell(Model.SelectedCellPositionDeltaForAdjust);
        }

        // RVA: 0x1C20BC4
        public virtual void StopAdjustTransition()
        {
            if (transition != null) transition.Stop();
            if (raycastValidator != null) raycastValidator.IsValid = true;
        }

        // RVA: 0x1C20CB4
        public virtual void ChangeSelectCellOrAdjust(Vector3 position)
        {
            if (!Model.HasManagedCells || VirtualCellCount < 1) return;

            ScrollSelectRectTransform selected = Model.SelectedCell;
            foreach (var indexed in Model.ManagedCells)
            {
                if (!RectTransformUtils.GetBounds(indexed.RectTransform).Contains(position)) continue;
                if (!indexed.RectTransform.gameObject.activeInHierarchy) break;
                var cell = indexed as ScrollSelectRectTransform;
                Vector3 distance = CalculateChangeSelectCellDistance(cell.PositionIndex - selected.PositionIndex);
                if (distance.x == 0f && distance.y == 0f) return;
                Model.SetMoveToCellIndex(cell.Index);
                AdjustSelectedCell(distance);
                return;
            }

            if (Model.SelectedCellDelta == 0f) return;
            Model.SetMoveToCellIndex(selected.Index);
            AdjustSelectedCell(Model.SelectedCellPositionDeltaForAdjust);
        }

        // RVA: 0x1C21324
        public virtual int GetMoveIndexCount(int index) => Model.GetMoveIndexCount(index);

        // RVA: 0x1C213F8
        public virtual int GetMoveOffsetCount(int offsetIndex) => Model.GetMoveOffsetCount(offsetIndex);

        // RVA: 0x1C214CC
        public sealed override int CellIndex(Vector2 position) => throw new NotImplementedException();

        // RVA: 0x1C2152C
        public override void ClearAllCells()
        {
            StopAdjustTransition();
            ScrollRect.StopMovement();
            base.ClearAllCells();
        }

        // RVA: 0x1C215BC
        protected virtual void RelayoutByIndex(int index)
        {
            StopAdjustTransition();
            ScrollRect.StopMovement();
            if (!Model.HasManagedCells || VirtualCellCount < 1) return;

            OnDeselectCell(Model.SetSelectedCellIndex(index));
            Content.localPosition = Model.MoveToSelectedCell();
            Model.UpdateCellIndex(cachedUpdateCell);

            foreach (var cell in Model.ManagedCells) UpdateCellTransform(cell);

            OnSelectCell(Model.SelectedCell);
            OnCompleteAdjust();
        }

        // RVA: 0x1C21A84
        protected override void UpdateCell(IndexedRectTransform cell, int index) => UpdateCellTransform(cell);

        // RVA: 0x1C21A90
        protected virtual void UpdateCellIndex(IndexedRectTransform cell, int index)
        {
            bool active = index >= 0 && VirtualCellCount > index;
            cell.Index = index;

            GameObject go = cell.RectTransform.gameObject;
            go.SetActive(active);
            (cell as ScrollSelectRectTransform).UpdateScrollSelectCellIndex();
            if (!active) return;
            if (OnUpdateCellDelegates.Count < 1) return;
            OnUpdateCellDelegates.Execute(new object[] { go, index });
        }

        // RVA: 0x1C21C50
        protected virtual void OnSelectCell(IndexedRectTransform cell)
        {
            if (onSelect.Count >= 1)
            {
                var go = cell.RectTransform.gameObject;
                if (go.activeSelf) onSelect.Execute(new object[] { go, cell.Index });
            }
            if (!IsDraggingInputProxy) AdjustPositionIfNeeded();
        }

        // RVA: 0x1C21DE0
        protected virtual void OnDeselectCell(IndexedRectTransform cell)
        {
            if (onDeselect.Count < 1) return;
            var go = cell.RectTransform.gameObject;
            if (go.activeSelf) onDeselect.Execute(new object[] { go, cell.Index });
        }

        // RVA: 0x1C21F44
        protected virtual void OnCompleteAdjust()
        {
            if (onAdjustComplete.Count >= 1)
            {
                var cell = Model.SelectedCell;
                onAdjustComplete.Execute(new object[]
                {
                    cell.RectTransform.gameObject, Model.SelectedCellIndex
                });
            }
            if (raycastValidator != null) raycastValidator.IsValid = true;
        }

        // RVA: 0x1C221D4
        protected virtual void AdjustSelectedCell(Vector3 distance)
        {
            if (transition == null) return;
            transition.Adjust(distance);
            scrollRect.velocity = Vector2.zero;
        }

        // RVA: 0x1C222C0
        protected virtual void AdjustSelectedCell(Vector3 distance, float duration)
        {
            if (transition == null) return;
            transition.Adjust(distance, duration);
            scrollRect.velocity = Vector2.zero;
        }

        // RVA: 0x1C223B4
        protected virtual void RelayoutMoveToCell()
        {
            if (transition != null && transition.IsWorkingAdjust)
                RelayoutByIndex(Model.MoveToCellIndex);
            else if (Model.SelectedCellDelta != 0f)
                RelayoutByIndex(Model.SelectedCellIndex);
        }

        // RVA: 0x1C225E8
        protected virtual void Awake()
        {
            if (transition != null) transition.Init(Content, OnCompleteAdjust);
            if (inputProxy != null) inputProxy.Init(this);
            if (scrollRect != null) scrollRect.movementType = ScrollRect.MovementType.Clamped;

            cachedScrollBar = ScrollBar;
            if (cachedScrollBar != null)
            {
                scrollBarInputProxy = cachedScrollBar.gameObject
                    .GetComponent<ScrollSelectViewScrollBarInputProxy>();
                if (scrollBarInputProxy == null)
                {
                    scrollBarInputProxy = cachedScrollBar.gameObject
                        .AddComponent<ScrollSelectViewScrollBarInputProxy>();
                }
                scrollBarInputProxy.Init(this);
            }
        }

        // RVA: 0x1C22860
        protected override void OnEnable()
        {
            base.OnEnable();
            cachedUpdateCell = UpdateCellIndex;
        }

        // RVA: 0x1C22924
        protected override void OnDisable()
        {
            base.OnDisable();
            if (inputProxy != null) inputProxy.Refresh();
            if (scrollBarInputProxy != null) scrollBarInputProxy.Refresh();
        }

        // RVA: 0x1C229EC
        protected override void LateUpdate()
        {
            if (requestHandler != null)
            {
                requestHandler();
                requestHandler = null;
            }
            if (Model.SyncScrollPosition(ScrollPosition))
            {
                IndexedRectTransform previous = Model.UpdateSelectedCellIndex();
                if (previous != null) OnDeselectCell(previous);
                Model.UpdateCellIndex(cachedUpdateCell);
                foreach (var cell in Model.ManagedCells) UpdateCellTransform(cell);
                if (previous != null) OnSelectCell(Model.SelectedCell);
            }
            if (!IsDraggingInputProxy && Model.HasManagedCells && VirtualCellCount > 0)
                CorrectScrollPosition();
        }

        // RVA: 0x1C22EC8
        protected ScrollSelectViewBase()
        {
            onSelect = new DelegatableList();
            onDeselect = new DelegatableList();
            onAdjustComplete = new DelegatableList();
        }

        // RVA: 0x1C22F70
        static ScrollSelectViewBase()
        {
            DefaultVelocityToAdjustCoefficient = 0.22222222f;
        }

        protected abstract float Velocity { get; }
        protected abstract Scrollbar ScrollBar { get; set; }
        protected abstract void CorrectScrollPosition();
        protected abstract Vector3 CalculateChangeSelectCellDistance(int indexOffset);
    }
}
