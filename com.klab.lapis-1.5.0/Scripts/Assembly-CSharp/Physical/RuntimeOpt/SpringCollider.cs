// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: physical.json
using System;
using UnityEngine;

namespace Physical.RuntimeOpt
{
    [System.Serializable] public class SpringCollider
    {
        public bool isDestroyed;
        public string name;
        public Transform transform;
        public float radius;
        public Vector3 offset;
        public SpringCollider sibling;
        public bool debug;
        [UnityEngine.SerializeField] private int siblingIndex;
        private Quaternion originRotaion;

        public int SiblingIndex
        {
            // RVA: 0x152B488
            get => siblingIndex;
            // RVA: 0x152B490
            set => siblingIndex = value;
        }

        public Transform TransformCache
        {
            // RVA: 0x152B498
            get;
            // RVA: 0x152B4A0
            set;
        }

        // RVA: 0x152B4A8
        public void SetTransformCache()
        {
            TransformCache = transform;
        }

        // RVA: 0x152B4B4
        public uint CompareBit
        {
            get
            {
                foreach (SpringColliderID id in Enum.GetValues(typeof(SpringColliderID)))
                    if (name == id.ToString()) return 1u << ((int)id - 1);
                return 0;
            }
        }

        // RVA: 0x152B7E8
        private void Start()
        {
            originRotaion = transform.localRotation;
        }

        // RVA: 0x152B820
        public float NowAngle => Mathf.Abs(Quaternion.Angle(originRotaion, transform.localRotation));

        // RVA: 0x152B91C
        public Vector3 Point => transform.TransformPoint(offset);

        // RVA: 0x152B944
        public Quaternion TransfromValue => Quaternion.FromToRotation(transform.localRotation.eulerAngles, originRotaion.eulerAngles);

        // RVA: 0x152BA34
        public float GetRadius(float ratio = 0)
        {
            if (ratio == 0 || sibling == null || radius == sibling.radius ||
                radius < Mathf.Epsilon || sibling.radius < Mathf.Epsilon) return radius;
            return radius + (sibling.radius - radius) * Mathf.Clamp01(ratio);
        }

        // RVA: 0x152BB58
        private void OnDrawGizmos()
        {
            if (debug) DrawGizmos();
        }

        // RVA: 0x152C114
        public void OnDrawGizmosSelected(float scale = 1)
        {
            if (debug) DrawGizmos(scale);
        }

        // RVA: 0x152BB6C
        private void DrawGizmos(float scale = 1)
        {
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

        // RVA: 0x152C124
        public SpringCollider()
        {
            radius = 0.5f;
            offset = Vector3.zero;
        }
    }
}
