// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkEventCallbackInfoWrap（Wwise AkEventCallbackInfo 的 ToLua 绑定）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（ToLua 生成模式）
// =============================================================================

using System;
using LuaInterface;

public class AkEventCallbackInfoWrap
{
    // RVA: 0x1FD6508
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AkEventCallbackInfo), typeof(object), null);   // 0x1FD65AC
        L.RegFunction("Dispose", Dispose);                           // 0x1FD65F4
        L.RegFunction("New", _CreateAkEventCallbackInfo);            // 0x1FD6634
        L.RegFunction("__tostring", ToLua.op_ToString);              // 0x1FD6674
        L.RegVar("playingID", get_playingID, null);                  // 0x1FD66B8
        L.RegVar("eventID", get_eventID, null);                      // 0x1FD66FC
        L.EndClass();                                                // 0x1FD6714
    }

    // RVA: 0x1FD5E00
    private static int _CreateAkEventCallbackInfo(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: AkEventCallbackInfo.New");
            }

            AkEventCallbackInfo obj = new AkEventCallbackInfo();   // 0x1FD5EAC
            ToLua.PushObject(L, obj);                              // 0x1FD5EDC
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD5FB4
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AkEventCallbackInfo obj = (AkEventCallbackInfo)ToLua.CheckObject<AkEventCallbackInfo>(L, 1);
            obj.Dispose();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD6168
    private static int get_playingID(IntPtr L)
    {
        try
        {
            AkEventCallbackInfo obj = (AkEventCallbackInfo)ToLua.ToObject(L, 1);   // 0x1FD61CC
            uint ret = obj.playingID;                                             // 0x1FD6210
            LuaDLL.lua_pushnumber(L, ret);                                        // 0x1FD6244
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD6338
    private static int get_eventID(IntPtr L)
    {
        try
        {
            AkEventCallbackInfo obj = (AkEventCallbackInfo)ToLua.ToObject(L, 1);
            uint ret = obj.eventID;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FD671C
    public AkEventCallbackInfoWrap()
    {
    }
}
