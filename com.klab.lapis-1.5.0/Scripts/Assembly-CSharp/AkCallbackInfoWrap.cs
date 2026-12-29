// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkCallbackInfoWrap（Wwise AkCallbackInfo 的 ToLua 绑定）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（ToLua 生成模式）
// =============================================================================

using System;
using LuaInterface;

public class AkCallbackInfoWrap
{
    // RVA: 0x1FC9DE4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AkCallbackInfo), typeof(object), null);   // 0x1FC9E88
        L.RegFunction("Dispose", Dispose);                      // 0x1FC9ED0
        L.RegFunction("New", _CreateAkCallbackInfo);            // 0x1FC9F10
        L.RegFunction("__tostring", ToLua.op_ToString);         // 0x1FC9F50
        L.RegVar("pCookie", get_pCookie, null);                 // 0x1FC9F94
        L.RegVar("gameObjID", get_gameObjID, null);             // 0x1FC9FD8
        L.EndClass();                                           // 0x1FC9FF0
    }

    // RVA: 0x1FC96DC
    private static int _CreateAkCallbackInfo(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)   // 0x1FC973C
            {
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: AkCallbackInfo.New");   // 0x1FC9770
            }

            AkCallbackInfo obj = new AkCallbackInfo();   // 0x1FC978C
            ToLua.PushObject(L, obj);                    // 0x1FC97BC
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FC9890
    private static int Dispose(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);                             // 0x1FC98F4
            AkCallbackInfo obj = (AkCallbackInfo)ToLua.CheckObject<AkCallbackInfo>(L, 1);   // 0x1FC990C
            obj.Dispose();                                          // 0x1FC9974
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FC9A44
    private static int get_pCookie(IntPtr L)
    {
        try
        {
            AkCallbackInfo obj = (AkCallbackInfo)ToLua.ToObject(L, 1);   // 0x1FC9AA8
            IntPtr ret = obj.pCookie;                                    // 0x1FC9AEC
            LuaDLL.lua_pushlightuserdata(L, ret);                        // 0x1FC9B20
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FC9C14
    private static int get_gameObjID(IntPtr L)
    {
        try
        {
            AkCallbackInfo obj = (AkCallbackInfo)ToLua.ToObject(L, 1);   // 0x1FC9C78
            ulong ret = obj.gameObjID;                                   // 0x1FC9CBC
            LuaDLL.tolua_pushuint64(L, ret);                             // 0x1FC9CF0
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1FC9FF8
    public AkCallbackInfoWrap()
    {
    }
}
