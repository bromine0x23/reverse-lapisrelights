// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1753110
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class EyeDirectionWrap
{
    // RVA: 0x1752CF0
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(EyeDirection), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("ResetTarget", ResetTarget);
        L.RegFunction("SetTarget", SetTarget);
        L.RegFunction("SetHighlightTarget", SetHighlightTarget);
        L.RegFunction("SetHighlight", SetHighlight);
        L.RegFunction("SetEyeScale", SetEyeScale);
        L.RegFunction("Init", Init);
        L.RegFunction("CustomLateUpdate", CustomLateUpdate);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("MaterialPropertyBlock", get_MaterialPropertyBlock, null);
        L.RegVar("IsLooking", get_IsLooking, set_IsLooking);
        L.RegVar("TargetObject", get_TargetObject, set_TargetObject);
        L.EndClass();
    }

    // RVA: 0x17513E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EyeDirection obj = (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 1);
            bool arg0 = LuaDLL.luaL_checkboolean(L, 2);
            obj.ResetTarget(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17515B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EyeDirection obj = (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 1);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.SetTarget(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17517CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetHighlightTarget(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EyeDirection obj = (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 1);
            GameObject arg0 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            obj.SetHighlightTarget(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17519D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetHighlight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EyeDirection obj = (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetHighlight(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1751BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEyeScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            EyeDirection obj = (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetEyeScale(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1751D74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            EyeDirection obj = (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 1);
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 2);
            AvatarSystem arg1 = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 3);
            EyeSettings arg2 = (EyeSettings)ToLua.CheckObject<EyeSettings>(L, 4);
            obj.Init(arg0, arg1, arg2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1752030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CustomLateUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            EyeDirection obj = (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 1);
            obj.CustomLateUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17521B4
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

    // RVA: 0x17523F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaterialPropertyBlock(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((EyeDirection)o).MaterialPropertyBlock);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MaterialPropertyBlock on a nil value"); }
    }

    // RVA: 0x17525AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLooking(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((EyeDirection)o).IsLooking);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLooking on a nil value"); }
    }

    // RVA: 0x1752774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TargetObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((EyeDirection)o).TargetObject);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TargetObject on a nil value"); }
    }

    // RVA: 0x175291C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsLooking(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EyeDirection)o).IsLooking = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLooking on a nil value"); }
    }

    // RVA: 0x1752AE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_TargetObject(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((EyeDirection)o).TargetObject = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index TargetObject on a nil value"); }
    }
}
