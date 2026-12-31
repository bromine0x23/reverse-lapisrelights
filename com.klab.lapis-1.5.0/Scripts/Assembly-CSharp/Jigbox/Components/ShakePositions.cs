using Jigbox.Shake;
using UnityEngine;

namespace Jigbox.Components
{
    public class SpringShakePosition : PeriodicMovementBase<SpringShakeVector3>
    {
        [UnityEngine.SerializeField] protected SpringShakeVector3 shake; // 0x28

        // RVA: 0x19131F0
        public override SpringShakeVector3 PeriodicMovement => shake;

        // RVA: 0x19131F8
        protected void Awake()
        {
            // RVA: 0x1913330
            shake.OnUpdate(_ => transform.localPosition = shake.Value);
            shake.OnComplete(OnCompleteTween);
        }

        // RVA: 0x19132E0
        public SpringShakePosition() { }

    }

    public class WaveShakePosition : MonoBehaviour
    {
        [UnityEngine.SerializeField] private bool playOnStart;      // 0x18
        [UnityEngine.SerializeField] private bool xAxisEnabled;     // 0x19
        [UnityEngine.SerializeField] private WaveShake xShake;      // 0x20
        [UnityEngine.SerializeField] private bool yAxisEnabled;     // 0x28
        [UnityEngine.SerializeField] private WaveShake yShake;      // 0x30
        [UnityEngine.SerializeField] private bool zAxisEnabled;     // 0x38
        [UnityEngine.SerializeField] private WaveShake zShake;      // 0x40
        [UnityEngine.SerializeField] private Vector3 origin;        // 0x48

        // RVA: 0x1CA99BC / 0x1CA99C4
        public bool XAxisEnabled { get => xAxisEnabled; set => xAxisEnabled = value; }
        // RVA: 0x1CA99D0
        public WaveShake XShake => xShake;
        // RVA: 0x1CA99D8 / 0x1CA99E0
        public bool YAxisEnabled { get => yAxisEnabled; set => yAxisEnabled = value; }
        // RVA: 0x1CA99EC
        public WaveShake YShake => yShake;
        // RVA: 0x1CA99F4 / 0x1CA99FC
        public bool ZAxisEnabled { get => zAxisEnabled; set => zAxisEnabled = value; }
        // RVA: 0x1CA9A08
        public WaveShake ZShake => zShake;
        // RVA: 0x1CA9A10 / 0x1CA9A1C
        public Vector3 Origin { get => origin; set => origin = value; }

        // RVA: 0x1CA9A28
        private void Start()
        {
            // RVA: 0x1CA9CF4
            xShake.OnUpdate(_ => transform.localPosition = new Vector3(
                origin.x + xShake.Value, transform.localPosition.y, transform.localPosition.z));
            // RVA: 0x1CA9DC4
            yShake.OnUpdate(_ => transform.localPosition = new Vector3(
                transform.localPosition.x, origin.y + yShake.Value, transform.localPosition.z));
            // RVA: 0x1CA9E90
            zShake.OnUpdate(_ => transform.localPosition = new Vector3(
                transform.localPosition.x, transform.localPosition.y, origin.z + zShake.Value));

            if (!playOnStart) return;
            if (xAxisEnabled) xShake.Start();
            if (yAxisEnabled) yShake.Start();
            if (zAxisEnabled) zShake.Start();
        }

        // RVA: 0x1CA9BC0
        private void OnDestroy()
        {
            xShake.Complete();
            yShake.Complete();
            zShake.Complete();
        }

        // RVA: 0x1CA9C24
        public WaveShakePosition()
        {
            xShake = new WaveShake();
            yShake = new WaveShake();
            zShake = new WaveShake();
            origin = Vector3.zero;
        }

    }
}
