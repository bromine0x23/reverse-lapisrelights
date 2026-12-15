// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  ClustersLayoutWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class ClustersLayoutWrap
{
    // RVA: 0x20FD2D8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ClustersLayout), typeof(MonoBehaviour), null);
        L.RegFunction("SummaryInstanceCount", SummaryInstanceCount);
        L.RegFunction("Init", Init);
        L.RegFunction("Apply", Apply);
        L.RegFunction("UpdateCacheState", UpdateCacheState);
        L.RegFunction("ApplyMaterialProperty", ApplyMaterialProperty);
        L.RegFunction("PostRender", PostRender);
        L.RegFunction("GetVisible", GetVisible);
        L.RegFunction("Dispose", Dispose);
        L.RegFunction("ResetObjectTransform", ResetObjectTransform);
        L.RegFunction("ApplyOverrideTransform", ApplyOverrideTransform);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Changed", get_Changed, set_Changed);
        L.RegVar("InstanceCount", get_InstanceCount, set_InstanceCount);
        L.RegVar("renderCache", get_renderCache, set_renderCache);
        L.RegVar("Templete", get_Templete, null);
        L.RegVar("OverrideObjects", get_OverrideObjects, null);
        L.EndClass();
    }

    // RVA: 0x20FAED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SummaryInstanceCount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            int ret = obj.SummaryInstanceCount();
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FB0C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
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

    // RVA: 0x20FB2F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Apply(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            obj.Apply();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FB4A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpdateCacheState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            obj.UpdateCacheState();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FB658
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyMaterialProperty(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            int MatIndex = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.ApplyMaterialProperty(MatIndex);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FB85C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PostRender(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            obj.PostRender();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FBA10
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetVisible(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            Matrix4x4[] ret = obj.GetVisible();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FBBDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FBD94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetObjectTransform(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            obj.ResetObjectTransform();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FBF4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyOverrideTransform(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ClustersLayout obj =
                (ClustersLayout)ToLua.CheckObject<ClustersLayout>(L, 1);
            int index = (int)LuaDLL.luaL_checknumber(L, 2);
            IClusterObject overrideObject =
                (IClusterObject)ToLua.CheckObject<IClusterObject>(L, 3);
            Transform root = (Transform)ToLua.CheckObject<Transform>(L, 4);
            obj.ApplyOverrideTransform(index, overrideObject, root);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20FC228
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

    // RVA: 0x20FC46C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Changed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ClustersLayout)o).Changed);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Changed on a nil value");
        }
    }

    // RVA: 0x20FC634
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InstanceCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ClustersLayout)o).InstanceCount);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index InstanceCount on a nil value");
        }
    }

    // RVA: 0x20FC7F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_renderCache(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ClustersLayout)o).renderCache);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index renderCache on a nil value");
        }
    }

    // RVA: 0x20FC998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Templete(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ClustersLayout)o).Templete);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Templete on a nil value");
        }
    }

    // RVA: 0x20FCB78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_OverrideObjects(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ClustersLayout)o).OverrideObjects);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index OverrideObjects on a nil value");
        }
    }

    // RVA: 0x20FCD58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Changed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ClustersLayout)o).Changed = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Changed on a nil value");
        }
    }

    // RVA: 0x20FCF24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_InstanceCount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ClustersLayout)o).InstanceCount =
                (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index InstanceCount on a nil value");
        }
    }

    // RVA: 0x20FD0F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_renderCache(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ClustersLayout)o).renderCache =
                (ClustersCache)ToLua.CheckObject<ClustersCache>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index renderCache on a nil value");
        }
    }

    // RVA: 0x20FD864
    public ClustersLayoutWrap()
    {
    }
}
