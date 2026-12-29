// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  KlabIDSupportWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;

public class KlabIDSupportWrap
{
    // RVA: 0x1330B6C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(KlabIDSupport), typeof(BasePlatformSupport<KlabIDSupport>), null);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("GetKlabIdAccount", GetKlabIdAccount);
        L.RegFunction("Abort", Abort);
        L.RegFunction("GetState", GetState);
        L.RegFunction("New", _CreateKlabIDSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1330254
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateKlabIDSupport(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 0)
        {
            KlabIDSupport obj = new KlabIDSupport();
            ToLua.PushObject(L, obj);
            return 1;
        }

        return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: KlabIDSupport.New");
    }

    // RVA: 0x1330408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            KlabIDSupport obj = (KlabIDSupport)ToLua.CheckObject<KlabIDSupport>(L, 1);
            obj.Initialize();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x13305BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetKlabIdAccount(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            KlabIDSupport obj = (KlabIDSupport)ToLua.CheckObject<KlabIDSupport>(L, 1);
            Action<bool> callback =
                (Action<bool>)ToLua.CheckDelegate<Action<bool>>(L, 2);
            obj.GetKlabIdAccount(callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1330798
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Abort(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            KlabIDSupport obj = (KlabIDSupport)ToLua.CheckObject<KlabIDSupport>(L, 1);
            obj.Abort();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x133094C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            KlabIDSupport obj = (KlabIDSupport)ToLua.CheckObject<KlabIDSupport>(L, 1);
            Action<PlatfromLinkState> callback =
                (Action<PlatfromLinkState>)ToLua.CheckDelegate<Action<PlatfromLinkState>>(L, 2);
            Action showAccountLogin =
                (Action)ToLua.CheckDelegate<Action>(L, 3);
            obj.GetState(callback, showAccountLogin);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1330DB8
    public KlabIDSupportWrap()
    {
    }
}
