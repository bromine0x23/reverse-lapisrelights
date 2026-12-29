// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B3340
using System;
using LuaInterface;
using UnityEngine.Events;

public class UnityEngine_Events_UnityEventWrap
{
    // RVA: 0x24B3134
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UnityEvent), typeof(UnityEventBase), null);
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("Invoke", Invoke);
        L.RegFunction("New", _CreateUnityEngine_Events_UnityEvent);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24B2A34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Events_UnityEvent(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Events.UnityEvent.New");
            ToLua.PushObject(L, new UnityEvent());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B2BEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent obj = (UnityEvent)ToLua.CheckObject<UnityEvent>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.AddListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B2DCC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEvent obj = (UnityEvent)ToLua.CheckObject<UnityEvent>(L, 1);
            UnityAction arg0 = (UnityAction)ToLua.CheckDelegate<UnityAction>(L, 2);
            obj.RemoveListener(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B2FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Invoke(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UnityEvent obj = (UnityEvent)ToLua.CheckObject<UnityEvent>(L, 1);
            obj.Invoke();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
