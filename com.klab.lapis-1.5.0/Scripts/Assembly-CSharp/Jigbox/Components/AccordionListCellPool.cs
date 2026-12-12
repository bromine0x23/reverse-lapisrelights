using Jigbox.UIControl;
using UnityEngine;

namespace Jigbox.Components
{
    public class AccordionListCellPool : ObjectPool<AccordionListCellBase>
    {
        // RVA: 0x22A718C
        public void Remove()
        {
            if (free.Count == 0)
            {
                Debug.LogError("it's not found that available instance in pool, use Bring methods.");
                return;
            }
            Object.Destroy(free.Pop().gameObject);
        }

        // RVA: 0x22A7268
        public void RemoveAll()
        {
            foreach (AccordionListCellBase cell in free)
                Object.Destroy(cell.gameObject);
            free.Clear();
        }

        // RVA: 0x22A73DC
        public AccordionListCellPool() { }
    }
}
