using Jigbox.Collection;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class ListViewBase : VirtualCollectionView<IListLayout>
    {
        [UnityEngine.SerializeField] protected float cellSize;       // 0x80
        [UnityEngine.SerializeField] protected Vector2 cellPivot;    // 0x84
        [UnityEngine.SerializeField] protected float spacing;        // 0x8C

        // RVA: 0x1C0C7B4 / 0x1C0C874
        public float CellSize
        {
            get => Model.CellSize;
            set
            {
                cellSize = value;
                Model.CellSize = value;
            }
        }

        // RVA: 0x1C0C94C / 0x1C0CA10
        public Vector2 CellPivot
        {
            get => Model.CellPivot;
            set
            {
                cellPivot = value;
                Model.CellPivot = value;
            }
        }

        // RVA: 0x1C0CAF0 / 0x1C0CBB4
        public float Spacing
        {
            get => Model.Spacing;
            set
            {
                spacing = value;
                Model.Spacing = value;
            }
        }

        // RVA: 0x1C0CC8C
        public virtual void JumpByIndex(int index) => JumpByRate(RateByIndex(index), false);

        // RVA: 0x1C0CCCC
        public virtual void JumpByRateWithHeaderFooter(float rate) => JumpByRate(rate, true);

        // RVA: 0x1C0CCE0
        public override void BatchSerializeField()
        {
            Model.CellSize = cellSize;
            Model.CellPivot = cellPivot;
            Model.Spacing = spacing;
            base.BatchSerializeField();
        }

        // RVA: 0x1C0CEDC
        protected ListViewBase()
        {
            cellSize = ListModelBase.DefaultCellSize;
            cellPivot = ListModelBase.DefaultCellPivot;
            spacing = ListModelBase.DefaultSpacing;
        }

        public abstract float ScrollRate { get; }
        public abstract float ContentPositionRate { get; }
        public abstract float RateByIndex(int index);
        public abstract void JumpByRate(float rate);
        protected abstract void JumpByRate(float rate, bool withHeaderFooter);
    }
}
