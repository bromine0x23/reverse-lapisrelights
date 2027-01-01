// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FingerGesturesListener（UnityEvent / Lua 触发器分发）
//  来源：dump_model.json + IDA ARM64（fgl-listener.json）
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class FingerGesturesListener : MonoBehaviour
{
    [SerializeField]
    private List<Entry> m_Delegates;   // 0x18

    // RVA: 0x1A32C70
    public List<Entry> triggers
    {
        get
        {
            if (m_Delegates == null) m_Delegates = new List<Entry>();
            return m_Delegates;
        }
        // RVA: 0x1A32CE4
        set { m_Delegates = value; }
    }

    // RVA: 0x1A32CEC
    public void RegisterTrigger(eFingerGesturesType evenID, UnityAction<Gesture> callback)
    {
        Entry entry = new Entry();
        entry.eventID = evenID;
        entry.callback = new CTriggerEvent(callback);
        triggers.Add(entry);
    }

    // RVA: 0x1A32EA0（谓词 0x1A3391C）
    public void UnregisterTrigger(eFingerGesturesType evenID, UnityAction<Gesture> callback)
    {
        triggers.RemoveAll(e =>
        {
            CTriggerEvent c = e.callback as CTriggerEvent;
            return c != null && e.eventID == evenID && c.callback.Equals(callback);
        });
    }

    // RVA: 0x1A32F80
    public void RegisterTriggerLua(eFingerGesturesType evenID, LuaTable luaObject, LuaFunction luaFunc)
    {
        Entry entry = new Entry();
        entry.eventID = evenID;
        entry.callback = new LuaTriggerEvent(luaFunc, luaObject);
        triggers.Add(entry);
    }

    // RVA: 0x1A330E4（谓词 0x1A33800）
    public void UnregisterTriggerLua(eFingerGesturesType evenID, LuaTable luaObject, LuaFunction luaFunc)
    {
        triggers.RemoveAll(e =>
        {
            LuaTriggerEvent l = e.callback as LuaTriggerEvent;
            if (l == null || e.eventID != evenID) return false;
            if (!l.luaFunc.Equals(luaFunc) || !l.luaObject.Equals(luaObject)) return false;

            l.luaFunc.DelayDispose();
            l.luaObject.Dispose();
            return true;
        });
        luaFunc.DelayDispose();
        luaObject.Dispose();
    }

    private void Dispatch(eFingerGesturesType eventID, Gesture gesture)
    {
        int count = triggers.Count;
        for (int i = 0; i < count; i++)
        {
            Entry entry = triggers[i];
            if (entry.eventID == eventID && entry.callback != null)
                entry.callback.Invoke(gesture);
        }
    }

    // RVA: 0x1A331F8
    public void OnTap(TapGesture guesture) { Dispatch(eFingerGesturesType.Tap, guesture); }

    // RVA: 0x1A332D0
    public void OnDrag(DragGesture guesture) { Dispatch(eFingerGesturesType.Drag, guesture); }

    // RVA: 0x1A333AC
    public void OnLongPress(LongPressGesture guesture) { Dispatch(eFingerGesturesType.LongPress, guesture); }

    // RVA: 0x1A33488
    public void OnPinch(PinchGesture guesture) { Dispatch(eFingerGesturesType.Pinch, guesture); }

    // RVA: 0x1A33564
    public void OnPointCloud(PointCloudGesture guesture) { Dispatch(eFingerGesturesType.PointCloud, guesture); }

    // RVA: 0x1A33640
    public void OnSwipe(SwipeGesture guesture) { Dispatch(eFingerGesturesType.Swipe, guesture); }

    // RVA: 0x1A3371C
    public void OnTwist(TwistGesture guesture) { Dispatch(eFingerGesturesType.Twist, guesture); }

    // RVA: 0x1A337F8
    public FingerGesturesListener() : base() { }

    public class TriggerEvent : UnityEvent<Gesture>
    {
        // RVA: 0x1A339F8
        public TriggerEvent() : base() { }
    }

    [Serializable]
    public class Entry
    {
        public eFingerGesturesType eventID;   // 0x10
        public TriggerEvent callback;         // 0x18

        // RVA: 0x1A32D9C
        public Entry()
        {
            callback = new TriggerEvent();
        }
    }

    public class LuaTriggerEvent : TriggerEvent
    {
        public LuaFunction luaFunc;   // 0x30
        public LuaTable luaObject;    // 0x38

        // RVA: 0x1A33AB0
        public LuaTriggerEvent() : base() { }

        // RVA: 0x1A33040
        public LuaTriggerEvent(LuaFunction luaFunc, LuaTable luaObject) : base()
        {
            this.luaFunc = luaFunc;
            this.luaObject = luaObject;
            AddListener(Callback);
        }

        // RVA: 0x1A33AB4
        private void Callback(Gesture gestures)
        {
            luaFunc.Call(luaObject, gestures);
        }
    }

    public class CTriggerEvent : TriggerEvent
    {
        public UnityAction<Gesture> callback;   // 0x30

        // RVA: 0x1A339F4
        public CTriggerEvent() : base() { }

        // RVA: 0x1A32E00
        public CTriggerEvent(UnityAction<Gesture> callback) : base()
        {
            this.callback = callback;
            AddListener(Callback);
        }

        // RVA: 0x1A33A48
        private void Callback(Gesture gestures)
        {
            callback.Invoke(gestures);
        }
    }
}
