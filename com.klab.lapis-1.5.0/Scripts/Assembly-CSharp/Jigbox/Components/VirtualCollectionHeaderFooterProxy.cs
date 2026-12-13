using System;
using UnityEngine;

namespace Jigbox.Components
{
    public abstract class VirtualCollectionHeaderFooterProxy<T> where T : VirtualCollectionHeaderFooterObject
    {
        private VirtualCollectionHeaderFooterObject managedHeaderFooter; // 0x10
        protected IInstanceProvider<GameObject> provider;                // 0x18
        protected IInstanceDisposer<GameObject> disposer;                // 0x20

        // RVA: 0x221E2CC / 0x221E340
        public virtual IInstanceProvider<GameObject> Provider
        {
            get
            {
                if (provider == null) provider = new InstanceProvider<GameObject>();
                return provider;
            }
            set => provider = value;
        }

        // RVA: 0x221E348 / 0x221E350
        public virtual IInstanceDisposer<GameObject> Disposer
        {
            get => disposer;
            set => disposer = value;
        }

        // RVA: 0x221E358
        public virtual void SetViewObject(RectTransform contentTrans, Padding padding)
        {
            if (provider == null) return;
            SetViewObject(provider.Generate(), contentTrans, padding);
        }

        // RVA: 0x221E45C
        public virtual void SetViewObject(Func<GameObject> provider, RectTransform contentTrans, Padding padding)
        {
            if (provider == null) return;
            SetViewObject(provider(), contentTrans, padding);
        }

        // RVA: 0x221E50C
        public virtual void SetViewObject(GameObject go, RectTransform contentTrans, Padding padding)
        {
            if (go == null) return;
            if (managedHeaderFooter != null)
            {
                if (managedHeaderFooter.gameObject == go) return;
                Remove();
            }

            managedHeaderFooter = go.GetComponent<T>();
            if (managedHeaderFooter == null) return;
            managedHeaderFooter.SetParent(contentTrans, padding);
        }

        // RVA: 0x221E6C0
        public float GetViewSize(Padding padding)
            => managedHeaderFooter != null ? managedHeaderFooter.GetViewSize(padding) : 0f;

        // RVA: 0x221E778
        public virtual void UpdatePosition(Padding padding) => managedHeaderFooter?.UpdateTransform(padding);

        // RVA: 0x221E82C
        public void Remove()
        {
            if (managedHeaderFooter == null) return;
            if (disposer != null) disposer.Dispose(managedHeaderFooter.gameObject);
            else UnityEngine.Object.Destroy(managedHeaderFooter.gameObject);
            managedHeaderFooter = null;
        }

        // RVA: 0x221E950
        protected VirtualCollectionHeaderFooterProxy()
        {
            disposer = new DefaultInstanceDisposer();
        }
    }

    public class VirtualCollectionHeaderProxy : VirtualCollectionHeaderFooterProxy<VirtualCollectionHeader>
    {
        // RVA: 0x1CA73C8
        public VirtualCollectionHeaderProxy() { }
    }

    public class VirtualCollectionFooterProxy : VirtualCollectionHeaderFooterProxy<VirtualCollectionFooter>
    {
        // RVA: 0x1CA6D00
        public VirtualCollectionFooterProxy() { }
    }
}
