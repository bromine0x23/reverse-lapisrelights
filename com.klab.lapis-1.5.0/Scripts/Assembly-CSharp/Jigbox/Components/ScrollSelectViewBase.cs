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

        protected ScrollSelectViewTransition transition;                 // 0x80
        protected ScrollSelectViewInputProxy inputProxy;                 // 0x88
        protected RaycastValidator raycastValidator;                     // 0x90
        protected DelegatableList onSelect;                              // 0x98
        protected DelegatableList onDeselect;                            // 0xA0
        protected DelegatableList onAdjustComplete;                      // 0xA8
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
        // [推断] 复杂分支以 IDA 调用序列还原，未逐一验证
        public virtual void MoveByIndex(int index, float duration)
        {
            if (!gameObject.activeInHierarchy) return;
            if (VirtualCellCount < 1) return;

            int target = Model.SetMoveToCellIndex(index);
            if (duration > 0f)
            {
                StopAdjustTransition();
                ScrollRect.StopMovement();
                RelayoutMoveToCell();
                AdjustPositionIfNeeded();
                return;
            }

            JumpByIndex(target);
        }

        // RVA: 0x1C1FCB8
        // [推断] 复杂分支以 IDA 调用序列还原，未逐一验证
        public virtual void MoveByOffset(int offsetIndex, float duration)
        {
            if (!gameObject.activeInHierarchy) return;
            if (VirtualCellCount < 1) return;

            int offset = Model.GetMoveOffsetCount(offsetIndex);
            if (offset == 0) return;

            if (duration > 0f)
            {
                StopAdjustTransition();
                ScrollRect.StopMovement();
                RelayoutMoveToCell();
                AdjustPositionIfNeeded();
                return;
            }

            JumpByIndex(SelectedCellIndex + offset);
        }

        // RVA: 0x1C1FFC4
        public void AddSelectEvent(EventDelegate.Callback<GameObject, int> callback)
            => onSelect.Add(new VirtualCollectionUpdateDelegate(callback));

        // RVA: 0x1C20050
        public void AddDeselectEvent(EventDelegate.Callback<GameObject, int> callback)
            => onDeselect.Add(new VirtualCollectionUpdateDelegate(callback));

        // RVA: 0x1C200DC
        public void AddAdjustCompleteEvent(EventDelegate.Callback<GameObject, int> callback)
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
        // [推断] 分支条件按 IDA 调用序列还原，未逐一验证
        public virtual void AdjustPositionIfNeeded()
        {
            if (Model.SelectedCellIndex < 0) return;
            if (Model.SelectedCellDelta == 0f) return;
            if (Mathf.Abs(Model.SelectedCellDelta) < CellSize * 0.5f) return;

            AdjustPosition();
        }

        // RVA: 0x1C208CC
        // [推断] 分支条件按 IDA 调用序列还原，未逐一验证
        public virtual void AdjustPosition()
        {
            if (Model.SelectedCellIndex < 0) return;

            int offset = Model.GetNearIndexOffset(SelectedCellIndex);
            if (offset == 0) return;

            IndexedRectTransform cell = Model.SetSelectedCellIndex(SelectedCellIndex + offset);
            Model.UpdateCellIndex(cachedUpdateCell);
            if (cell != null) OnSelectCell(cell);
            AdjustSelectedCell(CalculateChangeSelectCellDistance(offset));
        }

        // RVA: 0x1C20BC4
        public virtual void StopAdjustTransition()
        {
            if (transition != null) transition.Stop();
            if (raycastValidator != null) raycastValidator.IsValid = true;
        }

        // RVA: 0x1C20CB4
        // [推断] 选中最接近视口中心的单元，逐项比较后调用 ChangeSelectCellOrAdjust
        public virtual void ChangeSelectCellOrAdjust(Vector3 position)
        {
            if (Model.SelectedCellIndex < 0) return;

            IndexedRectTransform nearest = null;
            foreach (var indexed in Model.ManagedCells)
            {
                var cell = indexed as ScrollSelectRectTransform;
                if (cell == null) continue;
                if (!cell.RectTransform.gameObject.activeInHierarchy) continue;
                if (!RectTransformUtils.GetBounds(cell.RectTransform).Contains(position)) continue;

                if (nearest == null ||
                    (cell.RectTransform.position - position).sqrMagnitude <
                    (nearest.RectTransform.position - position).sqrMagnitude)
                {
                    nearest = cell;
                }
            }

            if (nearest != null) OnSelectCell(nearest);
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
        // [推断] 以 IDA 调用序列还原的重新布局流程
        protected virtual void RelayoutByIndex(int index)
        {
            StopAdjustTransition();
            if (!Model.HasManagedCells) return;

            SetSelectedCellIndexInternal(index);
            Content.localPosition = Model.MoveToSelectedCell();
            Model.UpdateCellIndex(cachedUpdateCell);

            foreach (var cell in Model.ManagedCells) UpdateCellTransform(cell);

            OnSelectCell(Model.SelectedCell);
            if (ScrollBar != null) ScrollBar.value = Model.GetOffsetScrollPosition();
        }

        private void SetSelectedCellIndexInternal(int index)
        {
            Model.SetSelectedCellIndex(index);
        }

        // RVA: 0x1C21A84
        protected override void UpdateCell(IndexedRectTransform cell, int index) => UpdateCellTransform(cell);

        // RVA: 0x1C21A90
        protected virtual void UpdateCellIndex(IndexedRectTransform cell, int index)
        {
            int count = VirtualCellCount;
            cell.Index = index;

            var rectTransform = cell.RectTransform;
            if (rectTransform == null) return;

            rectTransform.gameObject.SetActive(count > index);
            if (cell is ScrollSelectRectTransform selectCell) selectCell.UpdateScrollSelectCellIndex();

            if (count <= index) return;
            if (OnUpdateCellDelegates.Count < 1) return;
            OnUpdateCellDelegates.Execute(new object[] { rectTransform.gameObject, index });
        }

        // RVA: 0x1C21C50
        protected virtual void OnSelectCell(IndexedRectTransform cell)
        {
            if (onSelect.Count >= 1 && cell != null)
            {
                var go = cell.RectTransform.gameObject;
                if (go.activeSelf) onSelect.Execute(new object[] { go, cell.Index });
            }
            if (raycastValidator != null) raycastValidator.IsValid = false;
        }

        // RVA: 0x1C21DE0
        protected virtual void OnDeselectCell(IndexedRectTransform cell)
        {
            if (onDeselect.Count < 1 || cell == null) return;
            var go = cell.RectTransform.gameObject;
            if (go.activeSelf) onDeselect.Execute(new object[] { go, cell.Index });
        }

        // RVA: 0x1C21F44
        protected virtual void OnCompleteAdjust()
        {
            if (onAdjustComplete.Count >= 1)
            {
                var cell = Model.SelectedCell;
                if (cell != null)
                {
                    onAdjustComplete.Execute(new object[]
                    {
                        cell.RectTransform.gameObject, Model.SelectedCellIndex
                    });
                }
            }
            if (raycastValidator != null) raycastValidator.IsValid = true;
        }

        // RVA: 0x1C221D4
        protected virtual void AdjustSelectedCell(Vector3 distance)
        {
            if (transition != null) transition.Adjust(distance);
            if (ScrollRect != null) ScrollRect.normalizedPosition = Vector2.zero;
        }

        // RVA: 0x1C222C0
        protected virtual void AdjustSelectedCell(Vector3 distance, float duration)
        {
            if (transition != null) transition.Adjust(distance, duration);
            if (ScrollRect != null) ScrollRect.normalizedPosition = Vector2.zero;
        }

        // RVA: 0x1C223B4
        // [推断] 分支以 IDA 调用序列还原，未逐一验证
        protected virtual void RelayoutMoveToCell()
        {
            if (transition == null || !transition.IsWorkingAdjust) return;
            int index = Model.MoveToCellIndex;
            if (Model.SelectedCellDelta != 0f) index = Model.SelectedCellIndex;
            RelayoutByIndex(index);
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
        // [推断] 以 IDA 调用序列还原的 LateUpdate 流程
        protected override void LateUpdate()
        {
            base.LateUpdate();
            if (Model.HasManagedCells) RelayoutMoveToCell();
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
