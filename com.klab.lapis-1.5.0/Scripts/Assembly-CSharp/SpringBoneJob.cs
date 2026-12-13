// Lapis Re:Lights 1.5.0 | Assembly-CSharp.dll | IDA ARM64: spring-jobs.json
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

public struct SpringBoneJob : IJob
{
    public NativeArray<SpringColliderData> ColliderData;
    public NativeArray<SpringColliderTransformBuffer> ColliderTransforms;
    public NativeArray<SpringBoneData> BoneData;
    public NativeArray<SpringBoneTransformBuffer> BoneTransforms;
    public float td;
    public bool IsRevant;
    public bool SupportZLimit;

    // RVA: 0x1D6D3B0
    void IJob.Execute()
    {
        // [推断] 原生代码按 0xC0 / 0x64 字节步长取数据与变换，改用 NativeArray 下标回写。
        int iterations = IsRevant ? 40 : 1;
        for (int pass = 0; pass < iterations; pass++)
        {
            for (int i = 0; i < BoneTransforms.Length; i++)
            {
                SpringBoneData bone = BoneData[i];
                SpringBoneTransformBuffer buffer = BoneTransforms[i];
                Vector3 position;
                Quaternion rotation;
                if (bone.ParentIndex >= 0)
                {
                    var parent = BoneTransforms[bone.ParentIndex];
                    position = parent.Position + parent.Rotation * bone.LocalPosition;
                    rotation = parent.Rotation * bone.BaseLocalRotation;
                }
                else
                {
                    position = buffer.Position;
                    rotation = buffer.ParentRotation * bone.BaseLocalRotation;
                }

                // 0x1D6D69C：td 不作用于阻尼。
                Vector3 previous = buffer.PreviousTipPosition;
                Vector3 tip = buffer.CurrentTipPosition;
                buffer.PreviousTipPosition = tip;
                Vector3 force = (rotation * bone.BoneAxis * bone.StiffnessForce
                    + bone.ExternalForce + bone.EffectForce) * td + (previous - tip) * bone.DragForce;
                tip = 2f * tip - previous + force;
                tip = position + (tip - position).normalized * bone.BoneLength;

                if (bone.IsSkirt && SupportZLimit)
                {
                    Quaternion q = Quaternion.FromToRotation(rotation * bone.BoneAxis, tip - position) * rotation;
                    float z = q.eulerAngles.z;
                    float limited = TriAngleUtil.TruncateAngle(z, bone.BaseGlobalRotation.eulerAngles.z,
                        -bone.SkirtZLimit, bone.SkirtZLimit);
                    if (limited != z)
                    {
                        Vector3 angles = q.eulerAngles;
                        angles.z = limited;
                        q.eulerAngles = angles;
                        // 0x1D6D9D4 重新载入积分前的 rotation，而非临时 q。
                        tip = position + rotation * bone.BoneAxis * Vector3.Distance(position, tip);
                    }
                }

                // 0x1D6DAC0：仅掩码命中才占用 ColliderCount，不要求实际穿透。
                int matched = 0;
                for (int j = 0; j < ColliderData.Length && matched < bone.ColliderCount; j++)
                {
                    SpringColliderData collider = ColliderData[j];
                    if ((bone.ColliderIndexBit & collider.CompareBit) == 0) continue;
                    matched++;
                    Vector3 center = ColliderTransforms[j].Point(collider.Offset);
                    int next = collider.SiblingIndex;
                    if (bone.SiblingIndex < 0)
                    {
                        float radius = collider.Radius;
                        if (next >= 0)
                        {
                            Vector3 end = ColliderTransforms[next].Point(ColliderData[next].Offset);
                            Vector3 relative = tip - center;
                            Vector3 axis = end - center;
                            float ratio = Mathf.Clamp01(Vector3.Dot(axis.normalized, relative) / Vector3.Distance(center, end));
                            center = tip + ratio * axis - relative;
                            radius = collider.GetRadius(ratio);
                        }
                        float sum = bone.Radius + radius;
                        if (Vector3.Distance(tip, center) > sum) continue;
                        tip = center + (tip - center).normalized * sum;
                        tip = position + (tip - position).normalized * bone.BoneLength;
                        continue;
                    }

                    SpringBoneTransformBuffer sibling = BoneTransforms[bone.SiblingIndex];
                    SpringBoneData siblingData = BoneData[bone.SiblingIndex];
                    Vector3 u = sibling.CurrentTipPosition - tip;
                    Vector3 normal;
                    float depth;
                    if (next < 0)
                    {
                        Vector3 relative = center - tip;
                        float ratio = Mathf.Clamp01(Vector3.Dot(u.normalized, relative)
                            / Vector3.Distance(tip, sibling.CurrentTipPosition));
                        Vector3 point = center + ratio * u - relative;
                        float distance = Vector3.Distance(center, point);
                        float sum = GetRadius(bone.Radius, siblingData.Radius, ratio) + collider.Radius;
                        if (distance > sum) continue;
                        normal = (point - center).normalized;
                        depth = sum - distance;
                    }
                    else
                    {
                        // [推断] 0x1D6DB00–0x1D6DEAC：按寄存器传参保留两段半径的交叉取样。
                        var other = ColliderData[next];
                        Vector3 end = ColliderTransforms[next].Point(other.Offset);
                        Vector3 v = end - center;
                        float uv = Vector3.Dot(u, v);
                        float uu = u.sqrMagnitude, vv = v.sqrMagnitude;
                        Vector3 w = tip - center;
                        float t = Mathf.Clamp01((uv * Vector3.Dot(v, w) - vv * Vector3.Dot(u, w)) / (uu * vv - uv * uv));
                        Vector3 a = tip + u * t;
                        float s = Mathf.Clamp01(Vector3.Dot(v, a - center) / vv);
                        Vector3 b = center + v * s;
                        float distance = Vector3.Distance(b, a);
                        float sum = GetRadius(bone.Radius, siblingData.Radius, s) + collider.GetRadius(t);
                        if (distance > sum) continue;
                        depth = sum - distance;
                        normal = (a - b).normalized;
                        if (!bone.IsHair)
                        {
                            // 0x1D6E5B8 取缓冲中的旧位置；到 0x1D6EA68 才写回 position。
                            Vector3 root = buffer.Position;
                            normal = Vector3.Cross(sibling.Position - root, tip - root).normalized;
                            if (!TriAngleUtil.IsInTriAngleOnSide(root, tip, sibling.CurrentTipPosition,
                                center, end, bone.Radius, siblingData.Radius))
                            {
                                var result = TriAngleUtil.CheckForRadiusEx(bone.CollisionRes, root, tip,
                                    sibling.CurrentTipPosition, center, end, collider.Radius, other.Radius, bone.Radius);
                                if (result.HasValue) depth = result.Value.overDistance;
                            }
                        }
                    }

                    Vector3 push = normal * depth;
                    // 0x1D6E440：只有胶囊对球分支加回 buffer.Position。
                    tip = (next < 0 ? buffer.Position : position) + (tip + push - position).normalized * bone.BoneLength;
                    sibling.CurrentTipPosition = sibling.Position
                        + (sibling.CurrentTipPosition + push - sibling.Position).normalized * siblingData.BoneLength;
                    BoneTransforms[bone.SiblingIndex] = sibling;
                }

                buffer.Rotation = Quaternion.FromToRotation(rotation * bone.BoneAxis, tip - position) * rotation;
                buffer.Position = position;
                buffer.CurrentTipPosition = tip;
                if (bone.enableRotationLimit && bone.IsHair)
                {
                    buffer.LocalRotation = bone.BaseLocalRotation;
                    Quaternion local = Quaternion.Inverse(buffer.ParentRotation) * buffer.Rotation;
                    Vector3 angles = local.eulerAngles;
                    Vector3 baseAngles = bone.BaseLocalRotation.eulerAngles;
                    TriAngleUtil.ConstraintAngle(out Vector3 constrained, ref angles, ref baseAngles,
                        ref bone.LowRotationLimit, ref bone.HighRotationLimit);
                    if (local.eulerAngles != constrained)
                    {
                        buffer.LocalRotation.eulerAngles = constrained;
                        buffer.Rotation = buffer.ParentRotation * buffer.LocalRotation;
                        buffer.CurrentTipPosition = position + buffer.Rotation * bone.BoneAxis * Vector3.Distance(position, tip);
                    }
                }
                BoneTransforms[i] = buffer;
            }
        }
    }

    // RVA: 0x1D6EDD0
    private float GetRadius(float radius, float siblingRadius, float ratio = 0)
    {
        if (radius == siblingRadius || TriAngleUtil.Epsilon >= ratio || TriAngleUtil.Epsilon > siblingRadius)
            return radius;
        return radius + (siblingRadius - radius) * Mathf.Clamp01(ratio);
    }
}
