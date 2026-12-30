using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.UIControl
{
    public class RaycastValidator : UIBehaviour, ICanvasRaycastFilter
    {
        [UnityEngine.SerializeField] protected bool isValid = true; // 0x18

        // RVA: 0x1ED214C / 0x1ED2154
        public virtual bool IsValid { get => isValid; set => isValid = value; }

        // RVA: 0x1ED2160
        public virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
            => IsActive() ? isValid : true;

        // RVA: 0x1ED21A0
        public RaycastValidator() { }
    }
}
