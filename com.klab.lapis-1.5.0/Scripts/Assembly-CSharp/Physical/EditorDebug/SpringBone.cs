// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: physical.json
using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Physical.EditorDebug
{
    public class SpringBone : MonoBehaviour
    {
        private class PrevColliderInfo
        {
            public Vector3 position;
            public Vector3 siblingPosition;

            // RVA: 0x19BBD28
            public PrevColliderInfo()
            {
                position = Vector3.zero;
                siblingPosition = Vector3.zero;
            }
        }

        [UnityEngine.SerializeField] private short parentIndex;
        [UnityEngine.SerializeField] private short childIndex;
        private short siblingIndex;
        private uint colliderBits;
        private List<string> disabedAngleLockSceneName;
        private const float initForceY = 0.12f;
        public bool isDestroyed;
        private int boneLevel;
        private float skirtZLimit;
        private static int ZLimitBase;
        public Transform child;
        public SpringBone sibling;
        public Vector3 boneAxis;
        public float radius;
        public float stiffnessForce;
        public float dragForce;
        public Vector3 externalForce;
        public Vector3 lowRotationLimit;
        public Vector3 highRotationLimit;
        public bool enableRotationLimit;
        public SpringCollider[] colliders;
        public SpringColliderID[] colliderIDs;
        public bool debug;
        public bool enableAngleGizmos;
        public Vector3 effectForce;
        private bool isInitialized;
        private Transform trs;
        private Quaternion localRotation;
        private Quaternion globalRotation;
        public float springLength;
        private Vector3 currTipPos;
        private Vector3 prevTipPos;
        private Vector3 tipPos;
        private Vector3 initAngles;
        private Vector3 initGlAngles;
        public bool IsHair;
        public bool IsBreast;
        public bool IsAcc;
        public bool IsSkirt;
        public CollisionResult currentResult;
        private readonly Color gizmoRed;
        private readonly Color gizmoGreen;
        private readonly Color gizmoBlue;
        private Vector3 vecBeforeCollider;
        private Vector3 vecSiblingBeforeCollider;
        private Vector3 tmpForce;
        private SpringManager mgr;
        private Vector3 originTipPos;
        private Quaternion originRotaion;
        private Vector3 testP1;
        private Vector3 testP2;

        public short ParentIndex
        {
            // RVA: 0x19B8C10
            get => parentIndex;
            // RVA: 0x19B8C18
            set => parentIndex = value;
        }

        public short ChildIndex
        {
            // RVA: 0x19B8C20
            get => childIndex;
            // RVA: 0x19B8C28
            set => childIndex = value;
        }

        public short SiblingIndex
        {
            // RVA: 0x19B8C30
            get => siblingIndex;
            // RVA: 0x19B8C38
            set => siblingIndex = value;
        }

        public Quaternion LocalRotation
        {
            // RVA: 0x19B8C48
            get => localRotation;
            // RVA: 0x19B8C54
            set => localRotation = value;
        }

        public Quaternion GlobalRotation
        {
            // RVA: 0x19B8C60
            get => globalRotation;
            // RVA: 0x19B8C6C
            set => globalRotation = value;
        }

        public Vector3 CurrentTipPosition
        {
            // RVA: 0x19B8C78
            get => currTipPos;
            // RVA: 0x19B8C84
            set => currTipPos = value;
        }

        public uint ColliderBits
        {
            // RVA: 0x19B8C90
            get => colliderBits;
            // RVA: 0x19B8C98
            set => colliderBits = value;
        }

        // RVA: 0x19B8C40
        public Transform TransformCache => trs;

        public int BoneLevel
        {
            // RVA: 0x19B8D24
            set
            {
                boneLevel = value;
                skirtZLimit = ZLimitBase + (boneLevel - 1) * (boneLevel - 1) * 20;
            }
        }

        // RVA: 0x19B8CA0
        public void SetBoneColliderBits()
        {
            uint bits = 0;
            if (colliderIDs != null)
                foreach (SpringColliderID id in colliderIDs) bits |= 1u << ((int)id - 1);
            colliderBits = bits;
        }

        // RVA: 0x19B8CFC
        public void SetTransformCache()
        {
            trs = transform;
        }

        // RVA: 0x19B8DBC
        public void DoAwake(bool needAdjust = false)
        {
            trs = transform;
        }

        // RVA: 0x19B8DE4
        public void Initialize()
        {
            if (isInitialized) return;
            isInitialized = true;
            if (ReferenceEquals(trs, null)) trs = transform;
            initAngles = trs.localEulerAngles;
            initGlAngles = trs.eulerAngles;
            localRotation = trs.localRotation;
            globalRotation = trs.rotation;
            if (child)
            {
                springLength = Vector3.Distance(trs.position, child.position);
                currTipPos = child.position;
                prevTipPos = child.position;
            }
            if (colliders == null) colliders = new SpringCollider[0];
            if (colliderIDs == null) colliderIDs = new SpringColliderID[0];
            if (child) originTipPos = child.position;
            if (sibling != null) currentResult = default(CollisionResult);
            IsHair = name.ToLower().Contains("hair");
            IsBreast = name.Contains("Breast_");
            IsAcc = name.Contains("Skirt_GuaJian");
            // 原始字面量 14470 保留大写 S。
            IsSkirt = !IsAcc && name.ToLower().Contains("Skirt_");
        }

        // RVA: 0x19B91AC
        public void UpdateSpringAttrOnly()
        {
            if (child != null)
            {
                prevTipPos = child.position;
                currTipPos = child.position;
            }
        }

        // RVA: 0x19B9258
        public void UpdateSpringEx()
        {
            tipPos = prevTipPos;
            prevTipPos = currTipPos;
            trs.localRotation = localRotation;
            Vector3 force = trs.rotation * boneAxis * stiffnessForce
                + (tipPos - currTipPos) * dragForce + externalForce + effectForce;
            currTipPos = 2f * currTipPos - tipPos + force;
            currTipPos = (currTipPos - trs.position).normalized * springLength + trs.position;

            if (IsSkirt && mgr.SupportZLimit)
            {
                Quaternion q = Quaternion.FromToRotation(trs.TransformDirection(boneAxis), currTipPos - trs.position) * trs.rotation;
                float z = q.eulerAngles.z;
                float limited = TruncateAngle(z, initGlAngles.z, -skirtZLimit, skirtZLimit);
                if (z != limited)
                {
                    if (name == "Skirt_B05_SIM" || name == "Skirt_B04_SIM" || name == "Skirt_B01_SIM")
                        Debug.LogWarning(name + "limited");
                    Vector3 angles = q.eulerAngles;
                    angles.z = limited;
                    q.eulerAngles = angles;
                    // 原生路径在此读取 trs.rotation，未调用 set_rotation。
                    currTipPos = trs.position + trs.rotation * boneAxis * Vector3.Distance(trs.position, currTipPos);
                }
            }

            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] == null) return;
                Vector3 point = colliders[i].Point;
                SpringCollider c = colliders[i];
                if (sibling == null)
                {
                    if (c.sibling == null) CollideSphereSphere(c, point);
                    else CollidesSphereCapsule(c, c.sibling, point, c.sibling.Point);
                }
                else if (c.sibling == null) CollideCapsuleSphere(c, point);
                else CollideCapsuleCapsule(c, c.sibling, point, c.sibling.Point);
            }
            trs.rotation = Quaternion.FromToRotation(trs.TransformDirection(boneAxis), currTipPos - trs.position) * trs.rotation;
            Vector3 local = trs.localEulerAngles;
            if (!enableRotationLimit || !IsHair) return;
            Vector3 clamped = new Vector3(
                TruncateAngle(local.x, initAngles.x, lowRotationLimit.x, highRotationLimit.x),
                TruncateAngle(local.y, initAngles.y, lowRotationLimit.y, highRotationLimit.y),
                TruncateAngle(local.z, initAngles.z, lowRotationLimit.z, highRotationLimit.z));
            if (clamped != trs.localEulerAngles)
            {
                trs.localEulerAngles = clamped;
                currTipPos = trs.position + trs.rotation * boneAxis * Vector3.Distance(trs.position, currTipPos);
            }
        }

        // RVA: 0x19BB318
        public void SetupColliders(SpringManager manager)
        {
            mgr = manager;
            if (colliderIDs == null || colliderIDs.Length == 0) return;
            var result = new List<SpringCollider>();
            foreach (var id in colliderIDs)
                foreach (var c in manager.springColliders)
                    if (c.name.Equals(id.ToString())) result.Add(c);
            colliders = result.ToArray();
        }

        // RVA: 0x19BB514
        public void SetUpBone()
        {
            if (child) currTipPos = child.position;
            prevTipPos = currTipPos;
        }

        // RVA: 0x19BB5C4
        public void Reload()
        {
            trs.rotation = originRotaion;
            trs.localEulerAngles = initAngles;
            trs.localRotation = localRotation;
            currTipPos = prevTipPos = originTipPos;
        }

        // RVA: 0x19B9F08
        private void CollideSphereSphere(SpringCollider collider, Vector3 colliderPosition)
        {
            float distance = Vector3.Distance(currTipPos, colliderPosition);
            float sum = radius + collider.radius;
            if (!(distance <= sum)) return;
            currTipPos = colliderPosition + (currTipPos - colliderPosition).normalized * sum;
            currTipPos = (currTipPos - trs.position).normalized * springLength + trs.position;
        }

        // RVA: 0x19BA168
        private void CollidesSphereCapsule(SpringCollider colliderA, SpringCollider colliderB, Vector3 colliderAPosition, Vector3 colliderBPosition)
        {
            Vector3 relative = currTipPos - colliderAPosition;
            Vector3 axis = colliderBPosition - colliderAPosition;
            float length = Vector3.Distance(colliderAPosition, colliderBPosition);
            float ratio = Mathf.Clamp01(Vector3.Dot(axis.normalized, relative) / length);
            Vector3 center = currTipPos + ratio * axis - relative;
            float distance = Vector3.Distance(currTipPos, center);
            float sum = radius + colliderA.GetRadius(ratio);
            if (!(distance <= sum)) return;
            currTipPos = center + (currTipPos - center).normalized * sum;
            currTipPos = (currTipPos - trs.position).normalized * springLength + trs.position;
        }

        // RVA: 0x19BA4F8
        private void CollideCapsuleSphere(SpringCollider collider, Vector3 colliderPosition)
        {
            Vector3 relative = colliderPosition - currTipPos;
            Vector3 axis = sibling.currTipPos - currTipPos;
            float length = Vector3.Distance(currTipPos, sibling.currTipPos);
            float ratio = Mathf.Clamp01(Vector3.Dot(axis.normalized, relative) / length);
            Vector3 point = colliderPosition + ratio * axis - relative;
            float distance = Vector3.Distance(colliderPosition, point);
            float sum = GetRadius(ratio) + collider.radius;
            if (!(distance <= sum)) return;
            float depth = sum - distance;
            Vector3 normal = (point - colliderPosition).normalized;
            currTipPos += normal * depth;
            currTipPos = (currTipPos - trs.position).normalized * springLength + trs.position;
            sibling.currTipPos += normal * depth;
            sibling.currTipPos = (sibling.currTipPos - sibling.trs.position).normalized * sibling.springLength + sibling.trs.position;
        }

        // RVA: 0x19BA994
        private void CollideCapsuleCapsule(SpringCollider colliderA, SpringCollider colliderB, Vector3 colliderAPosition, Vector3 colliderBPosition)
        {
            Vector3 u = sibling.currTipPos - currTipPos;
            Vector3 v = colliderBPosition - colliderAPosition;
            float uv = Vector3.Dot(u, v);
            float uu = u.sqrMagnitude, vv = v.sqrMagnitude;
            Vector3 w = currTipPos - colliderAPosition;
            float t = Mathf.Clamp01((uv * Vector3.Dot(v, w) - vv * Vector3.Dot(u, w)) / (uu * vv - uv * uv));
            Vector3 a = currTipPos + u * t;
            float s = Mathf.Clamp01(Vector3.Dot(v, a - colliderAPosition) / vv);
            Vector3 b = colliderAPosition + v * s;
            float distance = Vector3.Distance(b, a);
            // 0x19BACF0 / 0x19BAD04 分别取 s / t，0x19BAD10 的 B.HI 排除 NaN。
            float sum = GetRadius(s) + colliderA.GetRadius(t);
            if (!(distance <= sum)) return;
            testP1 = a;
            testP2 = b;
            float depth = sum - distance;
            Vector3 normal = (a - b).normalized;
            if (!IsHair && !IsAcc)
            {
                normal = Vector3.Cross(sibling.transform.position - transform.position, currTipPos - transform.position).normalized;
                if (!TriAngleUtil.IsInTriAngleOnSide(transform.position, currTipPos, sibling.currTipPos,
                    colliderAPosition, colliderBPosition, radius, sibling.radius))
                {
                    var result = TriAngleUtil.CheckForRadiusEx(currentResult, transform.position, currTipPos, sibling.currTipPos,
                        colliderAPosition, colliderBPosition, colliderA.radius, colliderB.radius, radius);
                    if (result.HasValue)
                    {
                        depth = result.Value.overDistance;
                        currentResult = result.Value;
                    }
                }
            }
            currTipPos += normal * depth;
            currTipPos = (currTipPos - trs.position).normalized * springLength + trs.position;
            sibling.currTipPos += normal * depth;
            sibling.currTipPos = (sibling.currTipPos - sibling.trs.position).normalized * sibling.springLength + sibling.trs.position;
        }

        // RVA: 0x19BB8FC
        private void DebugOnly(string msg, string onlyName)
        {
            _ = name == onlyName;
        }

        // RVA: 0x19BB650
        private float GetRadius(float ratio = 0)
        {
            if (ratio <= 0 || sibling == null || radius == sibling.radius ||
                sibling.radius < Mathf.Epsilon || ratio <= Mathf.Epsilon) return radius;
            return radius + (sibling.radius - radius) * Mathf.Clamp01(ratio);
        }

        // RVA: 0x19BB928
        private float TruncateAngle(float angle, float baseAngle, float baseLimit)
        {
            if (Mathf.Abs(angle - baseAngle) <= baseLimit) return angle;
            return angle > baseAngle ? baseAngle + baseLimit : baseAngle - baseLimit;
        }

        // RVA: 0x19B9E24
        private float TruncateAngle(float angle, float baseAngle, float min, float max)
        {
            float delta = Mathf.DeltaAngle(baseAngle, angle);
            if (delta < min) return baseAngle + min;
            if (delta > max) return baseAngle + max;
            return angle;
        }

        // RVA: 0x19BB9C4
        public SpringBone()
        {
            disabedAngleLockSceneName = new List<string> { "FightNormal", "Scenario", "FightBoss" };
            boneAxis = new Vector3(-1, 0, 0);
            radius = 0.5f;
            stiffnessForce = 0.2f;
            dragForce = 0.1f;
            externalForce = new Vector3(0, -0.001f, 0);
            lowRotationLimit = new Vector3(-360, -360, -360);
            highRotationLimit = new Vector3(360, 360, 360);
            enableRotationLimit = true;
            effectForce = new Vector3(0, 0, 0);
            gizmoRed = new Color(0.8f, 0, 0, 0.8f);
            gizmoGreen = new Color(0, 0.8f, 0, 0.8f);
            gizmoBlue = new Color(0, 0, 0.8f, 0.8f);
            vecBeforeCollider = vecSiblingBeforeCollider = tmpForce = testP1 = testP2 = Vector3.zero;
        }

        // RVA: 0x19BBCD4
        static SpringBone()
        {
            ZLimitBase = 55;
        }
    }
}
