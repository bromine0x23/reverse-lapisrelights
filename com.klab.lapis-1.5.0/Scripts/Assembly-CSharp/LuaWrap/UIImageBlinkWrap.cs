// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1723908
using System;
using LuaInterface;

public class UIImageBlinkWrap
{
    // RVA: 0x1723714
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIImageBlink), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Blink", Blink);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("_smoothTime", get__smoothTime, set__smoothTime);
        L.EndClass();
    }

    // RVA: 0x1722FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Blink(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            UIImageBlink obj = (UIImageBlink)ToLua.CheckObject<UIImageBlink>(L, 1);
            obj.Blink();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1723134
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

    // RVA: 0x1723378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get__smoothTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((UIImageBlink)o)._smoothTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _smoothTime on a nil value"); }
    }

    // RVA: 0x1723548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set__smoothTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UIImageBlink)o)._smoothTime = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index _smoothTime on a nil value"); }
    }
}
