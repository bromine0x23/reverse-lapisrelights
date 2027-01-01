// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FingerEventListener（FingerEvent 的 UnityEvent / Lua 分发）
//  来源：dump_model.json + IDA ARM64（finger-listener.json）
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;

public class FingerEventListener : MonoBehaviour
{
    [SerializeField]
    private List<Entry> m_Delegates;   // 0x18

    // RVA: 0x1A2D9A0
    public List<Entry> triggers
    {
        get
        {
            if (m_Delegates == null) m_Delegates = new List<Entry>();
            return m_Delegates;
        }
        // RVA: 0x1A2DA14
        set { m_Delegates = value; }
    }

    // RVA: 0x1A2DA1C
    public void RegisterTrigger(eFingerEventType evenID, UnityAction<FingerEvent> callback)
    {
        Entry entry = new Entry();
        entry.eventID = evenID;
        entry.callback = new CTriggerEvent(callback);
        triggers.Add(entry);
    }

    // RVA: 0x1A2DBD0（谓词 0x1A2E3B8）
    public void UnregisterTrigger(eFingerEventType evenID, UnityAction<FingerEvent> callback)
    {
        triggers.RemoveAll(e =>
        {
            CTriggerEvent c = e.callback as CTriggerEvent;
            return c != null && e.eventID == evenID && c.callback.Equals(callback);
        });
    }

    // RVA: 0x1A2DCB0
    public void RegisterTriggerLua(eFingerEventType evenID, LuaTable luaObject, LuaFunction luaFunc)
    {
        Entry entry = new Entry();
        entry.eventID = evenID;
        entry.callback = new LuaTriggerEvent(luaFunc, luaObject);
        triggers.Add(entry);
    }

    // RVA: 0x1A2DE14（谓词 0x1A2E29C）
    public void UnregisterTriggerLua(eFingerEventType evenID, LuaTable luaObject, LuaFunction luaFunc)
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

    private void Dispatch(eFingerEventType eventID, FingerEvent fingerEvent)
    {
        int count = triggers.Count;
        for (int i = 0; i < count; i++)
        {
            Entry entry = triggers[i];
            if (entry.eventID == eventID && entry.callback != null)
                entry.callback.Invoke(fingerEvent);
        }
    }

    // RVA: 0x1A2DF28
    public void OnFingerUp(FingerUpEvent guesture) { Dispatch(eFingerEventType.Up, guesture); }

    // RVA: 0x1A2E004
    public void OnFingerHover(FingerHoverEvent guesture) { Dispatch(eFingerEventType.Hover, guesture); }

    // RVA: 0x1A2E0E0
    public void OnFingerMove(FingerMotionEvent guesture) { Dispatch(eFingerEventType.Motion, guesture); }

    // RVA: 0x1A2E1BC
    public void OnFingerDown(FingerDownEvent guesture) { Dispatch(eFingerEventType.Down, guesture); }

    // RVA: 0x1A2E294
    public FingerEventListener() : base() { }

    public class TriggerEvent : UnityEvent<FingerEvent>
    {
        // RVA: 0x1A2E494
        public TriggerEvent() : base() { }
    }

    [Serializable]
    public class Entry
    {
        public eFingerEventType eventID;   // 0x10
        public TriggerEvent callback;      // 0x18

        // RVA: 0x1A2DACC
        public Entry()
        {
            callback = new TriggerEvent();
        }
    }

    public class LuaTriggerEvent : TriggerEvent
    {
        public LuaFunction luaFunc;   // 0x30
        public LuaTable luaObject;    // 0x38

        // RVA: 0x1A2E54C
        public LuaTriggerEvent() : base() { }

        // RVA: 0x1A2DD70
        public LuaTriggerEvent(LuaFunction luaFunc, LuaTable luaObject) : base()
        {
            this.luaFunc = luaFunc;
            this.luaObject = luaObject;
            AddListener(Callback);
        }

        // RVA: 0x1A2E550
        private void Callback(FingerEvent sceneName)
        {
            luaFunc.Call(luaObject, sceneName);
        }
    }

    public class CTriggerEvent : TriggerEvent
    {
        public UnityAction<FingerEvent> callback;   // 0x30

        // RVA: 0x1A2E490
        public CTriggerEvent() : base() { }

        // RVA: 0x1A2DB30
        public CTriggerEvent(UnityAction<FingerEvent> callback) : base()
        {
            this.callback = callback;
            AddListener(Callback);
        }

        // RVA: 0x1A2E4E4
        private void Callback(FingerEvent sceneName)
        {
            callback.Invoke(sceneName);
        }
    }
}
