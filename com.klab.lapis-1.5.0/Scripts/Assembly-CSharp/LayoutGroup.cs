// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LayoutGroup（全局命名空间，组合多个 ClustersLayout 的布局组）
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class LayoutGroup : ClustersLayout
{
    public ClustersRender render;
    public List<ClustersLayout> Layouts;

    public override IClusterObject Templete
    {
        // RVA: 0x13329C0
        get { throw new NotImplementedException(); }
    }

    public override IList OverrideObjects
    {
        // RVA: 0x1332A20
        get { throw new NotImplementedException(); }
    }

    // RVA: 0x1332A80
    public override void UpdateCacheState()
    {
        base.UpdateCacheState();
        foreach (ClustersLayout layout in Layouts)
        {
            layout.UpdateCacheState();
            if (layout.Changed)
            {
                Changed = true;
            }
        }
    }

    // RVA: 0x1332BA0
    public override int SummaryInstanceCount()
    {
        InstanceCount = 0;
        foreach (ClustersLayout layout in Layouts)
        {
            InstanceCount += layout.SummaryInstanceCount();
        }
        return InstanceCount;
    }

    // RVA: 0x1332CB8
    public override void Init(ClustersCache renderCache)
    {
        if (SummaryInstanceCount() >= 1023)
        {
            Debug.LogError("Instance count >1022");
            return;
        }
        this.renderCache = renderCache;
        foreach (ClustersLayout layout in Layouts)
        {
            ClustersCache cache = new ClustersCache(layout.InstanceCount);
            cache.matProperty = renderCache.matProperty;
            layout.Init(cache);
        }
        Changed = false;
    }

    // RVA: 0x1332E78
    public override void Apply()
    {
        int index = 0;
        foreach (ClustersLayout layout in Layouts)
        {
            layout.Apply();
            int count = layout.renderCache.Count;
            renderCache.CopyFrom(layout.renderCache, index, count);
            index += count;
            if (layout.renderCache.VisiblityChanged)
            {
                renderCache.VisiblityChanged = true;
            }
        }
    }

    // RVA: 0x1333018
    public override Matrix4x4[] GetVisible()
    {
        int visibleCount = 0;
        foreach (ClustersLayout layout in Layouts)
        {
            layout.GetVisible();
            if (layout.renderCache == null)
            {
                throw new NullReferenceException();
            }
            visibleCount += layout.renderCache.VisibleCount;
        }
        if (renderCache == null)
        {
            throw new NullReferenceException();
        }
        renderCache.VisibleCount = visibleCount;
        return base.GetVisible();
    }

    // RVA: 0x133315C
    public override void PostRender()
    {
        base.PostRender();
        foreach (ClustersLayout layout in Layouts)
        {
            layout.PostRender();
        }
    }

    // RVA: 0x1333264
    public override void ApplyMaterialProperty(int MatIndex)
    {
    }

    // RVA: 0x1333268
    public override void Dispose()
    {
        base.Dispose();
        foreach (ClustersLayout layout in Layouts)
        {
            layout.Dispose();
        }
    }

    // RVA: 0x1333374
    public override void ResetObjectTransform()
    {
        foreach (ClustersLayout layout in Layouts)
        {
            layout.ResetObjectTransform();
        }
    }

    // RVA: 0x1333474
    public LayoutGroup()
    {
        Layouts = new List<ClustersLayout>();
    }
}
