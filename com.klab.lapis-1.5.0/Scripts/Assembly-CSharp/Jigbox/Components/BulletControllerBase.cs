using System;
using UnityEngine;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public class BulletControllerBase : MonoBehaviour
    {
        [SerializeField] protected Transform contentTransform; // 0x18
        protected BulletBase[] bulletList; // 0x20
        protected Carousel carousel; // 0x28
        protected IInstanceProvider<GameObject> bulletProvider; // 0x30
        protected IInstanceDisposer<GameObject> bulletDisposer = new CarouselInstanceDisposer(); // 0x38

        // RVA: 0x22B5D2C
        public virtual Transform ContentTransform => contentTransform;

        public virtual IInstanceProvider<GameObject> BulletProvider
        {
            // RVA: 0x22B5D34
            get => bulletProvider;
            // RVA: 0x22B5D3C
            set => bulletProvider = value;
        }

        public virtual IInstanceDisposer<GameObject> BulletDisposer
        {
            // RVA: 0x22B5D44
            get => bulletDisposer;
            // RVA: 0x22B5D4C
            set => bulletDisposer = value;
        }

        // RVA: 0x22B5D54
        public virtual void Initialize(Carousel carouselComponent)
        {
            carousel = carouselComponent;
        }

        // RVA: 0x22B5D5C
        public virtual void Relayout()
        {
            if (ContentTransform != null)
            {
                bulletList = ContentTransform.GetComponentsInChildren<BulletBase>();
                for (int i = 0; i < bulletList.Length; i++)
                {
                    bulletList[i].Initialize();
                    bulletList[i].IsSelected = false;
                }
            }
            ChangeBulletAt(carousel.CurrentIndex);
        }

        // RVA: 0x22B5EC0
        public virtual void ChangeBulletAt(int selectIndex)
        {
            for (int i = 0; i < bulletList.Length; i++)
                bulletList[i].IsSelected = i == selectIndex;
        }

        // RVA: 0x22B5F44
        public virtual void AddBullet(GameObject obj)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));
            obj.transform.SetParent(ContentTransform, false);
        }

        // RVA: 0x22B603C
        public virtual void AddBullet(Func<GameObject> generator)
        {
            if (generator == null) throw new ArgumentNullException(nameof(generator));
            generator().transform.SetParent(ContentTransform, false);
        }

        // RVA: 0x22B6114
        public virtual void AddBullet()
        {
            if (bulletProvider == null) throw new ArgumentNullException(nameof(bulletProvider));
            bulletProvider.Generate().transform.SetParent(ContentTransform, false);
        }

        // RVA: 0x22B6238
        public virtual void RemoveAllBullet()
        {
            for (int i = ContentTransform.childCount - 1; i >= 0; i--)
                bulletDisposer.Dispose(ContentTransform.GetChild(i).gameObject);
        }

        // RVA: 0x22B635C
        public BulletControllerBase() { }
    }
}
