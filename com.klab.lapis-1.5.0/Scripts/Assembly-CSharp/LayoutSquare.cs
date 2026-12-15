// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LayoutSquare
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using SeanLib.Core;
using UnityEngine;

public class LayoutSquare : ClustersLayout
{
    public int ColumSize;
    public Vector3 Spacing;
    public ClusterObject templete;
    [Header("Random")]
    private System.Random random;
    public bool Random;
    public Vector2 randomRange;
    public int RandomSeed;
    public List<ClusterObject> overriders;

    public override IClusterObject Templete
    {
        // RVA: 0x13357A0
        get { return templete; }
    }

    public override IList OverrideObjects
    {
        // RVA: 0x13357A8
        get { return overriders; }
    }

    // RVA: 0x13357B0
    public override void Init(ClustersCache renderCache)
    {
        base.Init(renderCache);
    }

    // RVA: 0x13357B8
    public override void ResetObjectTransform()
    {
        random = new System.Random(RandomSeed);
        base.ResetObjectTransform();
    }

    // RVA: 0x1335830
    internal override void TempleteObjectsTransform(int index, Transform root)
    {
        int count = renderCache.Count;
        if (count == 0)
        {
            return;
        }
        int col = index % ColumSize - ColumSize / 2;
        int row = index / ColumSize - (renderCache.Count / ColumSize) / 2;
        Vector3 position = new Vector3(Spacing.x * col, Spacing.y * row, Spacing.z * row);
        Quaternion rotation = Quaternion.Euler(Templete.LocalRotation);
        Vector3 scale = Templete.LocalScale;
        if (Random)
        {
            float r = random.Next((int)randomRange.x, (int)randomRange.y) / 100f;
            position += Templete.LocalPostion * r;
            rotation = Quaternion.Euler(Templete.LocalRotation + Templete.LocalRotation * r);
            scale = Templete.LocalScale + Templete.LocalScale * r;
        }
        Matrix4x4 rootMatrix = Matrix4x4.TRS(root.position, root.rotation, root.lossyScale);
        Matrix4x4 localMatrix = Matrix4x4.TRS(position, rotation, scale);
        Matrix4x4 matrix = rootMatrix * localMatrix;
        renderCache.TRSmatrices.All[index] = matrix;
        SetBoundingBuffer(index, Templete, matrix, root);
    }

    // RVA: 0x1335F58
    public LayoutSquare()
    {
        ColumSize = 50;
        Spacing = Vector3.one;
        randomRange = new Vector2(-20f, 80f);
        overriders = new List<ClusterObject>();
    }
}
