using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class AccordionListVerticalBasicMainCell : AccordionListVerticalMainCell,
        IPointerClickHandler, IEventSystemHandler
    {
        // RVA: 0x22AA7B0
        public virtual void OnPointerClick(PointerEventData eventData)
        {
            AccordionList.OnClickCell(NodeId, CellType);
        }

        // RVA: 0x22AA8B0
        public AccordionListVerticalBasicMainCell() { }
    }
}
