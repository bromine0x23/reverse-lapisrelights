namespace Jigbox.Components
{
    // 仅供单元格签名引用，列表控制器待还原。
    public abstract class AccordionListBase : UnityEngine.MonoBehaviour, IAccordionList
    {
        public abstract void OnClickCell(int nodeId, AccordionListCellType cellType);
    }
}
