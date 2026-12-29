// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x17CE414
using System;
using System.Collections.Generic;
using LuaInterface;
using SeanLib.PostProcessV2;
using UnityEngine;

public class SeanLib_PostProcessV2_SeanPostProcessLayerWrap
{
    // RVA: 0x17CDEF0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SeanPostProcessLayer), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("OutputRT", OutputRT);
        L.RegFunction("SetRuntimeSetting", SetRuntimeSetting);
        L.RegFunction("OnPreRender", OnPreRender);
        L.RegFunction("ShowPostFXSequncen", ShowPostFXSequncen);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("volumeMachine", get_volumeMachine, set_volumeMachine);
        L.RegVar("RuntimeSetting", get_RuntimeSetting, set_RuntimeSetting);
        L.RegVar("Context", get_Context, set_Context);
        L.RegVar("BuiltinFX", get_BuiltinFX, set_BuiltinFX);
        L.RegVar("PostFX", get_PostFX, set_PostFX);
        L.RegVar("forceRenderTexture", get_forceRenderTexture, set_forceRenderTexture);
        L.RegVar("onPostRender", get_onPostRender, set_onPostRender);
        L.EndClass();
    }

    // RVA: 0x17CBCB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OutputRT(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SeanPostProcessLayer obj = (SeanPostProcessLayer)ToLua.CheckObject<SeanPostProcessLayer>(L, 1);
            RenderTexture ret = obj.OutputRT();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CBE54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetRuntimeSetting(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SeanPostProcessLayer obj = (SeanPostProcessLayer)ToLua.CheckObject<SeanPostProcessLayer>(L, 1);
            SeanPostProcessSetting arg0 = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 2);
            obj.SetRuntimeSetting(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CC04C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnPreRender(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SeanPostProcessLayer obj = (SeanPostProcessLayer)ToLua.CheckObject<SeanPostProcessLayer>(L, 1);
            obj.OnPreRender();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CC1D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowPostFXSequncen(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            SeanPostProcessLayer obj = (SeanPostProcessLayer)ToLua.CheckObject<SeanPostProcessLayer>(L, 1);
            obj.ShowPostFXSequncen();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CC354
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var left = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var right = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, left == right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17CC598
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_volumeMachine(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessLayer)o).volumeMachine);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index volumeMachine on a nil value"); }
    }

    // RVA: 0x17CC738
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RuntimeSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((SeanPostProcessLayer)o).RuntimeSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RuntimeSetting on a nil value"); }
    }

    // RVA: 0x17CC8D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Context(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SeanPostProcessLayer)o).Context);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Context on a nil value"); }
    }

    // RVA: 0x17CCA80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_BuiltinFX(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SeanPostProcessLayer)o).BuiltinFX);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BuiltinFX on a nil value"); }
    }

    // RVA: 0x17CCC28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_PostFX(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((SeanPostProcessLayer)o).PostFX);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PostFX on a nil value"); }
    }

    // RVA: 0x17CCDD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forceRenderTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((SeanPostProcessLayer)o).forceRenderTexture);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forceRenderTexture on a nil value"); }
    }

    // RVA: 0x17CCF98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_onPostRender(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((SeanPostProcessLayer)o).onPostRender);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onPostRender on a nil value"); }
    }

    // RVA: 0x17CD138
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_volumeMachine(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SeanPostProcessLayer)o).volumeMachine = (VolumeMachine)ToLua.CheckObject<VolumeMachine>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index volumeMachine on a nil value"); }
    }

    // RVA: 0x17CD320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_RuntimeSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SeanPostProcessLayer)o).RuntimeSetting = (SeanPostProcessSetting)ToLua.CheckObject<SeanPostProcessSetting>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index RuntimeSetting on a nil value"); }
    }

    // RVA: 0x17CD508
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Context(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SeanPostProcessLayer)o).Context = (SeanPostProcessContext)ToLua.CheckObject(L, 2, typeof(SeanPostProcessContext));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Context on a nil value"); }
    }

    // RVA: 0x17CD710
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_BuiltinFX(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SeanPostProcessLayer)o).BuiltinFX = (List<EffectRenderer>)ToLua.CheckObject(L, 2, typeof(List<EffectRenderer>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index BuiltinFX on a nil value"); }
    }

    // RVA: 0x17CD934
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_PostFX(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SeanPostProcessLayer)o).PostFX = (List<PostEffectRender>)ToLua.CheckObject(L, 2, typeof(List<PostEffectRender>));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index PostFX on a nil value"); }
    }

    // RVA: 0x17CDB58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_forceRenderTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SeanPostProcessLayer)o).forceRenderTexture = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forceRenderTexture on a nil value"); }
    }

    // RVA: 0x17CDD24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_onPostRender(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SeanPostProcessLayer)o).onPostRender = (Action<SeanPostProcessLayer>)ToLua.CheckDelegate<Action<SeanPostProcessLayer>>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index onPostRender on a nil value"); }
    }
}
