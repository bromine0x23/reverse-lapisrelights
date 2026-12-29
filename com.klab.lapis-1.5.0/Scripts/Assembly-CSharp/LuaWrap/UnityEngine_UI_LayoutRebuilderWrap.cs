// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21A53EC
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_LayoutRebuilderWrap
{
    // RVA: 0x21A501C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LayoutRebuilder), typeof(object), null);
        L.RegFunction("IsDestroyed", IsDestroyed);
        L.RegFunction("ForceRebuildLayoutImmediate", ForceRebuildLayoutImmediate);
        L.RegFunction("Rebuild", Rebuild);
        L.RegFunction("MarkLayoutForRebuild", MarkLayoutForRebuild);
        L.RegFunction("LayoutComplete", LayoutComplete);
        L.RegFunction("GraphicUpdateComplete", GraphicUpdateComplete);
        L.RegFunction("GetHashCode", GetHashCode);
        L.RegFunction("Equals", Equals);
        L.RegFunction("ToString", ToString);
        L.RegFunction("New", _CreateUnityEngine_UI_LayoutRebuilder);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("transform", get_transform, null);
        L.EndClass();
    }

    // RVA: 0x21A3C54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_UI_LayoutRebuilder(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.UI.LayoutRebuilder.New");
            ToLua.PushObject(L, new LayoutRebuilder());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A3E0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsDestroyed(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutRebuilder obj = (LayoutRebuilder)ToLua.CheckObject<LayoutRebuilder>(L, 1);
            bool ret = obj.IsDestroyed();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A3FD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceRebuildLayoutImmediate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            LayoutRebuilder.ForceRebuildLayoutImmediate(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A41A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LayoutRebuilder obj = (LayoutRebuilder)ToLua.CheckObject<LayoutRebuilder>(L, 1);
            CanvasUpdate arg0 = (CanvasUpdate)ToLua.CheckObject(L, 2, typeof(CanvasUpdate));
            obj.Rebuild(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A43C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MarkLayoutForRebuild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RectTransform arg0 = (RectTransform)ToLua.CheckObject(L, 1, typeof(RectTransform));
            LayoutRebuilder.MarkLayoutForRebuild(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A4594
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LayoutComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutRebuilder obj = (LayoutRebuilder)ToLua.CheckObject<LayoutRebuilder>(L, 1);
            obj.LayoutComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A471C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GraphicUpdateComplete(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutRebuilder obj = (LayoutRebuilder)ToLua.CheckObject<LayoutRebuilder>(L, 1);
            obj.GraphicUpdateComplete();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A48A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetHashCode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutRebuilder obj = (LayoutRebuilder)ToLua.CheckObject<LayoutRebuilder>(L, 1);
            int ret = obj.GetHashCode();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A4A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Equals(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LayoutRebuilder obj = (LayoutRebuilder)ToLua.CheckObject<LayoutRebuilder>(L, 1);
            object arg0 = ToLua.ToVarObject(L, 2);
            bool ret = obj.Equals(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A4C8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ToString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutRebuilder obj = (LayoutRebuilder)ToLua.CheckObject<LayoutRebuilder>(L, 1);
            string ret = obj.ToString();
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21A4E7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_transform(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Transform ret = ((LayoutRebuilder)o).transform;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index transform on a nil value"); }
    }

}
