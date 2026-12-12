using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListHorizontalMainCell : AccordionListMainCell
    {
        [SerializeField, PaddingCustomAttribute(PaddingCustomAttribute.ScrollOrientation.Horizontal)]
        private Padding margin = Padding.zero;

        // RVA: 0x22A87D0 / 0x22A87DC
        public override Padding Margin { get => margin; set => margin = value; }
        // RVA: 0x22A875C
        public AccordionListHorizontalMainCell() { }
    }
}
