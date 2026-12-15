// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClustersRender
//  使用 Graphics.DrawMeshInstanced 渲染 ClustersLayout 缓存实例。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections.Generic;
using SeanLib.Core;
using UnityEngine;

[ExecuteInEditMode]
public class ClustersRender : MonoBehaviour
{
    [InspectorPlus.ReadOnly]
    public ClustersCache Cache;
    public Mesh mesh;
    [InspectorPlus.Orderable]
    public List<Material> Materials;
    public ClustersLayout ObjectLayout;
    public bool ShowBound;

    // RVA: 0x20FDCC0
    private void Start()
    {
        if (!ObjectLayout)
        {
            ObjectLayout = GetComponent<ClustersLayout>();
        }
    }

    // RVA: 0x20FDD4C
    private void OnDestroy()
    {
        if (ObjectLayout)
        {
            ObjectLayout.Dispose();
        }
    }

    // RVA: 0x20FDDE4
    private void OnDrawGizmos()
    {
        if (!ShowBound)
        {
            return;
        }
        Color color = Gizmos.color;
        Gizmos.color = Color.yellow;
        Cache.OnDrawGizmos();
        Gizmos.color = color;
    }

    // RVA: 0x20FDE78
    public void Update()
    {
        if (!ObjectLayout)
        {
            return;
        }
        ObjectLayout.UpdateCacheState();
        if (ObjectLayout.Changed)
        {
            Init();
        }
        ObjectLayout.Apply();
        Matrix4x4[] visible = ObjectLayout.GetVisible();
        ObjectLayout.ApplyMaterialProperty(0);
        SetCachedMatProperty();
        if (Cache.VisibleCount >= 1)
        {
            for (int i = 0; i < Materials.Count; i++)
            {
                Graphics.DrawMeshInstanced(
                    mesh,
                    i,
                    Materials[i],
                    visible,
                    Cache.VisibleCount,
                    Cache.matProperty);
            }
        }
        ObjectLayout.PostRender();
    }

    // RVA: 0x20FE098
    public void Init()
    {
        if (!ObjectLayout)
        {
            return;
        }
        int count = ObjectLayout.SummaryInstanceCount();
        Cache = new ClustersCache(count);
        Cache.matProperty = new MaterialPropertyBlock();
        ObjectLayout.Init(Cache);
    }

    // RVA: 0x20FE19C
    public void SetCachedMatProperty()
    {
        if (Cache.VisiblityChanged)
        {
            foreach (KeyValuePair<string, VisibleCache> pair in Cache.Properties)
            {
                VisibleCache value = pair.Value;
                Array visible = value.GetVisible(Cache.Visible);
                if (visible.Length < 1)
                {
                    continue;
                }
                Type type = value.CacheType();
                if (type == typeof(Vector4))
                {
                    Cache.matProperty.SetVectorArray(
                        pair.Key,
                        ((VisibleCache<Vector4>)value).Visible);
                }
                else if (type == typeof(float))
                {
                    Cache.matProperty.SetFloatArray(
                        pair.Key,
                        ((VisibleCache<float>)value).Visible);
                }
                else if (type == typeof(Matrix4x4))
                {
                    Cache.matProperty.SetMatrixArray(
                        pair.Key,
                        ((VisibleCache<Matrix4x4>)value).Visible);
                }
            }
        }
    }

    // RVA: 0x20FE594
    public ClustersRender()
    {
        Cache = new ClustersCache(0);
        Materials = new List<Material>();
    }
}
