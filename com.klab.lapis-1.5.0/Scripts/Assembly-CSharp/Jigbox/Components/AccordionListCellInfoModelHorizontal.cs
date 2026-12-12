using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListCellInfoModelHorizontal : AccordionListCellInfoModel
    {
        // RVA: 0x22A594C
        protected override AccordionListCellInfo CreateMainCellInfo(AccordionListNode node, Padding padding, bool isFirstNode, bool isLastNode)
        {
            float front = isFirstNode ? padding.Left : node.SpacingFront;
            float back = node.ChildAreaPadding.Left;
            Padding margin = node.Margin;
            var prefab = node.MainCellPrefab;
            return new AccordionListCellInfo(node, AccordionListCellType.Main, prefab, prefab.CellSize,
                prefab.IsVariable, front, back, front, 0f, padding, margin);
        }

        // RVA: 0x22A5AB0
        protected override AccordionListCellInfo CreateOptionalCellInfo(AccordionListNode node, Padding padding, bool isFirstNode, bool isLastNode)
        {
            float front = node.ChildAreaPadding.Right;
            float back = isLastNode ? padding.Right : node.SpacingBack;
            if (!node.HasOptionalCell)
                return new AccordionListCellInfo(node, AccordionListCellType.Optional, null, 0f, false,
                    front, back, 0f, back, Padding.zero, Padding.zero);
            Padding margin = node.OptionalCellMargin;
            var prefab = node.OptionalCellPrefab;
            return new AccordionListCellInfo(node, AccordionListCellType.Optional, prefab, prefab.CellSize,
                prefab.IsVariable, front, back, 0f, back, padding, margin);
        }

        // RVA: 0x22A5CA8
        protected override AccordionListCellInfo CreateChildAreaCellInfo(AccordionListNode node, Padding padding)
        {
            return new AccordionListCellInfo(node, AccordionListCellType.ChildArea, node.ChildAreaCellPrefab,
                0f, false, 0f, 0f, 0f, 0f, padding, Padding.zero);
        }

        // RVA: 0x22A5DA8
        protected override Padding CreateChildrenPadding(AccordionListCellInfo cellInfo)
        {
            return new Padding(cellInfo.Node.ChildAreaPadding.Left,
                cellInfo.Node.ChildAreaPadding.Right,
                cellInfo.Padding.Top + cellInfo.Node.ChildAreaPadding.Top,
                cellInfo.Padding.Bottom + cellInfo.Node.ChildAreaPadding.Bottom);
        }

        // RVA: 0x22A5EEC
        public override Vector2 CellFrontPosition(AccordionListCellInfo cellInfo, bool withSpacing)
        {
            float position = cellInfo.CellPosition.x - cellInfo.Size * 0.5f;
            if (withSpacing) position -= cellInfo.CurrentSpacingFront;
            return new Vector2(position, 0f);
        }

        // RVA: 0x22A5F8C
        public override Vector2 CellBackPosition(AccordionListCellInfo cellInfo, bool withSpacing)
        {
            float position = cellInfo.CellPosition.x + cellInfo.Size * 0.5f;
            if (withSpacing) position += cellInfo.CurrentSpacingBack;
            return new Vector2(position, 0f);
        }

        // RVA: 0x22A602C
        public override float SimplifyCellFrontPosition(AccordionListCellInfo cellInfo, bool withSpacing) => CellFrontPosition(cellInfo, withSpacing).x;

        // RVA: 0x22A6040
        public override float SimplifyCellBackPosition(AccordionListCellInfo cellInfo, bool withSpacing) => CellBackPosition(cellInfo, withSpacing).x;

        // RVA: 0x22A6054
        public override void CalculateCellPosition(Padding padding, Vector2 cellPivot)
        {
            if (CellInfos.Count == 0) return;
            var first = CellInfos[0];
            float previousSize = first.Size;
            float fraction = 1f - cellPivot.x;
            float cursor = padding.Left + fraction * previousSize;
            var cell = first;
            cell.CellPosition = new Vector2(cursor, (cell.SpacingBottom + padding.Bottom) * (1f - cellPivot.y)
                    - (cell.SpacingTop + padding.Top) * cellPivot.y);
            float back = cell.CurrentSpacingBack;
            for (int i = 1; i < CellInfos.Count; i++)
            {
                cell = CellInfos[i];
                float front = cell.CurrentSpacingFront;
                float size = cell.Size;
                cursor += (front > back ? front : back) + (fraction * previousSize + cellPivot.x * size);
                cell.CellPosition = new Vector2(cursor, (cell.SpacingBottom + padding.Bottom) * (1f - cellPivot.y)
                    - (cell.SpacingTop + padding.Top) * cellPivot.y);
                back = cell.CurrentSpacingBack;
                previousSize = size;
            }
            foreach (var area in ChildAreaCellInfos)
            {
                cell = area;
                var main = FindCellInfo(cell.Node.Id);
                cell.Size = ChildAreaSize(main);
                cell.CellPosition = new Vector2(SimplifyCellBackPosition(main, false) + fraction * cell.Size, (cell.SpacingBottom + padding.Bottom) * (1f - cellPivot.y)
                    - (cell.SpacingTop + padding.Top) * cellPivot.y);
            }
        }

        // RVA: 0x22A6558
        public AccordionListCellInfoModelHorizontal() { }
    }
}
