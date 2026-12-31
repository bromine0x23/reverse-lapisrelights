// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  SpringBoneParameter
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using UnityEngine;

[System.Serializable] public class SpringBoneParameter
{
    public string nodeName;
    public string childPath;
    public string sibilingPath;
    public Vector3 boneAxis;
    public float radius;
    public float stiffnessForce;
    public float dragForce;
    public Vector3 externalForce;
    public Vector3 lowRotationLimit;
    public Vector3 highRotationLimit;
    public bool enableRotationLimit;
    public int[] colliderIDs;

    // RVA: 0x1D6EEC8
    public int boneLevel
    {
        get
        {
            const string bonePathPrefix = "Reference/Bip001/Route_Bone/";
            if (nodeName.IndexOf(bonePathPrefix) < 0)
            {
                return 1;
            }
            return nodeName.Replace(bonePathPrefix, "").Split('/').Length;
        }
    }

    // RVA: 0x1D6EFB0
    public SpringBoneParameter()
    {
    }
}
