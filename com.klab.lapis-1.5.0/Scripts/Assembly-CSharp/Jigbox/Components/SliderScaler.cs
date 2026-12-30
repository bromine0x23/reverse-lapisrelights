using UnityEngine;

namespace Jigbox.Components
{
    public class SliderScaler : MonoBehaviour
    {
        [UnityEngine.SerializeField] protected Slider target;            // 0x18
        protected Transform targetTransform; // 0x20
        protected Vector3 lastScale;        // 0x28

        // RVA: 0x19129FC
        protected virtual void Awake()
        {
            if (target == null)
            {
                enabled = false;
                return;
            }

            targetTransform = target.transform;
            if (targetTransform == null) return;
            lastScale = targetTransform.lossyScale;
        }

        // RVA: 0x1912AB8
        protected virtual void Update()
        {
            if (targetTransform == null) return;
            if (lastScale == targetTransform.lossyScale) return;

            if (target != null) target.RecalculateView();
            lastScale = targetTransform.lossyScale;
        }

        // RVA: 0x1912BA0
        public SliderScaler()
        {
            lastScale = Vector3.one;
        }
    }
}
