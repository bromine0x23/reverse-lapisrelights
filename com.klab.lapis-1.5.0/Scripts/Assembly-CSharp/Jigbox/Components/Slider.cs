using Jigbox.UIControl;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public class Slider : Gauge
    {
        public enum SliderFillMethod
        {
            Horizontal = 0,
            Vertical = 1,
        }

        [UnityEngine.SerializeField] protected BasicButton button;            // 0x70
        [UnityEngine.SerializeField] protected RectTransform handle;          // 0x78
        protected ColumnGaugeViewBase columnView; // 0x80
        public bool press;                        // 0x88

        // RVA: 0x191247C
        public override void UpdateView()
        {
            base.UpdateView();
            UpdateHandle();
        }

        // RVA: 0x19124AC
        public void RecalculateView()
        {
            base.UpdateView();
            if (columnView != null) columnView.CalculatePoint(Value);
            UpdateHandle();
        }

        // RVA: 0x19124FC
        protected override void CreateView()
        {
            base.CreateView();
            columnView = view as ColumnGaugeViewBase;
        }

        // RVA: 0x1912590
        protected virtual void UpdateHandle()
        {
            if (handle == null || columnView == null) return;
            handle.position = columnView.CurrentPoint;
        }

        // RVA: 0x191263C
        protected virtual void OnInitDrag(PointerEventData eventData)
        {
            Value = GetValueFromEventData(eventData);
            UpdateHandle();
        }

        // RVA: 0x1912674
        protected virtual void OnBeginDrag(PointerEventData eventData)
        {
            Value = GetValueFromEventData(eventData);
            UpdateHandle();
        }

        // RVA: 0x19126AC
        protected virtual void OnDrag(PointerEventData eventData)
        {
            Value = GetValueFromEventData(eventData);
            UpdateHandle();
        }

        // RVA: 0x19126E4
        protected virtual void OnRelease(PointerEventData eventData) => press = false;

        // RVA: 0x19126EC
        protected virtual void OnPress(PointerEventData eventData) => press = true;

        // RVA: 0x19126F8
        protected virtual float GetValueFromEventData(PointerEventData eventData)
        {
            Vector3 point = PointerEventDataUtils.GetWorldPoint(eventData);
            if (columnView == null) return 0f;

            Vector3 origin = columnView.OriginPoint;
            Vector3 terminate = columnView.TerminatePoint;
            int fillMethod = model == null ? 0 : model.FillMethod;

            float value;
            if (fillMethod == 0)
            {
                float range = terminate.y - origin.y;
                value = Mathf.Abs(range) < float.Epsilon ? 0f : (point.y - origin.y) / range;
            }
            else if (fillMethod == 1)
            {
                float range = terminate.x - origin.x;
                value = Mathf.Abs(range) < float.Epsilon ? 0f : (point.x - origin.x) / range;
            }
            else
            {
                value = 0f;
            }
            return Mathf.Clamp01(value);
        }

        // RVA: 0x19127FC
        protected virtual void RegisterEvents()
        {
            if (button == null) return;
            button.AddEvent(InputEventType.OnInitDrag, OnInitDrag);
            button.AddEvent(InputEventType.OnBeginDrag, OnBeginDrag);
            button.AddEvent(InputEventType.OnDrag, OnDrag);
            button.AddEvent(InputEventType.OnRelease, OnRelease);
            button.AddEvent(InputEventType.OnPress, OnPress);
        }

        // RVA: 0x19129C0
        protected override void Awake()
        {
            base.Awake();
            RegisterEvents();
        }

        // RVA: 0x19129F4
        public Slider() { }
    }
}
