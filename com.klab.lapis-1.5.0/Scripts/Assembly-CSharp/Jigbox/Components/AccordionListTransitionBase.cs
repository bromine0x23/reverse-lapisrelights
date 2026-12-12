using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class AccordionListTransitionBase : MonoBehaviour
    {
        public abstract void SetHandler(AccordionListTransitionHandlerBase transitionHandler);
        public abstract void ExpandTransition(float begin, float final);
        public abstract void CollapseTransition(float begin, float final);

        // RVA: 0x22A95B0
        protected AccordionListTransitionBase() { }
    }
}
