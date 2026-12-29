// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkDurationCallbackInfoWrap（Wwise AkDurationCallbackInfo 的 ToLua 绑定）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（ToLua 生成模式）
// =============================================================================

using System;
using LuaInterface;

public class AkDurationCallbackInfoWrap
{
    // RVA: 0x1FD3E94
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AkDurationCallbackInfo), typeof(AkEventCallbackInfo), null);   // 0x1FD3F38
        L.RegFunction("Dispose", Dispose);                                           // 0x1FD3F80
        L.RegFunction("New", _CreateAkDurationCallbackInfo);                          // 0x1FD3FC0
        L.RegFunction("__tostring", ToLua.op_ToString);                              // 0x1FD4000
        L.RegVar("fDuration", get_fDuration, null);                                  // 0x1FD4044
        L.RegVar("fEstimatedDuration", get_fEstimatedDuration, null);                // 0x1FD4088
        L.RegVar("audioNodeID", get_audioNodeID, null);                              // 0x1FD40CC
        L.RegVar("mediaID", get_mediaID, null);                                      // 0x1FD4110
        L.RegVar("bStreaming", get_bStreaming, null);                                // 0x1FD4154
        L.EndClass();                                                                // 0x1FD416C
    }

    // RVA: 0x1FD3204
    private static int _CreateAkDurationCallbackInfo(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: AkDurationCallbackInfo.New");
            }

            AkDurationCallbackInfo obj = new AkDurationCallbackInfo();   // 0x1FD32B0
            ToLua.PushObject(L, obj);                                    // 0x1FD32E0
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD33B8
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AkDurationCallbackInfo obj = (AkDurationCallbackInfo)ToLua.CheckObject<AkDurationCallbackInfo>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD356C
    private static int get_fDuration(IntPtr L)
    {
        try
        {
            AkDurationCallbackInfo obj = (AkDurationCallbackInfo)ToLua.ToObject(L, 1);   // 0x1FD35D0
            float ret = obj.fDuration;                                                 // 0x1FD3614
            LuaDLL.lua_pushnumber(L, ret);                                             // 0x1FD3648
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD3748
    private static int get_fEstimatedDuration(IntPtr L)
    {
        try
        {
            AkDurationCallbackInfo obj = (AkDurationCallbackInfo)ToLua.ToObject(L, 1);
            float ret = obj.fEstimatedDuration;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD3924
    private static int get_audioNodeID(IntPtr L)
    {
        try
        {
            AkDurationCallbackInfo obj = (AkDurationCallbackInfo)ToLua.ToObject(L, 1);   // 0x1FD3988
            uint ret = obj.audioNodeID;                                                // 0x1FD39CC
            LuaDLL.lua_pushnumber(L, ret);                                             // 0x1FD3A00
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD3AF4
    private static int get_mediaID(IntPtr L)
    {
        try
        {
            AkDurationCallbackInfo obj = (AkDurationCallbackInfo)ToLua.ToObject(L, 1);
            uint ret = obj.mediaID;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD3CC4
    private static int get_bStreaming(IntPtr L)
    {
        try
        {
            AkDurationCallbackInfo obj = (AkDurationCallbackInfo)ToLua.ToObject(L, 1);
            bool ret = obj.bStreaming;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD4174
    public AkDurationCallbackInfoWrap()
    {
    }
}
