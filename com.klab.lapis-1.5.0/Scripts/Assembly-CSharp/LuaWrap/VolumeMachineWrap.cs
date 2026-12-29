// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2C76D8C
using System;
using LuaInterface;
using SeanLib.PostProcessV2;

public class VolumeMachineWrap
{
    // RVA: 0x2C7689C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(VolumeMachine), typeof(object), null);
        L.RegFunction("SetStates", SetStates);
        L.RegFunction("OnPreRender", OnPreRender);
        L.RegFunction("RefreshPostFX", RefreshPostFX);
        L.RegFunction("OnEnterVolume", OnEnterVolume);
        L.RegFunction("OnExitVolume", OnExitVolume);
        L.RegFunction("OnEnable", OnEnable);
        L.RegFunction("OnValidate", OnValidate);
        L.RegFunction("New", _CreateVolumeMachine);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Layer", get_Layer, set_Layer);
        L.RegVar("Default", get_Default, set_Default);
        L.RegVar("interpType", get_interpType, set_interpType);
        L.RegVar("State", get_State, set_State);
        L.RegVar("ActiveInterp", get_ActiveInterp, null);
        L.EndClass();
    }

    // RVA: 0x2C747CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateVolumeMachine(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: VolumeMachine.New");
            ToLua.PushObject(L, new VolumeMachine());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C74980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetStates(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
                SeanPostProcessSetting arg0 = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 2);
                LuaDLL.lua_pushboolean(L, obj.SetStates(arg0));
                return 1;
            }
            else if (count == 3)
            {
                VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
                SeanPostProcessSetting arg0 = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 2);
                SeanPostProcessSetting arg1 = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 3);
                LuaDLL.lua_pushboolean(L, obj.SetStates(arg0, arg1));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: VolumeMachine.SetStates");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C74DA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPreRender(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
            obj.OnPreRender();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C74F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RefreshPostFX(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
            SeanPostProcessSetting arg0 = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 2);
            SeanPostProcessSetting arg1 = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 3);
            obj.RefreshPostFX(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C75160
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEnterVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
            SeanPostProcessVolume arg0 = (SeanPostProcessVolume)ToLua.CheckObject<SeanPostProcessVolume>(L, 2);
            obj.OnEnterVolume(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C75344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnExitVolume(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
            SeanPostProcessVolume arg0 = (SeanPostProcessVolume)ToLua.CheckObject<SeanPostProcessVolume>(L, 2);
            obj.OnExitVolume(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C75528
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnEnable(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
            obj.OnEnable();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C756AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnValidate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            VolumeMachine obj = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 1);
            obj.OnValidate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2C75830
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Layer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VolumeMachine)o).Layer);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Layer on a nil value"); }
    }

    // RVA: 0x2C759D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Default(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VolumeMachine)o).Default);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Default on a nil value"); }
    }

    // RVA: 0x2C75B70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_interpType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VolumeMachine)o).interpType);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index interpType on a nil value"); }
    }

    // RVA: 0x2C75D2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_State(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((VolumeMachine)o).State);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index State on a nil value"); }
    }

    // RVA: 0x2C75EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ActiveInterp(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((VolumeMachine)o).ActiveInterp);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ActiveInterp on a nil value"); }
    }

    // RVA: 0x2C76094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Layer(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((VolumeMachine)o).Layer = (SeanPostProcessLayer)ToLua.CheckObject<SeanPostProcessLayer>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Layer on a nil value"); }
    }

    // RVA: 0x2C7627C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Default(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((VolumeMachine)o).Default = (SettingsProfile)ToLua.CheckObject<SettingsProfile>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Default on a nil value"); }
    }

    // RVA: 0x2C76464
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_interpType(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((VolumeMachine)o).interpType = (VolumeMachine.InterpType)ToLua.CheckObject(L, 2, typeof(VolumeMachine.InterpType));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index interpType on a nil value"); }
    }

    // RVA: 0x2C76680
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_State(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((VolumeMachine)o).State = (VolumeMachine.VolumeState)ToLua.CheckObject(L, 2, typeof(VolumeMachine.VolumeState));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index State on a nil value"); }
    }
}
