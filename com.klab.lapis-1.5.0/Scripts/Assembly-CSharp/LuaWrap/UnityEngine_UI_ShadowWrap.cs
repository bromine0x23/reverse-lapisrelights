// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x21BAD40
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_ShadowWrap
{
    // RVA: 0x21BAA7C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Shadow), typeof(BaseMeshEffect), null);
        L.RegFunction("ModifyMesh", ModifyMesh);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("effectColor", get_effectColor, set_effectColor);
        L.RegVar("effectDistance", get_effectDistance, set_effectDistance);
        L.RegVar("useGraphicAlpha", get_useGraphicAlpha, set_useGraphicAlpha);
        L.EndClass();
    }

    // RVA: 0x21B99E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ModifyMesh(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<VertexHelper>(L, 2))
                {
                    Shadow obj = (Shadow)ToLua.CheckObject<Shadow>(L, 1);
                    VertexHelper arg0 = (VertexHelper)ToLua.ToObject(L, 2);
                    obj.ModifyMesh(arg0);
                    return 0;
                }
                else if (TypeChecker.CheckTypes<Mesh>(L, 2))
                {
                    Shadow obj = (Shadow)ToLua.CheckObject<Shadow>(L, 1);
                    Mesh arg0 = (Mesh)ToLua.ToObject(L, 2);
                    obj.ModifyMesh(arg0);
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.UI.Shadow.ModifyMesh");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x21B9E00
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

    // RVA: 0x21BA044
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectColor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Color ret = ((Shadow)o).effectColor;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectColor on a nil value"); }
    }

    // RVA: 0x21BA1E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_effectDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2 ret = ((Shadow)o).effectDistance;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectDistance on a nil value"); }
    }

    // RVA: 0x21BA388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useGraphicAlpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Shadow)o).useGraphicAlpha;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useGraphicAlpha on a nil value"); }
    }

    // RVA: 0x21BA550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectColor(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Shadow)o).effectColor = ToLua.ToColor(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectColor on a nil value"); }
    }

    // RVA: 0x21BA6FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_effectDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Shadow)o).effectDistance = ToLua.ToVector2(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index effectDistance on a nil value"); }
    }

    // RVA: 0x21BA8A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useGraphicAlpha(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Shadow)o).useGraphicAlpha = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useGraphicAlpha on a nil value"); }
    }

}
