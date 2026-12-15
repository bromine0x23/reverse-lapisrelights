// Assembly-CSharp 1.5.0 — IDA ARM64 复原
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using Oz.GameFramework.Runtime.Resource;

public class Oz_GameFramework_Runtime_Resource_ResourceManagerWrap
{
    // RVA: 0x20A4878
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ResourceManager), null, null);
        L.RegFunction("GetLRUCapacity", GetLRUCapacity);
        L.RegFunction("SetLRUCacher", SetLRUCacher);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("SetMaxCoroutine", SetMaxCoroutine);
        L.RegFunction("LoadSync", LoadSync);
        L.RegFunction("Begin", Begin);
        L.RegFunction("End", End);
        L.RegFunction("Cancel", Cancel);
        L.RegFunction("Request", Request);
        L.RegFunction("GetAssetBundleLoader", GetAssetBundleLoader);
        L.RegFunction("Unload", Unload);
        L.RegFunction("UnloadAll", UnloadAll);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("USE_LRU", get_USE_LRU, set_USE_LRU);
        L.EndClass();
    }

    // RVA: 0x20A2D4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetLRUCapacity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            LuaDLL.lua_pushinteger(L, ResourceManager.GetLRUCapacity());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A2F1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLRUCacher(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            int isEnable = (int)LuaDLL.luaL_checknumber(L, 1);
            int capacity = (int)LuaDLL.luaL_checknumber(L, 2);
            ResourceManager.SetLRUCacher(isEnable, capacity);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A30D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            IAssetBundleManifest manifest = (IAssetBundleManifest)ToLua.CheckObject<IAssetBundleManifest>(L, 1);
            ResourceManager.Initialize(manifest);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A3270
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaxCoroutine(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            uint max = (uint)LuaDLL.luaL_checknumber(L, 1);
            ResourceManager.SetMaxCoroutine(max);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A3414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadSync(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string path = ToLua.CheckString(L, 1);
            Type type = ToLua.CheckMonoType(L, 2);
            AssetRef assetRef = ResourceManager.LoadSync(path, type);
            ToLua.PushObject(L, assetRef);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A35B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Begin(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                UnityAction<int> onGroupComplete = (UnityAction<int>)ToLua.CheckDelegate<UnityAction<int>>(L, 1);
                LuaDLL.lua_pushinteger(L, ResourceManager.Begin(onGroupComplete, null));
                return 1;
            }
            if (count == 2)
            {
                UnityAction<int> onGroupComplete = (UnityAction<int>)ToLua.CheckDelegate<UnityAction<int>>(L, 1);
                UnityAction<int, float> onProgress = (UnityAction<int, float>)ToLua.CheckDelegate<UnityAction<int, float>>(L, 2);
                LuaDLL.lua_pushinteger(L, ResourceManager.Begin(onGroupComplete, onProgress));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.GameFramework.Runtime.Resource.ResourceManager.Begin");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A3900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int End(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ResourceManager.End();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A3A4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Cancel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            int groupHandle = (int)LuaDLL.luaL_checknumber(L, 1);
            ResourceManager.Cancel(groupHandle);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A3BE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Request(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            string path = ToLua.CheckString(L, 1);
            Type type = ToLua.CheckMonoType(L, 2);
            UnityAction<int, int, AssetRef> onComplete =
                (UnityAction<int, int, AssetRef>)ToLua.CheckDelegate<UnityAction<int, int, AssetRef>>(L, 3);
            LuaDLL.lua_pushinteger(L, ResourceManager.Request(path, type, onComplete));
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A3DF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAssetBundleLoader(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ToLua.PushObject(L, ResourceManager.GetAssetBundleLoader());
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A3F90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Unload(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AssetRef asset = (AssetRef)ToLua.CheckObject<AssetRef>(L, 1);
            ResourceManager.Unload(asset);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A4140
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnloadAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 0)
            {
                ResourceManager.UnloadAll(false);
                return 0;
            }
            if (count == 1)
            {
                bool forceUnload = LuaDLL.luaL_checkboolean(L, 1);
                ResourceManager.UnloadAll(forceUnload);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.GameFramework.Runtime.Resource.ResourceManager.UnloadAll");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A4344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)left == (UnityEngine.Object)right);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A4588
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_USE_LRU(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, ResourceManager.USE_LRU);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A4720
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_USE_LRU(IntPtr L)
    {
        try
        {
            bool value = LuaDLL.luaL_checkboolean(L, 2);
            ResourceManager.USE_LRU = value;
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20A4D10
    public Oz_GameFramework_Runtime_Resource_ResourceManagerWrap()
    {
    }
}
