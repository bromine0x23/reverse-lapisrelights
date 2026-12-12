// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpringBoneData（数据结构，全局命名空间）
//  来源：Il2CppDumper 元数据（字段与偏移）
// =============================================================================

using UnityEngine;

public struct SpringBoneData
{
    public Vector3 LocalPosition;
    public Quaternion BaseLocalRotation;
    public Quaternion BaseGlobalRotation;
    public short ParentIndex;
    public short ChildIndex;
    public short SiblingIndex;
    public ushort ColliderCount;
    public float BoneLength;
    public Vector3 BoneAxis;
    public float Radius;
    public float StiffnessForce;
    public float DragForce;
    public Vector3 ExternalForce;
    public Vector3 EffectForce;
    public Vector3 LowRotationLimit;
    public Vector3 HighRotationLimit;
    public bool IsHair;
    public bool IsSkirt;
    public bool IsBreast;
    public float SkirtZLimit;
    public CollisionResult CollisionRes;
    public uint ColliderIndexBit;
    public bool enableRotationLimit;
}
