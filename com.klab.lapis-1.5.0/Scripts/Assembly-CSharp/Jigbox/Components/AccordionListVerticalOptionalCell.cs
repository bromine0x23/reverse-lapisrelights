using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListVerticalOptionalCell : AccordionListOptionalCell
    {
        [SerializeField, PaddingCustomAttribute(PaddingCustomAttribute.ScrollOrientation.Vertical)]
        private Padding margin = Padding.zero;

        // RVA: 0x22AA93C / 0x22AA948
        public override Padding Margin { get => margin; set => margin = value; }
        // RVA: 0x22AA950
        public AccordionListVerticalOptionalCell() { }
    }
}
