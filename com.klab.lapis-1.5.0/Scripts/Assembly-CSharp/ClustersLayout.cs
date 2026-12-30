// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClustersLayout
//  群集实例布局与 CullingGroup 可见性缓存的抽象基类。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using SeanLib.Core;
using UnityEngine;

[DisallowMultipleComponent]
public abstract class ClustersLayout : MonoBehaviour
{
    [System.NonSerialized] public bool Changed;
    [SerializeField]
    public int InstanceCount;
    public ClustersCache renderCache;
    private CullingGroup m_CullingGroup;

    public abstract IClusterObject Templete { get; }
    public abstract IList OverrideObjects { get; }

    // RVA: 0x20F97CC
    public virtual int SummaryInstanceCount()
    {
        return InstanceCount;
    }

    // RVA: 0x20F97D4
    public virtual void Init(ClustersCache renderCache)
    {
        this.renderCache = renderCache;
        InitCullBound();
        ResetObjectTransform();
        Changed = false;
    }

    // RVA: 0x20F981C
    public virtual void Apply()
    {
        if (transform.hasChanged)
        {
            ResetObjectTransform();
            return;
        }
        for (int i = 0; i < OverrideObjects.Count; i++)
        {
            IClusterObject obj = OverrideObjects[i] as IClusterObject;
            ApplyOverrideTransform(obj.Index, obj, transform);
        }
    }

    // RVA: 0x20F9A90
    public virtual void UpdateCacheState()
    {
        if (renderCache == null || renderCache.Visible.Length != InstanceCount)
        {
            Changed = true;
        }
        if (m_CullingGroup != null && m_CullingGroup.targetCamera != Camera.main)
        {
            Changed = true;
        }
    }

    // RVA: 0x20F9B64
    public virtual void ApplyMaterialProperty(int MatIndex)
    {
    }

    // RVA: 0x20F9B68
    public virtual void PostRender()
    {
        renderCache.VisiblityChanged = false;
    }

    // RVA: 0x20F9B84
    public virtual Matrix4x4[] GetVisible()
    {
        return renderCache.GetVisible();
    }

    // RVA: 0x20F9B9C
    public virtual void Dispose()
    {
        if (Application.isPlaying && m_CullingGroup != null)
        {
            m_CullingGroup.Dispose();
        }
    }

    // RVA: 0x20F9BDC
    internal virtual void InitCullBound()
    {
        if (!Application.isPlaying)
        {
            return;
        }
        if (m_CullingGroup == null)
        {
            m_CullingGroup = new CullingGroup();
            m_CullingGroup.onStateChanged += OnStateChanged;
        }
        m_CullingGroup.targetCamera = Camera.main;
    }

    // RVA: 0x20F9D20
    internal virtual void OnStateChanged(CullingGroupEvent sphere)
    {
        if (renderCache.Visible[sphere.index] != sphere.isVisible)
        {
            renderCache.VisibleCount += sphere.isVisible ? 1 : -1;
            renderCache.VisiblityChanged = true;
            renderCache.Visible[sphere.index] = sphere.isVisible;
        }
    }

    // RVA: 0x20F9E28
    internal virtual void ResetCullBound()
    {
        if (!Application.isPlaying || m_CullingGroup == null)
        {
            return;
        }
        m_CullingGroup.SetBoundingSpheres(renderCache.BoundingBuffer);
        m_CullingGroup.SetBoundingSphereCount(InstanceCount);
        renderCache.VisibleCount = 0;
        for (int i = 0; i < renderCache.Visible.Length; i++)
        {
            renderCache.Visible[i] = m_CullingGroup.IsVisible(i);
            if (renderCache.Visible[i])
            {
                renderCache.VisibleCount++;
            }
        }
    }

    // RVA: 0x20F9F34
    [InspectorPlus.Button]
    public virtual void ResetObjectTransform()
    {
        Transform t = transform;
        for (int i = 0; i < InstanceCount; i++)
        {
            TempleteObjectsTransform(i, t);
        }
        foreach (object item in OverrideObjects)
        {
            IClusterObject obj = item as IClusterObject;
            ApplyOverrideTransform(obj.Index, obj, t);
        }
        ResetCullBound();
        t.hasChanged = false;
        if (renderCache != null)
        {
            renderCache.VisiblityChanged = true;
        }
    }

    // RVA: 0x20FA2C8
    internal virtual void TempleteObjectsTransform(int index, Transform root)
    {
        Matrix4x4 rootMatrix = Matrix4x4.TRS(root.position, root.rotation, root.lossyScale);
        Matrix4x4 localMatrix = Matrix4x4.TRS(
            Templete.LocalPostion,
            Quaternion.Euler(Templete.LocalRotation),
            Templete.LocalScale);
        Matrix4x4 matrix = rootMatrix * localMatrix;
        renderCache.TRSmatrices.All[index] = matrix;
        SetBoundingBuffer(index, Templete, matrix, root);
    }

    // RVA: 0x20FA6E8
    public virtual void ApplyOverrideTransform(int index, IClusterObject overrideObject, Transform root)
    {
        if (renderCache == null || renderCache.Visible.Length == 0)
        {
            return;
        }
        Matrix4x4 rootMatrix = Matrix4x4.TRS(root.position, root.rotation, root.lossyScale);
        Matrix4x4 localMatrix = Matrix4x4.TRS(
            overrideObject.LocalPostion,
            Quaternion.Euler(overrideObject.LocalRotation),
            overrideObject.LocalScale);
        Matrix4x4 matrix = rootMatrix * localMatrix;
        SetBoundingBuffer(index, overrideObject, matrix, root);
        renderCache.TRSmatrices.All[index] = matrix;
    }

    // RVA: 0x20FAAD8
    internal virtual void SetBoundingBuffer(int index, IClusterObject obj, Matrix4x4 objTransMatrix, Transform root)
    {
        Vector3 rootScale = root.lossyScale;
        BoundingSphere[] buffer = renderCache.BoundingBuffer;
        Vector3 center = new Vector3(objTransMatrix.m03, objTransMatrix.m13, objTransMatrix.m23);
        center += obj.BoundOffset;
        float radius = Mathf.Max(
            rootScale.x * obj.LocalScale.x,
            rootScale.y * obj.LocalScale.y) * obj.BoundScale;
        buffer[index] = new BoundingSphere(center, radius);
    }

    // RVA: 0x20FAEB0
    private void OnValidate()
    {
        Changed = true;
    }

    // RVA: 0x20FAEBC
    protected ClustersLayout()
    {
        Changed = true;
        InstanceCount = 100;
    }
}
