using UnityEngine;

namespace Jigbox.Components
{
    public class ColorChangeFilter : GraphicComponentGroup
    {
        [UnityEngine.SerializeField] protected bool invalidInChildren; // 0x18

        // RVA: 0x1E136D0
        public override bool IsInvalid => true;

        // RVA: 0x1E136D8
        public override bool IsInvalidChildren => invalidInChildren;

        // RVA: 0x1E136E0
        public override bool IsInvalidControlAlpha => true;

        // RVA: 0x1E136E8
        public ColorChangeFilter() { }
    }
}
