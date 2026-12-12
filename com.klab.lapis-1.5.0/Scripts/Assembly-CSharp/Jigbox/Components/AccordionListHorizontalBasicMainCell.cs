using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class AccordionListHorizontalBasicMainCell : AccordionListHorizontalMainCell,
        IPointerClickHandler, IEventSystemHandler
    {
        // RVA: 0x22A8658
        public virtual void OnPointerClick(PointerEventData eventData)
        {
            AccordionList.OnClickCell(NodeId, CellType);
        }

        // RVA: 0x22A8758
        public AccordionListHorizontalBasicMainCell() { }
    }
}
