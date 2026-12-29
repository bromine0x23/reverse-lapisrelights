// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UITypewriterWrap / UIRayIgnoreWrap
//  来源：dump_model.json + IDA ARM64
//        UITypewriterWrap: 0x189B380 / 0x189AE38 / 0x189B13C
//        UIRayIgnoreWrap:  0x1735544 / 0x17350B4 / 0x1735300
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class UITypewriterWrap
{
    // RVA: 0x189B380
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UITypewriter), typeof(MonoBehaviour), null);
        L.RegFunction("Play", Play);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x189AE38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);

            if (count == 2)
            {
                UITypewriter arg0 = (UITypewriter)ToLua.CheckObject<UITypewriter>(L, 1);
                string arg1 = ToLua.CheckString(L, 2);
                arg0.Play(arg1, 10f);
                return 0;
            }

            if (count == 3)
            {
                UITypewriter arg0 = (UITypewriter)ToLua.CheckObject<UITypewriter>(L, 1);
                string arg1 = ToLua.CheckString(L, 2);
                float arg2 = (float)LuaDLL.luaL_checknumber(L, 3);
                arg0.Play(arg1, arg2);
                return 0;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: UITypewriter.Play");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x189B13C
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x189B50C
    public UITypewriterWrap() { }
}

public class UIRayIgnoreWrap
{
    // RVA: 0x1735544
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIRayIgnore), typeof(MonoBehaviour), null);
        L.RegFunction("IsRaycastLocationValid", IsRaycastLocationValid);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x17350B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsRaycastLocationValid(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            UIRayIgnore arg0 = (UIRayIgnore)ToLua.CheckObject<UIRayIgnore>(L, 1);
            Vector2 arg1 = ToLua.ToVector2(L, 2);
            Camera arg2 = (Camera)ToLua.CheckObject(L, 3, typeof(Camera));
            LuaDLL.lua_pushboolean(L, arg0.IsRaycastLocationValid(arg1, arg2));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1735300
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x17356D0
    public UIRayIgnoreWrap() { }
}
