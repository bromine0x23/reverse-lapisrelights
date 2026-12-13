using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public class VariableListCellPool : ObjectPool<VariableListCell>
    {
        // RVA: 0x1CA4854
        public void Remove()
        {
            if (Free.Count != 0) Object.Destroy(Free.Pop().gameObject);
            else Debug.LogError("it's not found that available instance in pool, use Bring methods.");
        }

        // RVA: 0x1CA2BD8
        public void RemoveAll()
        {
            ReleaseAll();
            foreach (var cell in Free) Object.Destroy(cell.gameObject);
            Free.Clear();
        }

        // RVA: 0x1CA1B64
        public VariableListCellPool() { }
    }
}
