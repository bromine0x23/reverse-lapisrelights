using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public sealed class ImitateInputModule : PointerInputModule
    {
        private static readonly int ShiftId = 100; // 0x0

        // RVA: 0x1E1F448
        public override void Process()
        {
            ImitateInputTargetManager.Instance.ChangeValidate(true);

            if (Input.touchSupported) UpdateTouchEvents();
            else UpdateMouseEvents();

            ImitateInputTargetManager.Instance.ChangeValidate(false);
        }

        // RVA: 0x1E1FAEC
        public override bool IsModuleSupported() => false;

        // RVA: 0x1E1F778
        private void UpdateTouchEvents()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                var eventData = GetPointerEventData(touch, out bool pressed, out bool released);

                ProcessPress(eventData, pressed, released);

                if (released)
                {
                    RemovePointerData(eventData);
                }
                else
                {
                    ProcessMove(eventData);
                    ProcessDrag(eventData);
                }
            }
        }

        // RVA: 0x1E1F86C
        private void UpdateMouseEvents()
        {
            bool pressed = Input.GetMouseButtonDown(0);
            bool released = Input.GetMouseButtonUp(0);
            if (!pressed && !released && !Input.GetMouseButton(0)) return;

            bool created = GetPointerData(ShiftId, out PointerEventData eventData, true);
            eventData.Reset();
            Vector2 position = Input.mousePosition;
            Vector2 previous = created ? position : eventData.position;
            eventData.delta = pressed ? Vector2.zero : position - previous;
            eventData.position = position;
            eventData.button = PointerEventData.InputButton.Left;
            eventSystem.RaycastAll(eventData, m_RaycastResultCache);
            eventData.pointerCurrentRaycast = GetFirstRaycast();
            m_RaycastResultCache.Clear();

            ProcessPress(eventData, pressed, released);

            if (released)
            {
                RemovePointerData(eventData);
                return;
            }

            ProcessMove(eventData);
            ProcessDrag(eventData);
        }

        // RVA: 0x1E1FAF4
        private PointerEventData GetPointerEventData(Touch touch, out bool pressed, out bool released)
        {
            int pointerId = ShiftId + touch.fingerId;
            bool created = GetPointerData(pointerId, out PointerEventData eventData, true);
            eventData.Reset();
            pressed = created || touch.phase == TouchPhase.Began;
            released = touch.phase == TouchPhase.Canceled || touch.phase == TouchPhase.Ended;
            Vector2 previous = created ? touch.position : eventData.position;
            eventData.delta = pressed ? Vector2.zero : touch.position - previous;
            eventData.position = touch.position;
            eventData.button = PointerEventData.InputButton.Left;
            eventSystem.RaycastAll(eventData, m_RaycastResultCache);
            eventData.pointerCurrentRaycast = GetFirstRaycast();
            m_RaycastResultCache.Clear();

            return eventData;
        }

        // RVA: 0x1E20404
        private RaycastResult GetFirstRaycast()
        {
            for (int i = 0; i < m_RaycastResultCache.Count; i++)
            {
                var target = m_RaycastResultCache[i].gameObject;
                if (target != null && ImitateInputTargetManager.Instance.IsValidTarget(target))
                    return m_RaycastResultCache[i];
            }
            return default;
        }

        // RVA: 0x1E1FD6C
        private void ProcessPress(PointerEventData eventData, bool pressed, bool released)
        {
            var currentOverGo = eventData.pointerCurrentRaycast.gameObject;

            if (pressed)
            {
                eventData.eligibleForClick = true;
                eventData.delta = Vector2.zero;
                eventData.dragging = false;
                eventData.useDragThreshold = true;
                eventData.pressPosition = eventData.position;
                eventData.pointerPressRaycast = eventData.pointerCurrentRaycast;
                DeselectIfSelectionChanged(currentOverGo, eventData);

                var newPressed = ExecuteEvents.ExecuteHierarchy(currentOverGo, eventData,
                    ExecuteEvents.pointerDownHandler);
                if (newPressed == null)
                    newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);

                float time = Time.unscaledTime;
                eventData.clickCount = newPressed == eventData.lastPress && time - eventData.clickTime < .3f
                    ? eventData.clickCount + 1 : 1;
                eventData.pointerPress = newPressed;
                eventData.rawPointerPress = currentOverGo;
                eventData.clickTime = time;
                eventData.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(currentOverGo);
                if (eventData.pointerDrag != null)
                    ExecuteEvents.Execute(eventData.pointerDrag, eventData, ExecuteEvents.initializePotentialDrag);
            }

            if (released)
            {
                ExecuteEvents.Execute(eventData.pointerPress, eventData, ExecuteEvents.pointerUpHandler);
                var clickTarget = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);
                if (eventData.pointerPress == clickTarget && eventData.eligibleForClick)
                    ExecuteEvents.Execute(eventData.pointerPress, eventData, ExecuteEvents.pointerClickHandler);
                else if (eventData.pointerDrag != null && eventData.dragging)
                    ExecuteEvents.ExecuteHierarchy(currentOverGo, eventData, ExecuteEvents.dropHandler);
                eventData.eligibleForClick = false;
                eventData.pointerPress = null;
                eventData.rawPointerPress = null;
                if (eventData.pointerDrag != null && eventData.dragging)
                    ExecuteEvents.Execute(eventData.pointerDrag, eventData, ExecuteEvents.endDragHandler);
                eventData.dragging = false;
                eventData.pointerDrag = null;
                ExecuteEvents.ExecuteHierarchy(eventData.pointerEnter, eventData, ExecuteEvents.pointerExitHandler);
                eventData.pointerEnter = null;
            }
        }

        // RVA: 0x1E205D0
        private void Update() => Process();

        // RVA: 0x1E205E0
        public ImitateInputModule() { }

        // RVA: 0x1E205E8
        static ImitateInputModule() { }
    }
}
