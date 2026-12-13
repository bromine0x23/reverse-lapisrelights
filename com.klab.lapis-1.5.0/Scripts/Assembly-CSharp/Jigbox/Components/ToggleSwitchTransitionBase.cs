using UnityEngine;

namespace Jigbox.Components
{
    public abstract class ToggleSwitchTransitionBase : MonoBehaviour
    {
        [SerializeField] protected GameObject knob;     // 0x18
        [SerializeField] protected Vector3 positionOn;  // 0x20
        [SerializeField] protected Vector3 positionOff; // 0x2C
        [SerializeField] protected float duration;      // 0x38
        protected Vector3 positionOnWorld;              // 0x3C
        protected Vector3 positionOffWorld;             // 0x48
        protected bool status;                          // 0x54

        // RVA: 0x1C9EFBC
        public GameObject Knob => knob;

        // RVA: 0x1C9EFC4 / 0x1C9EFD0
        public Vector3 PositionOn { get => positionOn; set => positionOn = value; }
        // RVA: 0x1C9EFDC / 0x1C9EFE8
        public Vector3 PositionOff { get => positionOff; set => positionOff = value; }

        // RVA: 0x1C9EFF4
        public Vector3 PositionOnWorld => positionOnWorld;
        // RVA: 0x1C9F000
        public Vector3 PositionOffWorld => positionOffWorld;

        // RVA: 0x1C9F00C
        public virtual void Init(bool toggleStatus)
        {
            if (knob == null) return;
            status = toggleStatus;
            knob.transform.localPosition = status ? PositionOn : PositionOff;
        }

        // RVA: 0x1C9F0F8
        public virtual void Switch()
        {
            if (knob == null) return;
            status = !status;
            StartTransition();
        }

        // RVA: 0x1C9F138（抽象方法无方法体）
        protected abstract void StartTransition();

        // RVA: 0x1C9F194
        protected virtual void StopTransition() { }

        // RVA: 0x1C9F198
        protected virtual void Start()
        {
            if (knob == null) return;

            Transform target = knob.transform;
            Vector3 localPosition = target.localPosition;
            target.localPosition = Vector3.zero;
            Vector3 onWorld = target.TransformPoint(positionOn);
            Vector3 offWorld = target.TransformPoint(positionOff);
            // 反汇编先写 x/y 再把 z 置 0（2D UI 用法）。
            positionOnWorld = new Vector3(onWorld.x, onWorld.y, 0f);
            positionOffWorld = new Vector3(offWorld.x, offWorld.y, 0f);
            target.localPosition = localPosition;
        }

        // RVA: 0x1C9F2EC
        protected virtual void OnDisable() => StopTransition();

        // RVA: 0x1C9F2F8
        protected ToggleSwitchTransitionBase()
        {
            duration = 0.1f;
            status = true;
        }
    }
}
