// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClusterObject
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using UnityEngine;

[Serializable]
public class ClusterObject : IClusterObject
{
    public Color color;
    [UnityEngine.SerializeField] private int index;
    [UnityEngine.SerializeField] private float boundScale;
    [UnityEngine.SerializeField] private Vector3 boundOffset;
    [UnityEngine.SerializeField] private Vector3 localPos;
    [UnityEngine.SerializeField] private Vector3 localRot;
    [UnityEngine.SerializeField] private Vector3 localScale;

    public int Index
    {
        // RVA: 0x20F9374
        get { return index; }

        // RVA: 0x20F937C
        set { index = value; }
    }

    public Vector3 LocalPostion
    {
        // RVA: 0x20F9384
        get { return localPos; }

        // RVA: 0x20F9390
        set { localPos = value; }
    }

    public Vector3 LocalRotation
    {
        // RVA: 0x20F939C
        get { return localRot; }

        // RVA: 0x20F93A8
        set { localRot = value; }
    }

    public Vector3 LocalScale
    {
        // RVA: 0x20F93B4
        get { return localScale; }

        // RVA: 0x20F93C0
        set { localScale = value; }
    }

    public float BoundScale
    {
        // RVA: 0x20F93CC
        get { return boundScale; }
    }

    public Vector3 BoundOffset
    {
        // RVA: 0x20F93D4
        get { return boundOffset; }
    }

    // RVA: 0x20F93E0
    public ClusterObject()
    {
        color = Color.white;
        boundScale = 1f;
        boundOffset = Vector3.zero;
        localScale = Vector3.one;
    }
}
