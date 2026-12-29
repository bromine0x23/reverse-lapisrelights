// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1F87F14
using System;
using LuaInterface;
using UnityEngine;

public class MaterialAnimatorWrap
{
    // RVA: 0x1F87AC8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MaterialAnimator), typeof(MonoBehaviour), null);
        L.RegFunction("ChangeMatTo", ChangeMatTo);
        L.RegFunction("ApplyProperties", ApplyProperties);
        L.RegFunction("Play", Play);
        L.RegFunction("TestPlay", TestPlay);
        L.RegFunction("Default", Default);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("controller", get_controller, set_controller);
        L.RegVar("Playing", get_Playing, set_Playing);
        L.RegVar("Current", get_Current, set_Current);
        L.RegVar("time", get_time, null);
        L.RegVar("Renderer", get_Renderer, null);
        L.EndClass();
    }

    // RVA: 0x1F86118
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeMatTo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MaterialAnimator obj = (MaterialAnimator)ToLua.CheckObject<MaterialAnimator>(L, 1);
            MaterialState arg0 = (MaterialState)ToLua.CheckObject<MaterialState>(L, 2);
            obj.ChangeMatTo(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F8630C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyProperties(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            MaterialAnimator obj = (MaterialAnimator)ToLua.CheckObject<MaterialAnimator>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.ApplyProperties(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F864D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                MaterialAnimator obj = (MaterialAnimator)ToLua.CheckObject<MaterialAnimator>(L, 1);
                obj.Play(null);
                return 0;
            }
            if (count == 2)
            {
                MaterialAnimator obj = (MaterialAnimator)ToLua.CheckObject<MaterialAnimator>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                obj.Play(arg0);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: MaterialAnimator.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F86780
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TestPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MaterialAnimator obj = (MaterialAnimator)ToLua.CheckObject<MaterialAnimator>(L, 1);
            obj.TestPlay();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F86900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Default(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            MaterialAnimator obj = (MaterialAnimator)ToLua.CheckObject<MaterialAnimator>(L, 1);
            obj.Default();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F86A80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1F86CB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_controller(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((MaterialAnimator)o).controller);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index controller on a nil value"); }
    }

    // RVA: 0x1F86E50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Playing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((MaterialAnimator)o).Playing);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Playing on a nil value"); }
    }

    // RVA: 0x1F87014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Current(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((MaterialAnimator)o).Current);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Current on a nil value"); }
    }

    // RVA: 0x1F871C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((MaterialAnimator)o).time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index time on a nil value"); }
    }

    // RVA: 0x1F87394
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Renderer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((MaterialAnimator)o).Renderer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Renderer on a nil value"); }
    }

    // RVA: 0x1F87538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_controller(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MaterialAnimator)o).controller = (MaterialStateController)ToLua.CheckObject<MaterialStateController>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index controller on a nil value"); }
    }

    // RVA: 0x1F8771C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Playing(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MaterialAnimator)o).Playing = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Playing on a nil value"); }
    }

    // RVA: 0x1F878E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Current(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MaterialAnimator)o).Current = (MaterialState)ToLua.CheckObject<MaterialState>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Current on a nil value"); }
    }

    // RVA: 0x1F87F14
    public MaterialAnimatorWrap()
    {
    }
}
