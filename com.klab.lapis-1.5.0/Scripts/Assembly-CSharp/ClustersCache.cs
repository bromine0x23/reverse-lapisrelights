// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClustersCache
//  来源：dump_model.json + IDA ARM64。
//  泛型 GetProperty<T> 为共享实现，目标 RVA 0x25FC608（object）/0x25FC738（float）。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

public class ClustersCache
{
    [System.NonSerialized] public VisibleCache<Matrix4x4> TRSmatrices;
    [System.NonSerialized] public BoundingSphere[] BoundingBuffer;
    [System.NonSerialized] public bool[] Visible;
    private int visibleCount;
    public bool VisiblityChanged;
    [System.NonSerialized] public MaterialPropertyBlock matProperty;
    public Dictionary<string, VisibleCache> Properties;

    public int VisibleCount
    {
        // RVA: 0x20F9480
        get
        {
            if (Application.isPlaying)
            {
                return visibleCount;
            }
            return Visible.Length;
        }

        // RVA: 0x20F94DC
        set { visibleCount = value; }
    }

    public int Count
    {
        // RVA: 0x20F94C0
        get { return Visible.Length; }
    }

    public VisibleCache<T> GetProperty<T>(string propertyKey)
    {
        if (!Properties.TryGetValue(propertyKey, out VisibleCache cache))
        {
            cache = new VisibleCache<T>(Visible.Length);
            Properties[propertyKey] = cache;
        }
        return (VisibleCache<T>)Properties[propertyKey];
    }

    // RVA: 0x20F94E4
    public Matrix4x4[] GetVisible()
    {
        if (Application.isPlaying)
        {
            if (VisiblityChanged)
            {
                return TRSmatrices.GetVisible(Visible);
            }
            return TRSmatrices.Visible;
        }
        return TRSmatrices.All;
    }

    // RVA: 0x20F9578
    public ClustersCache(int count)
    {
        BoundingBuffer = new BoundingSphere[0];
        Visible = new bool[0];
        VisiblityChanged = true;
        Properties = new Dictionary<string, VisibleCache>();
        TRSmatrices = new VisibleCache<Matrix4x4>(count);
        BoundingBuffer = new BoundingSphere[count];
        Visible = new bool[count];
    }

    // RVA: 0x20F9684
    public void OnDrawGizmos()
    {
        for (int i = 0; i < BoundingBuffer.Length; i++)
        {
            Gizmos.DrawWireSphere(BoundingBuffer[i].position, BoundingBuffer[i].radius);
        }
    }

    // RVA: 0x20F9700
    public Vector3 ExtractScale(Matrix4x4 matrix)
    {
        float x = new Vector4(matrix.m00, matrix.m10, matrix.m20, matrix.m30).magnitude;
        float y = new Vector4(matrix.m01, matrix.m11, matrix.m21, matrix.m31).magnitude;
        float z = new Vector4(matrix.m02, matrix.m12, matrix.m22, matrix.m32).magnitude;
        return new Vector3(x, y, z);
    }

    // RVA: 0x20F97C8
    public void CopyFrom(ClustersCache cache, int index, int length)
    {
    }
}
