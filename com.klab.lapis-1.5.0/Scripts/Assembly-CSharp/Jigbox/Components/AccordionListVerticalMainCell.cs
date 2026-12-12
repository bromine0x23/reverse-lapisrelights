using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListVerticalMainCell : AccordionListMainCell
    {
        [SerializeField, PaddingCustomAttribute(PaddingCustomAttribute.ScrollOrientation.Vertical)]
        private Padding margin = Padding.zero;

        // RVA: 0x22AA928 / 0x22AA934
        public override Padding Margin { get => margin; set => margin = value; }
        // RVA: 0x22AA8B4
        public AccordionListVerticalMainCell() { }
    }
}
