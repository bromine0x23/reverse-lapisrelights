// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LayoutAudience
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using SeanLib.Core;
using UnityEngine;

public class LayoutAudience : ClustersLayout
{
    public List<int> Lines;
    public float OffsetPerLine;
    public Vector3 Spacing;
    public ClusterObject templete;
    public List<Color> Color0;
    public List<Color> Color1;
    public List<Color> Color2;
    public List<Color> Color3;
    public List<ClusterObject> overriders;
    private Vector4[] colors0;
    private Vector4[] colors1;
    private Vector4[] colors2;
    private Vector4[] colors3;
    private Vector4[] Cache_Color0;
    private Vector4[] Cache_Color1;
    private Vector4[] Cache_Color2;
    private Vector4[] Cache_Color3;

    // RVA: 0x1331BAC
    public override int SummaryInstanceCount()
    {
        InstanceCount = 0;
        for (int i = 0; i < Lines.Count; i++)
        {
            InstanceCount += Lines[i];
        }
        return InstanceCount;
    }

    public override IClusterObject Templete
    {
        // RVA: 0x1331C58
        get { return templete; }
    }

    public override IList OverrideObjects
    {
        // RVA: 0x1331C60
        get { return overriders; }
    }

    // RVA: 0x1331C68
    public override void Init(ClustersCache renderCache)
    {
        base.Init(renderCache);
        colors0 = new Vector4[InstanceCount];
        colors1 = new Vector4[InstanceCount];
        colors2 = new Vector4[InstanceCount];
        colors3 = new Vector4[InstanceCount];
        RandomeColor();
    }

    // RVA: 0x1332088
    public override void ResetObjectTransform()
    {
        if (renderCache.Count == 0)
        {
            return;
        }
        Transform root = transform;
        int instanceIndex = 0;
        for (int i = 0; i < Lines.Count; i++)
        {
            for (int j = 0; j < Lines[i]; j++)
            {
                Vector3 position = new Vector3(
                    OffsetPerLine * (i & 1) + Spacing.x * (j - Lines[i] / 2),
                    Spacing.y * i,
                    Spacing.z * i);
                Matrix4x4 rootMatrix = Matrix4x4.TRS(root.position, root.rotation, root.lossyScale);
                Quaternion rotation = Quaternion.Euler(Templete.LocalRotation);
                Vector3 scale = Templete.LocalScale;
                Matrix4x4 localMatrix = Matrix4x4.TRS(position, rotation, scale);
                Matrix4x4 matrix = rootMatrix * localMatrix;
                renderCache.TRSmatrices.All[instanceIndex] = matrix;
                SetBoundingBuffer(instanceIndex, Templete, matrix, root);
                instanceIndex++;
            }
        }
        foreach (object obj in OverrideObjects)
        {
            IClusterObject clusterObject = obj as IClusterObject;
            ApplyOverrideTransform(clusterObject.Index, clusterObject, root);
        }
        ResetCullBound();
        root.hasChanged = false;
        if (renderCache != null)
        {
            renderCache.VisiblityChanged = true;
        }
    }

    // RVA: 0x1331D10
    [InspectorPlus.Button]
    public void RandomeColor()
    {
        for (int i = 0; i < InstanceCount; i++)
        {
            colors0[i] = Color0[UnityEngine.Random.Range(0, Color0.Count)];
            colors1[i] = Color1[UnityEngine.Random.Range(0, Color1.Count)];
            colors2[i] = Color2[UnityEngine.Random.Range(0, Color2.Count)];
            colors3[i] = Color3[UnityEngine.Random.Range(0, Color3.Count)];
        }
        renderCache.Properties["_Color0"] = new VisibleCache<Vector4>(colors0);
        renderCache.Properties["_Color1"] = new VisibleCache<Vector4>(colors1);
        renderCache.Properties["_Color2"] = new VisibleCache<Vector4>(colors2);
        renderCache.Properties["_Color3"] = new VisibleCache<Vector4>(colors3);
        renderCache.VisiblityChanged = true;
    }

    // RVA: 0x1332828
    public override void ApplyMaterialProperty(int index)
    {
    }

    // RVA: 0x133282C
    public LayoutAudience()
    {
        Lines = new List<int>();
        OffsetPerLine = 0.3f;
        Spacing = Vector3.one;
        Color0 = new List<Color>();
        Color1 = new List<Color>();
        Color2 = new List<Color>();
        Color3 = new List<Color>();
        overriders = new List<ClusterObject>();
        Cache_Color0 = new Vector4[0];
        Cache_Color1 = new Vector4[0];
        Cache_Color2 = new Vector4[0];
        Cache_Color3 = new Vector4[0];
    }
}
