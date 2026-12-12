using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListCellInfoModelVertical : AccordionListCellInfoModel
    {
        // RVA: 0x22A655C
        protected override AccordionListCellInfo CreateMainCellInfo(AccordionListNode node, Padding padding, bool isFirstNode, bool isLastNode)
        {
            float front = isFirstNode ? padding.Top : node.SpacingFront;
            float back = node.ChildAreaPadding.Top;
            Padding margin = node.Margin;
            var prefab = node.MainCellPrefab;
            return new AccordionListCellInfo(node, AccordionListCellType.Main, prefab, prefab.CellSize,
                prefab.IsVariable, front, back, front, 0f, padding, margin);
        }

        // RVA: 0x22A66C4
        protected override AccordionListCellInfo CreateOptionalCellInfo(AccordionListNode node, Padding padding, bool isFirstNode, bool isLastNode)
        {
            float front = node.ChildAreaPadding.Bottom;
            float back = isLastNode ? padding.Bottom : node.SpacingBack;
            if (!node.HasOptionalCell)
                return new AccordionListCellInfo(node, AccordionListCellType.Optional, null, 0f, false,
                    front, back, 0f, back, Padding.zero, Padding.zero);
            Padding margin = node.OptionalCellMargin;
            var prefab = node.OptionalCellPrefab;
            return new AccordionListCellInfo(node, AccordionListCellType.Optional, prefab, prefab.CellSize,
                prefab.IsVariable, front, back, 0f, back, padding, margin);
        }

        // RVA: 0x22A68BC
        protected override AccordionListCellInfo CreateChildAreaCellInfo(AccordionListNode node, Padding padding)
        {
            return new AccordionListCellInfo(node, AccordionListCellType.ChildArea, node.ChildAreaCellPrefab,
                0f, false, 0f, 0f, 0f, 0f, padding, Padding.zero);
        }

        // RVA: 0x22A69BC
        protected override Padding CreateChildrenPadding(AccordionListCellInfo cellInfo)
        {
            return new Padding(cellInfo.Padding.Left + cellInfo.Node.ChildAreaPadding.Left,
                cellInfo.Padding.Right + cellInfo.Node.ChildAreaPadding.Right,
                cellInfo.Node.ChildAreaPadding.Top,
                cellInfo.Node.ChildAreaPadding.Bottom);
        }

        // RVA: 0x22A6AF4
        public override Vector2 CellFrontPosition(AccordionListCellInfo cellInfo, bool withSpacing)
        {
            float position = cellInfo.CellPosition.y + cellInfo.Size * 0.5f;
            if (withSpacing) position += cellInfo.CurrentSpacingFront;
            return new Vector2(0f, position);
        }

        // RVA: 0x22A6B94
        public override Vector2 CellBackPosition(AccordionListCellInfo cellInfo, bool withSpacing)
        {
            float position = cellInfo.CellPosition.y - cellInfo.Size * 0.5f;
            if (withSpacing) position -= cellInfo.CurrentSpacingBack;
            return new Vector2(0f, position);
        }

        // RVA: 0x22A6C34
        public override float SimplifyCellFrontPosition(AccordionListCellInfo cellInfo, bool withSpacing) => CellFrontPosition(cellInfo, withSpacing).y;

        // RVA: 0x22A6C5C
        public override float SimplifyCellBackPosition(AccordionListCellInfo cellInfo, bool withSpacing) => CellBackPosition(cellInfo, withSpacing).y;

        // RVA: 0x22A6C84
        public override void CalculateCellPosition(Padding padding, Vector2 cellPivot)
        {
            if (CellInfos.Count == 0) return;
            var first = CellInfos[0];
            float previousSize = first.Size;
            float fraction = 1f - cellPivot.y;
            float cursor = padding.Top + fraction * previousSize;
            var cell = first;
            cell.CellPosition = new Vector2((cell.SpacingLeft + padding.Left) * (1f - cellPivot.x)
                    - (cell.SpacingRight + padding.Right) * cellPivot.x, -cursor);
            float back = cell.CurrentSpacingBack;
            for (int i = 1; i < CellInfos.Count; i++)
            {
                cell = CellInfos[i];
                float front = cell.CurrentSpacingFront;
                float size = cell.Size;
                cursor += (front > back ? front : back) + (fraction * previousSize + cellPivot.y * size);
                cell.CellPosition = new Vector2((cell.SpacingLeft + padding.Left) * (1f - cellPivot.x)
                    - (cell.SpacingRight + padding.Right) * cellPivot.x, -cursor);
                back = cell.CurrentSpacingBack;
                previousSize = size;
            }
            foreach (var area in ChildAreaCellInfos)
            {
                cell = area;
                var main = FindCellInfo(cell.Node.Id);
                cell.Size = ChildAreaSize(main);
                cell.CellPosition = new Vector2((cell.SpacingLeft + padding.Left) * (1f - cellPivot.x)
                    - (cell.SpacingRight + padding.Right) * cellPivot.x, SimplifyCellBackPosition(main, false) - fraction * cell.Size);
            }
        }

        // RVA: 0x22A7188
        public AccordionListCellInfoModelVertical() { }
    }
}
