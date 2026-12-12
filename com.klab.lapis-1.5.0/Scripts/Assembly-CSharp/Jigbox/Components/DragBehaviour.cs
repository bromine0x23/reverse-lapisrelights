using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    [DisallowMultipleComponent]
    public class DragBehaviour : MonoBehaviour, IBeginDragHandler, IEventSystemHandler,
        IInitializePotentialDragHandler, IDragHandler, IEndDragHandler
    {
        [HideInInspector, SerializeField]
        protected InputBehaviour behaviour; // 0x18

        // RVA: 0x1E13D50
        public virtual void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (behaviour != null) behaviour.OnInitializePotentialDrag(eventData);
        }

        // RVA: 0x1E13E00
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
            if (behaviour != null) behaviour.OnBeginDrag(eventData);
        }

        // RVA: 0x1E13EB0
        public virtual void OnDrag(PointerEventData eventData)
        {
            if (behaviour != null) behaviour.OnDrag(eventData);
        }

        // RVA: 0x1E13F60
        public virtual void OnEndDrag(PointerEventData eventData)
        {
            if (behaviour != null) behaviour.OnEndDrag(eventData);
        }

        // RVA: 0x1E117E8
        protected virtual void Awake()
        {
            if (behaviour == null) behaviour = GetComponent<InputBehaviour>();
        }

        // RVA: 0x1E11A98
        public DragBehaviour() { }
    }
}
