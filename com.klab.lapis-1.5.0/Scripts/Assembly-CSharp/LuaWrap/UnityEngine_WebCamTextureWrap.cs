// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24DE738
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_WebCamTextureWrap
{
    // RVA: 0x24DE08C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(WebCamTexture), typeof(Texture), null);
        L.RegFunction("Play", Play);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Stop", Stop);
        L.RegFunction("GetPixel", GetPixel);
        L.RegFunction("GetPixels", GetPixels);
        L.RegFunction("GetPixels32", GetPixels32);
        L.RegFunction("New", _CreateUnityEngine_WebCamTexture);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("autoFocusPoint", get_autoFocusPoint, set_autoFocusPoint);
        L.RegVar("isDepth", get_isDepth, null);
        L.RegVar("isPlaying", get_isPlaying, null);
        L.RegVar("deviceName", get_deviceName, set_deviceName);
        L.RegVar("requestedFPS", get_requestedFPS, set_requestedFPS);
        L.RegVar("requestedWidth", get_requestedWidth, set_requestedWidth);
        L.RegVar("requestedHeight", get_requestedHeight, set_requestedHeight);
        L.RegVar("devices", get_devices, null);
        L.RegVar("videoRotationAngle", get_videoRotationAngle, null);
        L.RegVar("videoVerticallyMirrored", get_videoVerticallyMirrored, null);
        L.RegVar("didUpdateThisFrame", get_didUpdateThisFrame, null);
        L.EndClass();
    }

    // RVA: 0x24DAF60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_WebCamTexture(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 4)
            {
                string arg0 = ToLua.CheckString(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 3);
                int arg3 = (int)LuaDLL.luaL_checknumber(L, 4);
                WebCamTexture obj = new WebCamTexture(arg0, arg1, arg2, arg3);
                ToLua.PushSealed(L, obj);
                return 1;
            }
            else if (top == 3)
            {
                if (TypeChecker.CheckTypes<int, int, int>(L, 1))
                {
                    int arg0 = (int)LuaDLL.lua_tonumber(L, 1);
                    int arg1 = (int)LuaDLL.lua_tonumber(L, 2);
                    int arg2 = (int)LuaDLL.lua_tonumber(L, 3);
                    WebCamTexture obj = new WebCamTexture(arg0, arg1, arg2);
                    ToLua.PushSealed(L, obj);
                    return 1;
                }
                else if (TypeChecker.CheckTypes<string, int, int>(L, 1))
                {
                    string arg0 = ToLua.ToString(L, 1);
                    int arg1 = (int)LuaDLL.lua_tonumber(L, 2);
                    int arg2 = (int)LuaDLL.lua_tonumber(L, 3);
                    WebCamTexture obj = new WebCamTexture(arg0, arg1, arg2);
                    ToLua.PushSealed(L, obj);
                    return 1;
                }
                else
                    return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.WebCamTexture.New");
            }
            else if (top == 2)
            {
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 1);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 2);
                WebCamTexture obj = new WebCamTexture(arg0, arg1);
                ToLua.PushSealed(L, obj);
                return 1;
            }
            else if (top == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                WebCamTexture obj = new WebCamTexture(arg0);
                ToLua.PushSealed(L, obj);
                return 1;
            }
            else if (top == 0)
            {
                WebCamTexture obj = new WebCamTexture();
                ToLua.PushSealed(L, obj);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.WebCamTexture.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DB594
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
            obj.Play();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DB73C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
            obj.Pause();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DB8E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
            obj.Stop();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DBA8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixel(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
            Color ret = obj.GetPixel(arg0, arg1);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DBCBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixels(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 1)
            {
                WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
                Color[] ret = obj.GetPixels();
                ToLua.Push(L, ret);
                return 1;
            }
            else if (top == 5)
            {
                WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
                int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 4);
                int arg3 = (int)LuaDLL.luaL_checknumber(L, 5);
                Color[] ret = obj.GetPixels(arg0, arg1, arg2, arg3);
                ToLua.Push(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.WebCamTexture.GetPixels");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DC060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPixels32(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
                Color32[] arg0 = ToLua.CheckStructArray<Color32>(L, 2);
                Color32[] ret = obj.GetPixels32(arg0);
                ToLua.Push(L, ret);
                return 1;
            }
            else if (top == 1)
            {
                WebCamTexture obj = (WebCamTexture)ToLua.CheckObject(L, 1, typeof(WebCamTexture));
                Color32[] ret = obj.GetPixels32();
                ToLua.Push(L, ret);
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.WebCamTexture.GetPixels32");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DC388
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

    // RVA: 0x24DC5CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoFocusPoint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector2? ret = ((WebCamTexture)o).autoFocusPoint;
            ToLua.PusNullable<Vector2>(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index autoFocusPoint on a nil value"); }
    }

    // RVA: 0x24DD824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoFocusPoint(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebCamTexture)o).autoFocusPoint = ToLua.CheckNullable<Vector2>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index autoFocusPoint on a nil value"); }
    }

    // RVA: 0x24DC770
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isDepth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((WebCamTexture)o).isDepth;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isDepth on a nil value"); }
    }

    // RVA: 0x24DC928
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPlaying(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((WebCamTexture)o).isPlaying;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isPlaying on a nil value"); }
    }

    // RVA: 0x24DCAE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_deviceName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((WebCamTexture)o).deviceName;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index deviceName on a nil value"); }
    }

    // RVA: 0x24DD9CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_deviceName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebCamTexture)o).deviceName = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index deviceName on a nil value"); }
    }

    // RVA: 0x24DCC98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_requestedFPS(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((WebCamTexture)o).requestedFPS;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index requestedFPS on a nil value"); }
    }

    // RVA: 0x24DDB64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_requestedFPS(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebCamTexture)o).requestedFPS = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index requestedFPS on a nil value"); }
    }

    // RVA: 0x24DCE5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_requestedWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((WebCamTexture)o).requestedWidth;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index requestedWidth on a nil value"); }
    }

    // RVA: 0x24DDD1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_requestedWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebCamTexture)o).requestedWidth = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index requestedWidth on a nil value"); }
    }

    // RVA: 0x24DD014
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_requestedHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((WebCamTexture)o).requestedHeight;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index requestedHeight on a nil value"); }
    }

    // RVA: 0x24DDED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_requestedHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((WebCamTexture)o).requestedHeight = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index requestedHeight on a nil value"); }
    }

    // RVA: 0x24DD1CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_devices(IntPtr L)
    {
        try
        {
            WebCamDevice[] ret = WebCamTexture.devices;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DD2FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_videoRotationAngle(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((WebCamTexture)o).videoRotationAngle;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index videoRotationAngle on a nil value"); }
    }

    // RVA: 0x24DD4B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_videoVerticallyMirrored(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((WebCamTexture)o).videoVerticallyMirrored;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index videoVerticallyMirrored on a nil value"); }
    }

    // RVA: 0x24DD66C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_didUpdateThisFrame(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((WebCamTexture)o).didUpdateThisFrame;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index didUpdateThisFrame on a nil value"); }
    }

}
