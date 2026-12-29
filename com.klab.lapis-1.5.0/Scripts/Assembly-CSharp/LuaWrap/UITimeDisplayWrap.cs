// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1E070E8
using System;
using LuaInterface;
using UnityEngine.UI;

public class UITimeDisplayWrap
{
    // RVA: 0x1E06EF4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UITimeDisplay), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Refresh", Refresh);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("label", get_label, set_label);
        L.EndClass();
    }

    // RVA: 0x1E0672C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Refresh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UITimeDisplay obj = (UITimeDisplay)ToLua.CheckObject<UITimeDisplay>(L, 1);
            obj.Refresh((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1E06928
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

    // RVA: 0x1E06B6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_label(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((UITimeDisplay)o).label);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index label on a nil value"); }
    }

    // RVA: 0x1E06D0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_label(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((UITimeDisplay)o).label = (Text)ToLua.CheckObject<Text>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index label on a nil value"); }
    }
}
