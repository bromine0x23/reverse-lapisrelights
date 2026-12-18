// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Framework.EventListenerModule.EventListenerManager
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using LuaInterface;
using Oz.GameFramework.Runtime;
using Oz.Timeline;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;

namespace Oz.Framework.EventListenerModule
{
    public class EventListenerManager : MonoBehaviour
    {

        // RVA: 0x13FCCA4
        public static void AddUIListener(GameObject go, LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            EventTrigger trigger = UIEventTriggerHelper.AddMissingTrigger(go, (UIEventID)type);
            trigger.Add(new LuaUIEvent(luafunc, luaObject));
        }

        // RVA: 0x13FCEB0
        public static void RemoveUIListener(GameObject go, LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            EventTrigger trigger = UIEventTriggerHelper.GetTrigger(go, (UIEventID)type);
            if (trigger != null)
            {
                // RVA: 0x13FD078 / 0x13FF470 (DisplayClass1_0 .ctor / predicate)
                trigger.RemoveAll(e =>
                {
                    if (e is LuaUIEvent luaEvent
                        && luaEvent.luaFunc.Equals(luafunc)
                        && luaEvent.luaObject.Equals(luaObject))
                    {
                        luaEvent.luaFunc.DelayDispose();
                        luaEvent.luaObject.Dispose();
                        return true;
                    }
                    return false;
                });
            }
            luafunc.Dispose();
            luaObject.Dispose();
        }

        // RVA: 0x13FD0F4
        [NoToLua]
        public static void AddUIListener(GameObject go, UnityAction<BaseEventData> callback, UIEventID type)
        {
            if (go == null || callback == null)
            {
                return;
            }

            EventTrigger trigger = UIEventTriggerHelper.AddMissingTrigger(go, type);
            trigger.Add(new ActionUIEvent(callback));
        }

        // RVA: 0x13FD1D4
        [NoToLua]
        public static void RemoveUIListener(GameObject go, UnityAction<BaseEventData> callback, UIEventID type)
        {
            if (go == null || callback == null)
            {
                return;
            }

            EventTrigger trigger = UIEventTriggerHelper.GetTrigger(go, type);
            if (trigger != null)
            {
                // RVA: 0x13FD31C / 0x13FF56C (DisplayClass3_0 .ctor / predicate)
                trigger.RemoveAll(e => e is ActionUIEvent actionEvent && actionEvent.callback.Equals(callback));
            }
        }

        // RVA: 0x13FD324
        public static void AddToggleListener(GameObject go, LuaFunction luafunc, LuaTable luaObject)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            go.AddMissingComponent<ToggleListener>().RegisterTriggerLua(luaObject, luafunc);
        }

