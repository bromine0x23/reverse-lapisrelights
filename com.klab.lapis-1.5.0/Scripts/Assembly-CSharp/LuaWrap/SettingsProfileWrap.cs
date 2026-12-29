// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17D6AC8
using System;
using LuaInterface;

public class SettingsProfileWrap
{
    // RVA: 0x17D68D4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SettingsProfile), typeof(UnityEngine.ScriptableObject), null);
        L.RegFunction("New", _CreateSettingsProfile);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("setting", get_setting, set_setting);
        L.EndClass();
    }

    // RVA: 0x17D6154
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateSettingsProfile(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: SettingsProfile.New");
            ToLua.Push(L, new SettingsProfile());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17D6308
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

    // RVA: 0x17D654C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_setting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SettingsProfile)o).setting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setting on a nil value"); }
    }

    // RVA: 0x17D66EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_setting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SettingsProfile)o).setting = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index setting on a nil value"); }
    }
}
