// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ToggleListener
//  Awake 绑定 Toggle.onValueChanged；维护 ToggleEvent 触发器列表，支持
//  C# UnityAction<bool> 与 Lua 回调的注册/注销与值变化分发。
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ToggleListener : MonoBehaviour
{
    public class LuaToggleTriggerEvent : Toggle.ToggleEvent
    {
        public LuaFunction luaFunc;
        public LuaTable luaObject;

        // RVA: 0x1453A24
        public LuaToggleTriggerEvent(LuaFunction luaFunc, LuaTable luaObject)
            : base()
        {
            this.luaFunc = luaFunc;
            this.luaObject = luaObject;
            AddListener(Callback);
        }

        // RVA: 0x1453DF4
        private void Callback(bool isOn)
        {
            luaFunc.Call(luaObject, isOn);
        }
    }

    public class CToggleTriggerEvent : Toggle.ToggleEvent
    {
        public UnityAction<bool> callback;

        // RVA: 0x145380C
        public CToggleTriggerEvent(UnityAction<bool> callback)
            : base()
        {
            this.callback = callback;
            AddListener(Callback);
        }

        // RVA: 0x1453D8C
        private void Callback(bool isOn)
        {
            callback.Invoke(isOn);
        }
    }

    [SerializeField]
    [FormerlySerializedAs("delegates")]
    private List<Toggle.ToggleEvent> m_Delegates;

    private Toggle _toggle;

    // RVA: 0x14534D4
    public List<Toggle.ToggleEvent> triggers
    {
        get
        {
            if (m_Delegates == null)
            {
                m_Delegates = new List<Toggle.ToggleEvent>();
            }
            return m_Delegates;
        }
        // RVA: 0x1453548
        set { m_Delegates = value; }
    }

    // RVA: 0x1453550
    private void Awake()
    {
        _toggle = GetComponent<Toggle>();
        _toggle.onValueChanged.AddListener(OnValueChanged);
    }

    // RVA: 0x1453608
    private void OnDestroy()
    {
        _toggle.onValueChanged.RemoveListener(OnValueChanged);
    }

    // RVA: 0x14536AC
    private void OnValueChanged(bool isOn)
    {
        int count = triggers.Count;
        for (int i = 0; i < count; i++)
        {
            triggers[i].Invoke(isOn);
        }
    }

    // RVA: 0x1453778
    public void RegisterTrigger(UnityAction<bool> callback)
    {
        triggers.Add(new CToggleTriggerEvent(callback));
    }

    // RVA: 0x14538B0（谓词 0x1453BD8）
    public void UnregisterTrigger(UnityAction<bool> callback)
    {
        triggers.RemoveAll(e =>
        {
            CToggleTriggerEvent c = e as CToggleTriggerEvent;
            return c != null && c.callback.Equals(callback);
        });
    }

    // RVA: 0x1453988
    public void RegisterTriggerLua(LuaTable luaObject, LuaFunction luaFunc)
    {
        triggers.Add(new LuaToggleTriggerEvent(luaFunc, luaObject));
    }

    // RVA: 0x1453ACC（谓词 0x1453C90）
    public void UnregisterTriggerLua(LuaTable luaObject, LuaFunction luaFunc)
    {
        triggers.RemoveAll(e =>
        {
            LuaToggleTriggerEvent l = e as LuaToggleTriggerEvent;
            if (l == null || !l.luaFunc.Equals(luaFunc) || !l.luaObject.Equals(luaObject))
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

    // RVA: 0x1453BD0
    public ToggleListener()
    {
    }
}
