// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23E0C70
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.EventSystems;

public class UnityEngine_EventSystems_BaseEventDataWrap
{
    // RVA: 0x23E0A78
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BaseEventData), typeof(AbstractEventData), null);
        L.RegFunction("New", _CreateUnityEngine_EventSystems_BaseEventData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("currentInputModule", get_currentInputModule, null);
        L.RegVar("selectedObject", get_selectedObject, set_selectedObject);
        L.EndClass();
    }

    // RVA: 0x23E02D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_EventSystems_BaseEventData(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 1)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.EventSystems.BaseEventData.New");
            EventSystem arg0 = (EventSystem)ToLua.CheckObject<EventSystem>(L, 1);
            ToLua.PushObject(L, new BaseEventData(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23E04F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_currentInputModule(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((BaseEventData)o).currentInputModule);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index currentInputModule on a nil value"); }
    }

    // RVA: 0x23E06A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_selectedObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BaseEventData)o).selectedObject);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedObject on a nil value"); }
    }

    // RVA: 0x23E085C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_selectedObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((BaseEventData)o).selectedObject = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index selectedObject on a nil value"); }
    }

}
