using System;
using UnityEngine;

namespace Jigbox.Components
{
    public class VirtualCollectionHeaderFooter : MonoBehaviour
    {
        [UnityEngine.SerializeField] protected VirtualCollectionHeaderProxy headerProxy; // 0x18
        [UnityEngine.SerializeField] protected VirtualCollectionFooterProxy footerProxy; // 0x20
        [UnityEngine.SerializeField] protected Padding headerPadding;                    // 0x28
        [UnityEngine.SerializeField] protected Padding footerPadding;                    // 0x38
        [UnityEngine.SerializeField] protected RectTransform contentTrans;               // 0x48

        // RVA: 0x1CA6F18 / 0x1CA6F24
        public Padding HeaderPadding { get => headerPadding; set => headerPadding = value; }
        // RVA: 0x1CA6F2C / 0x1CA6F38
        public Padding FooterPadding { get => footerPadding; set => footerPadding = value; }

        // RVA: 0x1CA6F40 / 0x1CA6F60
        public virtual IInstanceProvider<GameObject> HeaderProvider
        {
            get => headerProxy.Provider;
            set => headerProxy.Provider = value;
        }

        // RVA: 0x1CA6F80 / 0x1CA6FA0
        public virtual IInstanceDisposer<GameObject> HeaderDisposer
        {
            get => headerProxy.Disposer;
            set => headerProxy.Disposer = value;
        }

        // RVA: 0x1CA6FC0 / 0x1CA6FE0
        public virtual IInstanceProvider<GameObject> FooterProvider
        {
            get => footerProxy.Provider;
            set => footerProxy.Provider = value;
        }

        // RVA: 0x1CA7000 / 0x1CA7020
        public virtual IInstanceDisposer<GameObject> FooterDisposer
        {
            get => footerProxy.Disposer;
            set => footerProxy.Disposer = value;
        }

        // RVA: 0x1CA7040
        public virtual float HeaderSize => headerProxy.GetViewSize(headerPadding);

        // RVA: 0x1CA709C
        public virtual float FooterSize => footerProxy.GetViewSize(footerPadding);

        // RVA: 0x1CA70F8
        public virtual float Size => HeaderSize + FooterSize;

        // RVA: 0x1CA7144
        public virtual void Relayout()
        {
            headerProxy?.UpdatePosition(headerPadding);
            footerProxy?.UpdatePosition(footerPadding);
        }

        // RVA: 0x1CA7190
        public virtual void SetHeader() => headerProxy.SetViewObject(contentTrans, headerPadding);
        // RVA: 0x1CA71BC
        public virtual void SetHeader(GameObject headerGo) => headerProxy.SetViewObject(headerGo, contentTrans, headerPadding);
        // RVA: 0x1CA71E8
        public virtual void SetHeader(Func<GameObject> provider) => headerProxy.SetViewObject(provider, contentTrans, headerPadding);

        // RVA: 0x1CA7214
        public virtual void SetFooter() => footerProxy.SetViewObject(contentTrans, footerPadding);
        // RVA: 0x1CA7240
        public virtual void SetFooter(GameObject headerGo) => footerProxy.SetViewObject(headerGo, contentTrans, footerPadding);
        // RVA: 0x1CA726C
        public virtual void SetFooter(Func<GameObject> provider) => footerProxy.SetViewObject(provider, contentTrans, footerPadding);

        // RVA: 0x1CA7298
        public virtual void RemoveHeader() => headerProxy.Remove();
        // RVA: 0x1CA72F0
        public virtual void RemoveFooter() => footerProxy.Remove();

        // RVA: 0x1CA7348
        public VirtualCollectionHeaderFooter()
        {
            headerProxy = new VirtualCollectionHeaderProxy();
            footerProxy = new VirtualCollectionFooterProxy();
        }
    }
}
