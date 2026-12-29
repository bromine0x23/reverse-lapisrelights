// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x20986B4
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_ExpressionSystemWrap
{
    // RVA: 0x2098108
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ExpressionSystem), typeof(object), null);
        L.RegFunction("New", _CreateOz_ActorModule_ExpressionSystem);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("LateUpdate", LateUpdate);
        L.RegFunction("ResetVowelInfo", ResetVowelInfo);
        L.RegFunction("Play", Play);
        L.RegFunction("CrossFade", CrossFade);
        L.RegFunction("PlayEffect", PlayEffect);
        L.RegFunction("StopEffect", StopEffect);
        L.RegFunction("GazeAt", GazeAt);
        L.RegFunction("FocusAt", FocusAt);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("FacialSettings", get_FacialSettings, null);
        L.RegVar("EyeSetting", get_EyeSetting, null);
        L.RegVar("VowelSetting", get_VowelSetting, null);
        L.RegVar("ExpressionEffectSetting", get_ExpressionEffectSetting, null);
        L.RegVar("ExpressionAnimator", get_ExpressionAnimator, set_ExpressionAnimator);
        L.RegVar("ExpressionEffector", get_ExpressionEffector, set_ExpressionEffector);
        L.EndClass();
    }

    // RVA: 0x2095A5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateOz_ActorModule_ExpressionSystem(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 6)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: Oz.ActorModule.ExpressionSystem.New");
            SkeletonSystem arg0 = (SkeletonSystem)ToLua.CheckObject<SkeletonSystem>(L, 1);
            AvatarSystem arg1 = (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 2);
            FacialSettings arg2 = (FacialSettings)ToLua.CheckObject<FacialSettings>(L, 3);
            EyeSettings arg3 = (EyeSettings)ToLua.CheckObject<EyeSettings>(L, 4);
            VowelSetting arg4 = (VowelSetting)ToLua.CheckObject<VowelSetting>(L, 5);
            ExpressionEffectSettings arg5 = (ExpressionEffectSettings)ToLua.CheckObject<ExpressionEffectSettings>(L, 6);
            ToLua.PushObject(L, new ExpressionSystem(arg0, arg1, arg2, arg3, arg4, arg5));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2095E94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209601C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            obj.Destroy();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20961A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LateUpdate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            obj.LateUpdate();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209632C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetVowelInfo(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            obj.ResetVowelInfo();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20964B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                obj.Play(arg0);
                return 0;
            }
            else if (count == 3)
            {
                ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                obj.Play(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.ExpressionSystem.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20967F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFade(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                obj.CrossFade(arg0);
                return 0;
            }
            else if (count == 3)
            {
                ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                obj.CrossFade(arg0, arg1);
                return 0;
            }
            else if (count == 4)
            {
                ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                bool arg1 = LuaDLL.luaL_checkboolean(L, 3);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 4);
                obj.CrossFade(arg0, arg1, arg2);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.ExpressionSystem.CrossFade");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2096C44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayEffect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.PlayEffect(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2096DF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int StopEffect(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            obj.StopEffect();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2096F80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GazeAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
            obj.GazeAt(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x209717C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int FocusAt(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionSystem obj = (ExpressionSystem)ToLua.CheckObject<ExpressionSystem>(L, 1);
            Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
            obj.FocusAt(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2097378
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_FacialSettings(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ExpressionSystem)o).FacialSettings);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index FacialSettings on a nil value"); }
    }

    // RVA: 0x2097518
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EyeSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ExpressionSystem)o).EyeSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EyeSetting on a nil value"); }
    }

    // RVA: 0x20976B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VowelSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ExpressionSystem)o).VowelSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VowelSetting on a nil value"); }
    }

    // RVA: 0x2097858
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExpressionEffectSetting(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ExpressionSystem)o).ExpressionEffectSetting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionEffectSetting on a nil value"); }
    }

    // RVA: 0x20979F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExpressionAnimator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ExpressionSystem)o).ExpressionAnimator);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionAnimator on a nil value"); }
    }

    // RVA: 0x2097B98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExpressionEffector(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((ExpressionSystem)o).ExpressionEffector);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionEffector on a nil value"); }
    }

    // RVA: 0x2097D38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ExpressionAnimator(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ExpressionSystem)o).ExpressionAnimator = (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionAnimator on a nil value"); }
    }

    // RVA: 0x2097F20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_ExpressionEffector(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ExpressionSystem)o).ExpressionEffector = (ExpressionEffector)ToLua.CheckObject<ExpressionEffector>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionEffector on a nil value"); }
    }
}
