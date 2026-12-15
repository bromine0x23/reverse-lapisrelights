// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LayoutGroupWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;

public class LayoutGroupWrap
{
    // RVA: 0x13352B4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(LayoutGroup), typeof(ClustersLayout), null);
        L.RegFunction("UpdateCacheState", UpdateCacheState);
        L.RegFunction("SummaryInstanceCount", SummaryInstanceCount);
        L.RegFunction("Init", Init);
        L.RegFunction("Apply", Apply);
        L.RegFunction("GetVisible", GetVisible);
        L.RegFunction("PostRender", PostRender);
        L.RegFunction("ApplyMaterialProperty", ApplyMaterialProperty);
        L.RegFunction("Dispose", Dispose);
        L.RegFunction("ResetObjectTransform", ResetObjectTransform);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("render", get_render, set_render);
        L.RegVar("Layouts", get_Layouts, set_Layouts);
        L.RegVar("Templete", get_Templete, null);
        L.RegVar("OverrideObjects", get_OverrideObjects, null);
        L.EndClass();
    }

    // RVA: 0x13334E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateCacheState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            obj.UpdateCacheState();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1333698
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SummaryInstanceCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            int ret = obj.SummaryInstanceCount();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1333888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            ClustersCache renderCache =
                (ClustersCache)ToLua.CheckObject<ClustersCache>(L, 2);
            obj.Init(renderCache);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1333AB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Apply(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            obj.Apply();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1333C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetVisible(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            Matrix4x4[] ret = obj.GetVisible();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1333E34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PostRender(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            obj.PostRender();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1333FE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyMaterialProperty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            int MatIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.ApplyMaterialProperty(MatIndex);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x13341EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x13343A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetObjectTransform(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LayoutGroup obj =
                (LayoutGroup)ToLua.CheckObject<LayoutGroup>(L, 1);
            obj.ResetObjectTransform();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x133455C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 =
                (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 =
                (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x13347A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_render(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((LayoutGroup)o).render);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index render on a nil value");
        }
    }

    // RVA: 0x1334940
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Layouts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed<List<ClustersLayout>>(L, ((LayoutGroup)o).Layouts);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Layouts on a nil value");
        }
    }

    // RVA: 0x1334AE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Templete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((LayoutGroup)o).Templete);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Templete on a nil value");
        }
    }

    // RVA: 0x1334CC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OverrideObjects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((LayoutGroup)o).OverrideObjects);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OverrideObjects on a nil value");
        }
    }

    // RVA: 0x1334EA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_render(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((LayoutGroup)o).render =
                (ClustersRender)ToLua.CheckObject<ClustersRender>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index render on a nil value");
        }
    }

    // RVA: 0x1335090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Layouts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((LayoutGroup)o).Layouts =
                (List<ClustersLayout>)ToLua.CheckObject(
                    L, 2, typeof(List<ClustersLayout>));
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Layouts on a nil value");
        }
    }

    // RVA: 0x1335798
    public LayoutGroupWrap()
    {
    }
}
