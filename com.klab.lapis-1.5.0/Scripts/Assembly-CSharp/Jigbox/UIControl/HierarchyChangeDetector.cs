// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.UIControl.HierarchyChangeDetector
//  来源：Il2CppDumper 元数据 + IDA 反汇编
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.UIControl
{
    public class HierarchyChangeDetector : MonoBehaviour, IHierarchyChangeReceiver, IUnityEventReceiver
    {
        protected List<Transform> changedChildren;   // 0x18
        protected List<Transform> removedChildren;   // 0x20
        protected List<Transform> detectors;         // 0x28
        protected Action onHierarchyChanged;         // 0x30
        protected Coroutine cachedFrameEndObserver;  // 0x38
        protected YieldInstruction cachedWaitForEndFrame; // 0x40
        protected List<Transform> cachedTransforms;  // 0x48

        public virtual bool IsHierarchyDirty
        {
            // RVA: 0x1ED0DD0
            get { return changedChildren.Count != 0 || removedChildren.Count != 0; }
        }

        // RVA: 0x1ED0E40
        public virtual List<Transform> GetHierarchyObjects()
        {
            UpdateForwarder();
            return detectors;
        }

        // RVA: 0x1ED0E6C
        public virtual void AddHierarchyChangedCallback(Action callback)
        {
            onHierarchyChanged = (Action)Delegate.Combine(onHierarchyChanged, callback);
        }

        // RVA: 0x1ED0EEC
        protected virtual void AddForwarder()
        {
            if (changedChildren.Count == 0)
            {
                return;
            }

            foreach (Transform changed in changedChildren)
            {
                cachedTransforms.Clear();
                if ((UnityEngine.Object)changed != null)
                {
                    changed.GetComponentsInChildren(true, cachedTransforms);
                }

                foreach (Transform target in cachedTransforms)
                {
                    if (detectors.Contains(target))
                    {
                        continue;
                    }

                    UnityEventForwarder forwarder = target.gameObject.GetComponent<UnityEventForwarder>();
                    if ((UnityEngine.Object)forwarder == null)
                    {
                        forwarder = target.gameObject.AddComponent<UnityEventForwarder>();
                    }

                    forwarder.AddReceiver(this);
                    detectors.Add(target);
                }
            }
        }

        // RVA: 0x1ED12B4
        protected void RemoveForwarder()
        {
            foreach (Transform removed in removedChildren)
            {
                if (detectors.Contains(removed))
                {
                    detectors.Remove(removed);
                }

                if (changedChildren.Contains(removed))
                {
                    changedChildren.Remove(removed);
                }
            }
        }

        // RVA: 0x1ED1454
        protected virtual void UpdateForwarder()
        {
            AddForwarder();
            RemoveForwarder();
            if (IsHierarchyDirty)
            {
                NoticeHierarchyChanged();
            }

            ClearCurrentFrameData();
        }

        // RVA: 0x1ED14B8
        protected virtual void ClearCurrentFrameData()
        {
            if (!IsHierarchyDirty)
            {
                return;
            }

            changedChildren.Clear();
            removedChildren.Clear();
            cachedFrameEndObserver = null;
        }

        // RVA: 0x1ED153C
        protected virtual void StartFrameEndCoroutine()
        {
            if (!Application.isPlaying || !isActiveAndEnabled || cachedFrameEndObserver != null)
            {
                return;
            }

            cachedFrameEndObserver = StartCoroutine(FrameEndObserver());
        }

        // RVA: 0x1ED1598
        private IEnumerator FrameEndObserver()
        {
            yield return cachedWaitForEndFrame;
            UpdateForwarder();
        }

        // RVA: 0x1ED1634
        protected virtual void NoticeHierarchyChanged()
        {
            onHierarchyChanged?.Invoke();
        }

        // RVA: 0x1ED1648
        public virtual void OnNoticeChildrenChanged(Transform child)
        {
            if (changedChildren.Contains(child))
            {
                return;
            }

            changedChildren.Add(child);
            StartFrameEndCoroutine();
        }

        // RVA: 0x1ED16F0
        public virtual void OnNoticeDestroy(Transform child)
        {
            if (removedChildren.Contains(child))
            {
                return;
            }

            removedChildren.Add(child);
            StartFrameEndCoroutine();
        }

        // RVA: 0x1ED1798
        private void Awake()
        {
            changedChildren.Add(transform);
            UpdateForwarder();
        }

        // RVA: 0x1ED1814
        private void OnEnable()
        {
            if (IsHierarchyDirty)
            {
                UpdateForwarder();
            }
        }

        // RVA: 0x1ED1858
        private void OnDestroy()
        {
            if (cachedFrameEndObserver != null)
            {
                StopCoroutine(cachedFrameEndObserver);
                cachedFrameEndObserver = null;
            }
        }

        // RVA: 0x1ED1888
        public HierarchyChangeDetector()
        {
            changedChildren = new List<Transform>();
            removedChildren = new List<Transform>();
            detectors = new List<Transform>();
            cachedWaitForEndFrame = new WaitForEndOfFrame();
            cachedTransforms = new List<Transform>();
        }
    }
}
