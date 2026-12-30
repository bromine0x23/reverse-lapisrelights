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
            shake = new SpringShakeVector3();
            shake.OnUpdate(OnUpdateShake);
            shake.OnComplete(OnUpdateShake);
        }

        // RVA: 0x19132E0
        public SpringShakePosition() { }

        // RVA: 0x1913330
        private void OnUpdateShake(SpringShakeVector3 _)
        {
            transform.localPosition = _.Value;
        }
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
            xShake = new WaveShake();
            xShake.OnUpdate(OnUpdateX);
            yShake = new WaveShake();
            yShake.OnUpdate(OnUpdateY);
            zShake = new WaveShake();
            zShake.OnUpdate(OnUpdateZ);

            if (!playOnStart) return;
            if (xAxisEnabled && xShake != null) xShake.Start();
            if (yAxisEnabled && yShake != null) yShake.Start();
            if (zAxisEnabled && zShake != null) zShake.Start();
        }

        // RVA: 0x1CA9BC0
        private void OnDestroy()
        {
            if (xShake != null) xShake.Kill();
            if (yShake != null) yShake.Kill();
            if (zShake != null) zShake.Kill();
        }

        // RVA: 0x1CA9C24
        public WaveShakePosition()
        {
            xShake = new WaveShake();
            yShake = new WaveShake();
            zShake = new WaveShake();
            origin = Vector3.zero;
        }

        // RVA: 0x1CA9CF4
        private void OnUpdateX(WaveShake _)
        {
            Vector3 position = transform.localPosition;
            position.x = origin.x + _.Value;
            transform.localPosition = position;
        }

        // RVA: 0x1CA9DC4
        private void OnUpdateY(WaveShake _)
        {
            Vector3 position = transform.localPosition;
            position.y = origin.y + _.Value;
            transform.localPosition = position;
        }

        // RVA: 0x1CA9E90
        private void OnUpdateZ(WaveShake _)
        {
            Vector3 position = transform.localPosition;
            position.z = origin.z + _.Value;
            transform.localPosition = position;
        }
    }
}
