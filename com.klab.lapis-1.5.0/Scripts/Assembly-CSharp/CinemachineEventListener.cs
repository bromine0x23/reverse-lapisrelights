// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  CinemachineEventListener
//  VirtualCameraHook 的 Cinemachine 事件分发：维护 Entry 列表，按
//  eCinemachineEventType 触发 UnityEvent / Lua 回调。
// =============================================================================

using System;
using System.Collections.Generic;
using Cinemachine;
using LuaInterface;
using Oz.Timeline;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

public class CinemachineEventListener : VirtualCameraHook
{
    public class TriggerEvent : UnityEvent<eCinemachineEventType>
    {
        // RVA: 0x20F1E80
        public TriggerEvent()
        {
        }
    }

    [Serializable]
    public class Entry
    {
        public eCinemachineEventType eventID;
        public TriggerEvent callback;

        // RVA: 0x20F1994
        public Entry()
        {
            callback = new TriggerEvent();
        }
    }

    public class LuaTriggerEvent : TriggerEvent
    {
        public LuaFunction luaFunc;
        public LuaTable luaObject;

        // RVA: 0x20F1ED0
        public LuaTriggerEvent()
        {
        }

        // RVA: 0x20F19F8
        public LuaTriggerEvent(LuaFunction luaFunc, LuaTable luaObject)
            : base()
        {
            this.luaFunc = luaFunc;
            this.luaObject = luaObject;
            AddListener(Callback);
        }

        // RVA: 0x20F1ED4
        private void Callback(eCinemachineEventType v)
        {
            luaFunc.Call(luaObject, v);
        }
    }

    [SerializeField]
    [FormerlySerializedAs("delegates")]
    private List<Entry> m_Delegates;

    // RVA: 0x20F1858
    public List<Entry> triggers
    {
        get
        {
            if (m_Delegates == null)
            {
                m_Delegates = new List<Entry>();
            }
            return m_Delegates;
        }
        // RVA: 0x20F18CC
        set { m_Delegates = value; }
    }

    // RVA: 0x20F18D4
    public void RegisterTriggerLua(eCinemachineEventType evenID, LuaTable luaObject, LuaFunction luaFunc)
    {
        Entry entry = new Entry();
        entry.eventID = evenID;
        entry.callback = new LuaTriggerEvent(luaFunc, luaObject);
        triggers.Add(entry);
    }

    // RVA: 0x20F1A9C（谓词 0x20F1D64）
    public void UnregisterTriggerLua(eCinemachineEventType evenID, LuaTable luaObject, LuaFunction luaFunc)
    {
        triggers.RemoveAll(e =>
        {
            LuaTriggerEvent l = e.callback as LuaTriggerEvent;
            if (l == null || e.eventID != evenID)
            {
                return false;
            }
            if (!l.luaFunc.Equals(luaFunc) || !l.luaObject.Equals(luaObject))
            {
                return false;
            }
            l.luaFunc.DelayDispose();
            l.luaObject.Dispose();
            return true;
        });
        luaFunc.DelayDispose();
        luaObject.Dispose();
    }

    // RVA: 0x20F1BB0
    public override void OnCinemachineActived(ICinemachineCamera activeCamera, ICinemachineCamera activeCameraPreviousFrame)
    {
        int count = triggers.Count;
        for (int i = 0; i < count; i++)
        {
            Entry entry = triggers[i];
            if (entry.eventID == eCinemachineEventType.Active && entry.callback != null)
            {
                entry.callback.Invoke(eCinemachineEventType.Active);
            }
        }
    }

    // RVA: 0x20F1C84
    public override void OnCinemachineBlendComplete()
    {
        int count = triggers.Count;
        for (int i = 0; i < count; i++)
        {
            Entry entry = triggers[i];
            if (entry.eventID == eCinemachineEventType.BlendComplete && entry.callback != null)
            {
                entry.callback.Invoke(eCinemachineEventType.BlendComplete);
            }
        }
    }

    // RVA: 0x20F1D5C
    public CinemachineEventListener()
    {
    }
}
