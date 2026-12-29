// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppleIdSupportWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;

public class AppleIdSupportWrap
{
    // RVA: 0x1CC16C4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AppleIdSupport), typeof(BasePlatformSupport<AppleIdSupport>), null);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("Login", Login);
        L.RegFunction("AttRequest", AttRequest);
        L.RegFunction("Abort", Abort);
        L.RegFunction("New", _CreateAppleIdSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1CC0E44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateAppleIdSupport(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 0)
            {
                AppleIdSupport obj = new AppleIdSupport();
                ToLua.PushObject(L, obj);
                return 1;
            }

            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: AppleIdSupport.New");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CC0FF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AppleIdSupport obj = (AppleIdSupport)ToLua.CheckObject<AppleIdSupport>(L, 1);
            obj.Initialize();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CC11AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Login(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            AppleIdSupport obj = (AppleIdSupport)ToLua.CheckObject<AppleIdSupport>(L, 1);
            Action<PlatfromLinkState> callback =
                (Action<PlatfromLinkState>)ToLua.CheckDelegate<Action<PlatfromLinkState>>(L, 2);
            obj.Login(callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CC1388
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AttRequest(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AppleIdSupport obj = (AppleIdSupport)ToLua.CheckObject<AppleIdSupport>(L, 1);
            obj.AttRequest();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CC1510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Abort(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            AppleIdSupport obj = (AppleIdSupport)ToLua.CheckObject<AppleIdSupport>(L, 1);
            obj.Abort();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CC1910
    public AppleIdSupportWrap()
    {
    }
}
