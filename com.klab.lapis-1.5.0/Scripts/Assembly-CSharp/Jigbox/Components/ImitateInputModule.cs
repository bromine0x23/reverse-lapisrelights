using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Jigbox.Components
{
    public sealed class ImitateInputModule : PointerInputModule
    {
        private static readonly int ShiftId = 100; // 0x0
        private readonly List<RaycastResult> raycastResultCache = new List<RaycastResult>();

        // RVA: 0x1E1F448
        public override void Process()
        {
            var manager = ImitateInputTargetManager.Instance;
            if (manager != null) manager.ChangeValidate(true);

            if (Input.touchSupported) UpdateTouchEvents();
            else UpdateMouseEvents();

            if (manager != null) manager.ChangeValidate(false);
        }

        // RVA: 0x1E1FAEC
        public override bool IsModuleSupported() => true;

        // RVA: 0x1E1F778
        private void UpdateTouchEvents()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                var eventData = GetPointerEventData(touch, out bool pressed, out bool released);
                if (eventData == null) continue;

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
            bool held = Input.GetMouseButton(0);

            if (!GetPointerData(kMouseLeftId, out PointerEventData eventData, true)) return;

            Vector2 position = Input.mousePosition;
            eventData.delta = position - eventData.position;
            eventData.position = position;
            eventData.scrollDelta = Vector2.zero;

            if (eventSystem != null)
            {
                eventSystem.RaycastAll(eventData, raycastResultCache);
                eventData.pointerCurrentRaycast = GetFirstRaycast();
                raycastResultCache.Clear();
            }

            ProcessPress(eventData, pressed, released);

            if (!pressed && !released && !held)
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
            pressed = touch.phase == TouchPhase.Began;
            released = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;

            if (!GetPointerData(pointerId, out PointerEventData eventData, true)) return null;

            Vector2 position = touch.position;
            if (pressed) eventData.delta = Vector2.zero;
            else eventData.delta = position - eventData.position;
            eventData.position = position;
            eventData.scrollDelta = Vector2.zero;

            if (eventSystem != null)
            {
                eventSystem.RaycastAll(eventData, raycastResultCache);
                eventData.pointerCurrentRaycast = GetFirstRaycast();
                raycastResultCache.Clear();
            }

            return eventData;
        }

        // RVA: 0x1E20404
        private RaycastResult GetFirstRaycast()
        {
            for (int i = 0; i < raycastResultCache.Count; i++)
            {
                var result = raycastResultCache[i];
                if (result.gameObject == null) continue;
                var manager = ImitateInputTargetManager.Instance;
                if (manager != null && !manager.IsValidTarget(result.gameObject)) continue;
                return result;
            }
            return default;
        }

        // RVA: 0x1E1FD6C
        private void ProcessPress(PointerEventData eventData, bool pressed, bool released)
        {
            if (eventData == null || eventSystem == null) return;

            var currentOverGo = eventData.pointerCurrentRaycast.gameObject;

            if (pressed)
            {
                eventData.pointerPressRaycast = eventData.pointerCurrentRaycast;
                eventData.eligibleForClick = true;
                eventData.delta = Vector2.zero;
                eventData.dragging = false;
                eventData.useDragThreshold = true;
                eventData.pressPosition = eventData.position;
                eventData.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(currentOverGo);

                var newPressed = ExecuteEvents.ExecuteHierarchy(currentOverGo, eventData,
                    ExecuteEvents.pointerDownHandler);
                if (newPressed == null)
                    newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentOverGo);

                if (newPressed != eventData.pointerPress)
                {
                    eventData.pointerPress = newPressed;
                    eventData.rawPointerPress = currentOverGo;
                    eventData.clickCount = 0;
                    eventData.clickTime = Time.unscaledTime;
                }
                else
                {
                    eventData.clickCount++;
                }

                if (newPressed != null)
                {
                    eventData.pointerPress = newPressed;
                    ExecuteEvents.Execute(newPressed, eventData, ExecuteEvents.pointerDownHandler);
                }
            }

            if (released)
            {
                if (eventData.pointerPress != null)
                    ExecuteEvents.Execute(eventData.pointerPress, eventData, ExecuteEvents.pointerUpHandler);

                if (eventData.pointerDrag != null)
                    ExecuteEvents.Execute(eventData.pointerDrag, eventData, ExecuteEvents.endDragHandler);

                eventData.pointerPress = null;
                eventData.rawPointerPress = null;
                eventData.pointerDrag = null;
                eventData.dragging = false;
                eventData.eligibleForClick = false;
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
