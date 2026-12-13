using UnityEngine;

namespace Jigbox
{
    public class InstanceProvider<T> : IInstanceProvider<T> where T : Object
    {
        protected T prefab; // 0x10

        // RVA: 0x2B2B03C / 0x2B2B044
        public virtual T Prefab { get => prefab; set => prefab = value; }

        // RVA: 0x2B2AF84
        public static InstanceProvider<T> FromResourcePath(string path) => new InstanceProvider<T>(path);

        // RVA: 0x2B2B04C
        public InstanceProvider() { }

        // RVA: 0x2B2B064
        public InstanceProvider(T prefab)
        {
            this.prefab = prefab;
        }

        // RVA: 0x2B2B098
        public InstanceProvider(string path)
        {
            prefab = LoadFromResourcePath(path);
        }

        // RVA: 0x2B2B0F0
        public virtual T LoadFromResourcePath(string path) => Resources.Load<T>(path);

        // RVA: 0x2B2B12C
        public virtual T Generate()
        {
            if (prefab == null) throw new MissingReferenceException();
            return Object.Instantiate(prefab);
        }
    }
}
