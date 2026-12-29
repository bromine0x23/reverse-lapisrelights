using System;
using LuaInterface;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityEngine_AssetBundleWrap
{
    // RVA: 0x14117D4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AssetBundle), typeof(Object), null);
        L.RegFunction("UnloadAllAssetBundles", UnloadAllAssetBundles);
        L.RegFunction("GetAllLoadedAssetBundles", GetAllLoadedAssetBundles);
        L.RegFunction("LoadFromFileAsync", LoadFromFileAsync);
        L.RegFunction("LoadFromFile", LoadFromFile);
        L.RegFunction("LoadFromMemoryAsync", LoadFromMemoryAsync);
        L.RegFunction("LoadFromMemory", LoadFromMemory);
        L.RegFunction("LoadFromStreamAsync", LoadFromStreamAsync);
        L.RegFunction("LoadFromStream", LoadFromStream);
        L.RegFunction("SetAssetBundleDecryptKey", SetAssetBundleDecryptKey);
        L.RegFunction("Contains", Contains);
        L.RegFunction("LoadAsset", LoadAsset);
        L.RegFunction("LoadAssetAsync", LoadAssetAsync);
        L.RegFunction("LoadAssetWithSubAssets", LoadAssetWithSubAssets);
        L.RegFunction("LoadAssetWithSubAssetsAsync", LoadAssetWithSubAssetsAsync);
        L.RegFunction("LoadAllAssets", LoadAllAssets);
        L.RegFunction("LoadAllAssetsAsync", LoadAllAssetsAsync);
        L.RegFunction("Unload", Unload);
        L.RegFunction("GetAllAssetNames", GetAllAssetNames);
        L.RegFunction("GetAllScenePaths", GetAllScenePaths);
        L.RegFunction("RecompressAssetBundleAsync", RecompressAssetBundleAsync);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("isStreamedSceneAssetBundle", get_isStreamedSceneAssetBundle, null);
        L.EndClass();
    }

    // RVA: 0x140DDE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnloadAllAssetBundles(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AssetBundle.UnloadAllAssetBundles(LuaDLL.luaL_checkboolean(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140DF48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAllLoadedAssetBundles(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ToLua.PushObject(L, AssetBundle.GetAllLoadedAssetBundles());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140E08C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadFromFileAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromFileAsync(ToLua.CheckString(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2), LuaDLL.tolua_checkuint64(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromFileAsync(ToLua.CheckString(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromFileAsync(ToLua.CheckString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadFromFileAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140E3CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadFromFile(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.Push(L, AssetBundle.LoadFromFile(ToLua.CheckString(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2), LuaDLL.tolua_checkuint64(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.Push(L, AssetBundle.LoadFromFile(ToLua.CheckString(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.Push(L, AssetBundle.LoadFromFile(ToLua.CheckString(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadFromFile");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140E70C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadFromMemoryAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromMemoryAsync(ToLua.CheckByteBuffer(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromMemoryAsync(ToLua.CheckByteBuffer(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadFromMemoryAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140E978
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadFromMemory(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ToLua.Push(L, AssetBundle.LoadFromMemory(ToLua.CheckByteBuffer(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.Push(L, AssetBundle.LoadFromMemory(ToLua.CheckByteBuffer(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadFromMemory");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140EBE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadFromStreamAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromStreamAsync((System.IO.Stream)ToLua.CheckObject<System.IO.Stream>(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2), (uint)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromStreamAsync((System.IO.Stream)ToLua.CheckObject<System.IO.Stream>(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.PushObject(L, AssetBundle.LoadFromStreamAsync((System.IO.Stream)ToLua.CheckObject<System.IO.Stream>(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadFromStreamAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140EFF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadFromStream(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.Push(L, AssetBundle.LoadFromStream((System.IO.Stream)ToLua.CheckObject<System.IO.Stream>(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2), (uint)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.Push(L, AssetBundle.LoadFromStream((System.IO.Stream)ToLua.CheckObject<System.IO.Stream>(L, 1), (uint)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ToLua.Push(L, AssetBundle.LoadFromStream((System.IO.Stream)ToLua.CheckObject<System.IO.Stream>(L, 1)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadFromStream");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140F404
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAssetBundleDecryptKey(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AssetBundle.SetAssetBundleDecryptKey(ToLua.CheckString(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140F544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Contains(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
            LuaDLL.lua_pushboolean(L, bundle.Contains(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140F734
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAsset(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.Push(L, bundle.LoadAsset(ToLua.CheckString(L, 2), ToLua.CheckMonoType(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.Push(L, bundle.LoadAsset(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadAsset");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140FA50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAssetAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.PushObject(L, bundle.LoadAssetAsync(ToLua.CheckString(L, 2), ToLua.CheckMonoType(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.PushObject(L, bundle.LoadAssetAsync(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadAssetAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x140FD6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAssetWithSubAssets(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.Push(L, bundle.LoadAssetWithSubAssets(ToLua.CheckString(L, 2), ToLua.CheckMonoType(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.Push(L, bundle.LoadAssetWithSubAssets(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadAssetWithSubAssets");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1410088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAssetWithSubAssetsAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.PushObject(L, bundle.LoadAssetWithSubAssetsAsync(ToLua.CheckString(L, 2), ToLua.CheckMonoType(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.PushObject(L, bundle.LoadAssetWithSubAssetsAsync(ToLua.CheckString(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadAssetWithSubAssetsAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14103A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAllAssets(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.Push(L, bundle.LoadAllAssets(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.Push(L, bundle.LoadAllAssets());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadAllAssets");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1410684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadAllAssetsAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.PushObject(L, bundle.LoadAllAssetsAsync(ToLua.CheckMonoType(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
                ToLua.PushObject(L, bundle.LoadAllAssetsAsync());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.LoadAllAssetsAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1410964
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Unload(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
            bundle.Unload(LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1410B38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAllAssetNames(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
            ToLua.Push(L, bundle.GetAllAssetNames());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1410CD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetAllScenePaths(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            var bundle = (AssetBundle)ToLua.CheckObject<AssetBundle>(L, 1);
            ToLua.Push(L, bundle.GetAllScenePaths());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1410E78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RecompressAssetBundleAsync(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                ToLua.PushObject(L, AssetBundle.RecompressAssetBundleAsync(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), StackTraits<BuildCompression>.Check(L, 3), (uint)LuaDLL.luaL_checknumber(L, 4), (UnityEngine.ThreadPriority)ToLua.CheckObject(L, 5, typeof(UnityEngine.ThreadPriority))));
                return 1;
            }
            if (count == 4)
            {
                ToLua.PushObject(L, AssetBundle.RecompressAssetBundleAsync(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), StackTraits<BuildCompression>.Check(L, 3), (uint)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                ToLua.PushObject(L, AssetBundle.RecompressAssetBundleAsync(ToLua.CheckString(L, 1), ToLua.CheckString(L, 2), StackTraits<BuildCompression>.Check(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.AssetBundle.RecompressAssetBundleAsync");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x14113BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Object a = (Object)ToLua.ToObject(L, 1);
            Object b = (Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, a == b);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1411600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isStreamedSceneAssetBundle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((AssetBundle)o).isStreamedSceneAssetBundle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isStreamedSceneAssetBundle on a nil value"); }
    }

    // RVA: 0x1411E64
    public UnityEngine_AssetBundleWrap() { }
}
