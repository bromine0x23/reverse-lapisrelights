// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x175C178
using System;
using LuaInterface;
using UnityEngine;

public class ImageDownloaderWrap
{
    // RVA: 0x175BF84
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ImageDownloader), typeof(MonoBehaviour), null);
        L.RegFunction("Download", Download);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("imageURL", get_imageURL, set_imageURL);
        L.EndClass();
    }

    // RVA: 0x175B818
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Download(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ImageDownloader obj = (ImageDownloader)ToLua.CheckObject<ImageDownloader>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            obj.Download(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x175B9D8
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

    // RVA: 0x175BC1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_imageURL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((ImageDownloader)o).imageURL;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index imageURL on a nil value"); }
    }

    // RVA: 0x175BDE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_imageURL(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ImageDownloader)o).imageURL = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index imageURL on a nil value"); }
    }
}
