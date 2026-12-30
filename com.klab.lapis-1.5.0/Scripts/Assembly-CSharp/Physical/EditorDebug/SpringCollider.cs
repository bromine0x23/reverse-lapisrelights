// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: physical.json
using System;
using UnityEngine;

namespace Physical.EditorDebug
{
    public class SpringCollider : MonoBehaviour
    {
        public bool isDestroyed;
        public float radius;
        public Vector3 offset;
        public SpringCollider sibling;
        public bool debug;
        [UnityEngine.SerializeField] private int siblingIndex;
        private Quaternion originRotaion;
        private SpringManager mgr;

        public int SiblingIndex
        {
            // RVA: 0x19BBDB0
            get => siblingIndex;
            // RVA: 0x19BBDB8
            set => siblingIndex = value;
        }

        public Transform TransformCache
        {
            // RVA: 0x19BBDC0
            get;
            // RVA: 0x19BBDC8
            set;
        }

        // RVA: 0x19BBDD0
        public void SetTransformCache()
        {
            TransformCache = transform;
        }

        // RVA: 0x19BBDF8
        public uint CompareBit
        {
            get
            {
                foreach (SpringColliderID id in Enum.GetValues(typeof(SpringColliderID)))
                    if (name == id.ToString()) return 1u << ((int)id - 1);
                return 0;
            }
        }

        // RVA: 0x19BC13C
        private void Start()
        {
            originRotaion = transform.localRotation;
            mgr = GetComponentInParent<SpringManager>();
        }

        // RVA: 0x19BC1B8
        public float NowAngle => Mathf.Abs(Quaternion.Angle(originRotaion, transform.localRotation));

        // RVA: 0x19B9ED0
        public Vector3 Point => transform.TransformPoint(offset);

        // RVA: 0x19BC2BC
        public Quaternion TransfromValue => Quaternion.FromToRotation(transform.localRotation.eulerAngles, originRotaion.eulerAngles);

        // RVA: 0x19BB7A0
        public float GetRadius(float ratio = 0)
        {
            if (ratio == 0 || sibling == null || radius == sibling.radius ||
                radius < Mathf.Epsilon || sibling.radius < Mathf.Epsilon) return radius;
            return radius + (sibling.radius - radius) * Mathf.Clamp01(ratio);
        }

        // RVA: 0x19BC3B4
        private void OnDrawGizmos()
        {
            if (debug) DrawGizmos();
        }

        // RVA: 0x19BC984
        private void OnDrawGizmosSelected()
        {
            if (debug) DrawGizmos();
        }

        // RVA: 0x19BC3C4
        private void DrawGizmos()
        {
            float scale = mgr.parentScale;
            Gizmos.color = Color.green;
            Vector3 a = Point;
            float r = radius * scale;
            Gizmos.DrawWireSphere(a, r);
            if (sibling == null) return;
            Vector3 b = sibling.Point;
            float s = sibling.radius * scale;
            Gizmos.DrawWireSphere(b, s);
            Gizmos.DrawLine(a, b);
            foreach (Vector3 axis in new[] { Vector3.right, Vector3.up, Vector3.forward })
            {
                Gizmos.DrawLine(a + axis * r, b + axis * s);
                Gizmos.DrawLine(a - axis * r, b - axis * s);
            }
        }

        // RVA: 0x19BC994
        public SpringCollider()
        {
            radius = 0.5f;
            offset = Vector3.zero;
        }
    }
}