        // RVA: 0x13FD450
        public static void RemoveToggleListener(GameObject go, LuaFunction luafunc, LuaTable luaObject)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            ToggleListener listener = go.GetComponent<ToggleListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua(luaObject, luafunc);
            }
            else
            {
                luafunc.Dispose();
                luaObject.Dispose();
            }
        }

        // RVA: 0x13FD5D4
        [NoToLua]
        public static void AddToggleListener(GameObject go, UnityAction<bool> callback)
        {
            if (go == null || callback == null) return;
            go.AddMissingComponent<ToggleListener>().RegisterTrigger(callback);
        }

        // RVA: 0x13FD68C
        [NoToLua]
        public static void RemoveToggleListener(GameObject go, UnityAction<bool> callback)
        {
            if (go == null || callback == null) return;
            ToggleListener listener = go.GetComponent<ToggleListener>();
            if (listener != null) listener.UnregisterTrigger(callback);
        }

        // RVA: 0x13FD780
        public static bool ExecuteEvents(GameObject g, BaseEventData eventData, int type)
        {
            if (type == 4)
            {
                return UnityEngine.EventSystems.ExecuteEvents.Execute(
                    g, eventData, UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
            }

            return UnityEngine.EventSystems.ExecuteEvents.Execute(
                g, eventData, UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler);
        }

        // RVA: 0x13FD8BC
        public static void AddAnimListener(GameObject go, LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            go.AddMissingComponent<AnimationEventListener>()
                .RegisterTriggerLua((eAnimEventType)type, luaObject, luafunc);
        }

        // RVA: 0x13FD9FC
        public static void RemoveAnimListener(GameObject go, LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            AnimationEventListener listener = go.GetComponent<AnimationEventListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua((eAnimEventType)type, luaObject, luafunc);
            }
        }

        // RVA: 0x13FDB78
        public static void AddAnimListenerEventID(
            GameObject go, LuaFunction luafunc, LuaTable luaObject, string enentID)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            go.AddMissingComponent<AnimationEventListener>()
                .RegisterTriggerLua(enentID, luaObject, luafunc);
        }

        // RVA: 0x13FDCB8
        public static void RemoveAnimListenerEventID(
            GameObject go, LuaFunction luafunc, LuaTable luaObject, string enentID)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            AnimationEventListener listener = go.GetComponent<AnimationEventListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua(enentID, luaObject, luafunc);
            }
        }

        // RVA: 0x13FDE34
        [NoToLua]
        public static void AddAnimListener(GameObject go, UnityAction callback, eAnimEventType type)
        {
            if (go == null || callback == null) return;
            go.AddMissingComponent<AnimationEventListener>().RegisterTrigger(type, callback);
        }

        // RVA: 0x13FDEF0
        [NoToLua]
        public static void RemoveAnimListener(GameObject go, UnityAction callback, eAnimEventType type)
        {
            if (go == null || callback == null) return;
            AnimationEventListener listener = go.GetComponent<AnimationEventListener>();
            if (listener != null) listener.UnregisterTrigger(type, callback);
        }

        // RVA: 0x13FDFE8
        public static void AddFingerGestureListener(LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            FingerGestures.Instance.gameObject
                .AddMissingComponent<FingerGesturesListener>()
                .RegisterTriggerLua((eFingerGesturesType)type, luaObject, luafunc);
        }

        // RVA: 0x13FE164
        public static void RemoveFingerGestureListener(LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            FingerGesturesListener listener =
                FingerGestures.Instance.gameObject.GetComponent<FingerGesturesListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua((eFingerGesturesType)type, luaObject, luafunc);
            }
        }

        // RVA: 0x13FE324
        [NoToLua]
        public static void AddFingerGestureListener(UnityAction<Gesture> callback, eFingerGesturesType type)
        {
            if (callback == null || FingerGestures.Instance == null) return;
            FingerGestures.Instance.gameObject
                .AddMissingComponent<FingerGesturesListener>()
                .RegisterTrigger(type, callback);
        }

        // RVA: 0x13FE4BC
        [NoToLua]
        public static void RemoveFingerGestureListener(UnityAction<Gesture> callback, eFingerGesturesType type)
        {
            if (callback == null || FingerGestures.Instance == null)
            {
                return;
            }

            FingerGesturesListener listener =
                FingerGestures.Instance.gameObject.GetComponent<FingerGesturesListener>();
            if (listener != null)
            {
                listener.UnregisterTrigger(type, callback);
            }
        }

        // RVA: 0x13FE690
        public static void AddFingerListener(LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            FingerGestures.Instance.gameObject
                .AddMissingComponent<FingerEventListener>()
                .RegisterTriggerLua((eFingerEventType)type, luaObject, luafunc);
        }

        // RVA: 0x13FE80C
        public static void RemoveFingerListener(LuaFunction luaFunction, LuaTable luaObject, int type)
        {
            FingerEventListener listener =
                FingerGestures.Instance.gameObject.GetComponent<FingerEventListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua((eFingerEventType)type, luaObject, luaFunction);
            }
        }

        // RVA: 0x13FE958
        [NoToLua]
        public static void AddFingerListener(UnityAction<FingerEvent> callback, eFingerEventType type)
        {
            FingerGestures.Instance.gameObject
                .AddMissingComponent<FingerEventListener>()
                .RegisterTrigger(type, callback);
        }

        // RVA: 0x13FEA3C
        [NoToLua]
        public static void RemoveFingerListener(UnityAction<FingerEvent> callback, eFingerEventType type)
        {
            FingerEventListener listener =
                FingerGestures.Instance.gameObject.GetComponent<FingerEventListener>();
            if (listener != null)
            {
                listener.UnregisterTrigger(type, callback);
            }
        }

        // RVA: 0x13FEB74
        public static void AddPlayableDirectorListener(
            GameObject go, LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            go.AddMissingComponent<TimelineListener>()
                .RegisterTriggerLua((ePlayableDirectorEvent)type, luaObject, luafunc);
        }

        // RVA: 0x13FECB8
        public static void RemovePlayableDirectorListener(
            GameObject go, LuaFunction luaFunction, LuaTable luaObject, int type)
        {
            TimelineListener listener = go.GetComponent<TimelineListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua((ePlayableDirectorEvent)type, luaObject, luaFunction);
            }
        }

        // RVA: 0x13FED98
        [NoToLua]
        public static void AddPlayableDirectorListener(
            GameObject go, UnityAction<PlayableDirector> callback, ePlayableDirectorEvent type)
        {
            go.AddMissingComponent<TimelineListener>().RegisterTrigger(type, callback);
        }

        // RVA: 0x13FEE10
        [NoToLua]
        public static void RemovePlayableDirectorListener(
            GameObject go, UnityAction<PlayableDirector> callback, ePlayableDirectorEvent type)
        {
            TimelineListener listener = go.GetComponent<TimelineListener>();
            if (listener != null) listener.UnregisterTrigger(type, callback);
        }

        // RVA: 0x13FEEDC
        public static void AddTimelineMarkerListener(
            GameObject go, LuaFunction luafunc, LuaTable luaObject, string eventName)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            go.AddMissingComponent<TimelineMarkerListener>()
                .RegisterTriggerLua(eventName, luaObject, luafunc);
        }

        // RVA: 0x13FF020
        public static void RemoveTimelineMarkerListener(
            GameObject go, LuaFunction luaFunction, LuaTable luaObject, string eventName)
        {
            TimelineMarkerListener listener = go.GetComponent<TimelineMarkerListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua(eventName, luaObject, luaFunction);
            }
        }

        // RVA: 0x13FF100
        [NoToLua]
        public static void AddTimelineMarkerListener(
            GameObject go, UnityAction<Playable, EventData> callback, string eventName)
        {
            go.AddMissingComponent<TimelineMarkerListener>().RegisterTrigger(eventName, callback);
        }

        // RVA: 0x13FF178
        [NoToLua]
        public static void RemoveTimelineMarkerListener(
            GameObject go, UnityAction<Playable, EventData> callback, string eventName)
        {
            TimelineMarkerListener listener = go.GetComponent<TimelineMarkerListener>();
            if (listener != null) listener.UnregisterTrigger(eventName, callback);
        }

        // RVA: 0x13FF244
        public static void AddCinemachineEventListener(
            GameObject go, LuaFunction luafunc, LuaTable luaObject, int type)
        {
            if (go == null || luafunc == null)
            {
                if (luafunc != null) luafunc.Dispose();
                if (luaObject != null) luaObject.Dispose();
                return;
            }

            go.AddMissingComponent<CinemachineEventListener>()
                .RegisterTriggerLua((eCinemachineEventType)type, luaObject, luafunc);
        }

        // RVA: 0x13FF388
        public static void RemoveCinemachineEventListener(
            GameObject g, LuaFunction luaFunction, LuaTable luaObject, int type)
        {
            CinemachineEventListener listener = g.GetComponent<CinemachineEventListener>();
            if (listener != null)
            {
                listener.UnregisterTriggerLua((eCinemachineEventType)type, luaObject, luaFunction);
            }
        }

        // RVA: 0x13FF468
        public EventListenerManager()
        {
        }
    }
}
