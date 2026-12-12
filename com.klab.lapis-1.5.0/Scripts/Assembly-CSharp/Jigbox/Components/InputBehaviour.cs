// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jigbox.Components.InputBehaviour
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  说明：所有接口回调默认空实现，由子类（ButtonBase 等）覆写。
// =============================================================================

using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public abstract class InputBehaviour : MonoBehaviour, IEventSystemHandler,
        IPointerDownHandler, IPointerUpHandler, IPointerClickHandler,
        IPointerEnterHandler, IPointerExitHandler, IDropHandler
    {
        // RVA: 0x1E2101C
        public virtual void OnPointerDown(PointerEventData eventData)
        {
        }

        // RVA: 0x1E21020
        public virtual void OnPointerUp(PointerEventData eventData)
        {
        }

        // RVA: 0x1E21024
        public virtual void OnPointerClick(PointerEventData eventData)
        {
        }

        // RVA: 0x1E21028
        public virtual void OnPointerEnter(PointerEventData eventData)
        {
        }

        // RVA: 0x1E2102C
        public virtual void OnPointerExit(PointerEventData eventData)
        {
        }

        // RVA: 0x1E21030
        public virtual void OnDrop(PointerEventData eventData)
        {
        }

        // RVA: 0x1E21034
        public virtual void OnInitializePotentialDrag(PointerEventData eventData)
        {
        }

        // RVA: 0x1E21038
        public virtual void OnBeginDrag(PointerEventData eventData)
        {
        }

        // RVA: 0x1E2103C
        public virtual void OnDrag(PointerEventData eventData)
        {
        }

        // RVA: 0x1E21040
        public virtual void OnEndDrag(PointerEventData eventData)
        {
        }

        // RVA: 0x1E0F730（仅调用 MonoBehaviour..ctor）
        protected InputBehaviour()
        {
        }
    }
}
