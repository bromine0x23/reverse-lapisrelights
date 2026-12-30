using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class TileViewBase : VirtualCollectionView<ITilingLayout>
    {
        [UnityEngine.SerializeField] private Vector2 cellSize;    // 0x80
        [UnityEngine.SerializeField] private Vector2 cellPivot;   // 0x88
        [UnityEngine.SerializeField] private Vector2 spacing;     // 0x90

        // RVA: 0x1921964 / 0x1921A24
        public Vector2 CellSize
        {
            get => Model.CellSize;
            set
            {
                cellSize = value;
                Model.CellSize = value;
            }
        }

        // RVA: 0x1921B04 / 0x1921BC8
        public Vector2 CellPivot
        {
            get => Model.CellPivot;
            set
            {
                cellPivot = value;
                Model.CellPivot = value;
            }
        }

        // RVA: 0x1921CA8 / 0x1921D6C
        public Vector2 Spacing
        {
            get => Model.Spacing;
            set
            {
                spacing = value;
                Model.Spacing = value;
            }
        }

        // RVA: 0x1921E4C
        public virtual Vector2 ViewportSize => Viewport.rect.size;

        // RVA: 0x1921E9C
        public virtual Vector2 ContentPreferredSize => Model.ContentPreferredSize;

        // RVA: 0x1921F60
        public override Vector2 ContentFitSizeDelta
        {
            get
            {
                Vector2 preferred = ContentPreferredSize + HeaderFooterSize;
                Vector2 viewportSize = Viewport.rect.size;
                return new Vector2(
                    Mathf.Max(0f, preferred.x - viewportSize.x),
                    Mathf.Max(0f, preferred.y - viewportSize.y));
            }
        }

        // RVA: 0x1922148
        public virtual int ColumnIndex(int cellIndex) => Model.ColumnIndex(cellIndex);

        // RVA: 0x192221C
        public virtual int RowIndex(int cellIndex) => Model.RowIndex(cellIndex);

        // RVA: 0x19222F0
        public override int CellIndex(Vector2 position)
        {
            var local = new Vector2(
                position.x + Content.rect.width * Content.pivot.x,
                Content.rect.height * Content.pivot.y - position.y);
            return Model.CellIndex(local);
        }

        // RVA: 0x19224C4
        public virtual int CellIndex(int rowIndex, int columnIndex)
            => Model.CellIndex(rowIndex, columnIndex);

        // RVA: 0x19225A0
        public override Vector2 CellPosition(int index)
            => OffsetPosition(Model.CellPosition(index) + HeaderFooterSize);

        // RVA: 0x192280C
        public virtual Vector2 CellPosition(int rowIndex, int columnIndex)
            => OffsetPosition(Model.CellPosition(rowIndex, columnIndex));

        // RVA: 0x19228F0
        public virtual void JumpByIndex(int index) => JumpByRate(RateByIndex(index), false);

        // RVA: 0x1922930
        public virtual void JumpByRateWithHeaderFooter(float rate) => JumpByRate(rate, true);

        // RVA: 0x1922944
        public override void BatchSerializeField()
        {
            Model.CellSize = cellSize;
            Model.CellPivot = cellPivot;
            Model.Spacing = spacing;
            base.BatchSerializeField();
        }

        // RVA: 0x1922B48
        protected override void UpdateCellTransform(IndexedRectTransform cell)
        {
            if (cell == null) return;
            cell.SetCellTransform(CellPosition(cell.Index), CellSize, Content.pivot);
        }

        // RVA: 0x19226E4
        protected Vector2 OffsetPosition(Vector2 position)
        {
            var content = Content;
            return new Vector2(
                position.x - content.rect.width * content.pivot.x,
                content.rect.height * (1f - content.pivot.y) - position.y);
        }

        // RVA: 0x1922D64
        protected TileViewBase()
        {
            cellSize = TileModelBase.DefaultCellSize;
            cellPivot = TileModelBase.DefaultCellPivot;
            spacing = TileModelBase.DefaultSpacing;
        }

        public abstract float ScrollRate { get; }
        public abstract float ContentPositionRate { get; }
        public abstract float RateByIndex(int index);
        public abstract void JumpByRate(float rate);
        protected abstract void JumpByRate(float rate, bool withHeaderFooter);
    }
}
