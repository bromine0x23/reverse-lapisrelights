using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListHorizontalOptionalCell : AccordionListOptionalCell
    {
        [SerializeField, PaddingCustomAttribute(PaddingCustomAttribute.ScrollOrientation.Horizontal)]
        private Padding margin = Padding.zero;

        // RVA: 0x22A886C / 0x22A8878
        public override Padding Margin { get => margin; set => margin = value; }
        // RVA: 0x22A8880
        public AccordionListHorizontalOptionalCell() { }
    }
}
