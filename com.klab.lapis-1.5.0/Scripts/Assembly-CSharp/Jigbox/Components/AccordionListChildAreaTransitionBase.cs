using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public abstract class AccordionListChildAreaTransitionBase : MonoBehaviour
    {
        public abstract void StartExpand(List<AccordionListCellInfo> cellInfos, float expandSize, float changeValue);
        public abstract void StartCollapse(List<AccordionListCellInfo> cellInfos, float collapseSize);
        public abstract void ForceComplete();

        // RVA: 0x22A7514
        protected AccordionListChildAreaTransitionBase() { }
    }
}
