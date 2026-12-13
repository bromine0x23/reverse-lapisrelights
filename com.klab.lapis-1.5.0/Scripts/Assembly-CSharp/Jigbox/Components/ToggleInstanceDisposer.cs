using UnityEngine;

namespace Jigbox.Components
{
    public class ToggleInstanceDisposer : IInstanceDisposer<BasicToggle>
    {
        // RVA: 0x192598C
        public virtual void Dispose(BasicToggle target)
        {
            Object.Destroy(target.gameObject);
        }

        // RVA: 0x1925984
        public ToggleInstanceDisposer() { }
    }
}
