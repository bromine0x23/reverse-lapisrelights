// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GameServiceSupportWrap
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System;
using LuaInterface;

public class GameServiceSupportWrap
{
    // RVA: 0x192CBC8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(GameServiceSupport), typeof(BasePlatformSupport<GameServiceSupport>), null);
        L.RegFunction("Initialize", Initialize);
        L.RegFunction("SignIn", SignIn);
        L.RegFunction("IsSignedIn", IsSignedIn);
        L.RegFunction("GetPlatformToken", GetPlatformToken);
        L.RegFunction("GetState", GetState);
        L.RegFunction("ReportScore", ReportScore);
        L.RegFunction("IsAutoGPGSSignIn", IsAutoGPGSSignIn);
        L.RegFunction("ShowAchievements", ShowAchievements);
        L.RegFunction("New", _CreateGameServiceSupport);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x192BB30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateGameServiceSupport(IntPtr L)
    {
        if (LuaDLL.lua_gettop(L) == 0)
        {
            GameServiceSupport obj = new GameServiceSupport();
            ToLua.PushObject(L, obj);
            return 1;
        }

        return LuaDLL.luaL_throw(
            L, "invalid arguments to ctor method: GameServiceSupport.New");
    }

    // RVA: 0x192BCE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Initialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameServiceSupport obj =
                (GameServiceSupport)ToLua.CheckObject<GameServiceSupport>(L, 1);
            obj.Initialize();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192BE98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SignIn(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameServiceSupport obj =
                (GameServiceSupport)ToLua.CheckObject<GameServiceSupport>(L, 1);
            Action onSuccess = (Action)ToLua.CheckDelegate<Action>(L, 2);
            Action onFailure = (Action)ToLua.CheckDelegate<Action>(L, 3);
            obj.SignIn(onSuccess, onFailure);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192C0B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsSignedIn(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            GameServiceSupport obj =
                (GameServiceSupport)ToLua.CheckObject<GameServiceSupport>(L, 1);
            bool ret = obj.IsSignedIn();
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192C274
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPlatformToken(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            GameServiceSupport obj =
                (GameServiceSupport)ToLua.CheckObject<GameServiceSupport>(L, 1);
            Action<string> callback =
                (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 2);
            bool skipAuthenticate = LuaDLL.luaL_checkboolean(L, 3);
            obj.GetPlatformToken(callback, skipAuthenticate);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192C48C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            GameServiceSupport obj =
                (GameServiceSupport)ToLua.CheckObject<GameServiceSupport>(L, 1);
            Action<PlatfromLinkState> callback =
                (Action<PlatfromLinkState>)ToLua.CheckDelegate<Action<PlatfromLinkState>>(L, 2);
            Action<Action> showAccountLogin =
                (Action<Action>)ToLua.CheckDelegate<Action<Action>>(L, 3);
            bool skipAuthenticate = LuaDLL.luaL_checkboolean(L, 4);
            obj.GetState(callback, showAccountLogin, skipAuthenticate);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192C6EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReportScore(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameServiceSupport obj =
                (GameServiceSupport)ToLua.CheckObject<GameServiceSupport>(L, 1);
            string[] arg0 = ToLua.CheckStringArray(L, 2);
            obj.ReportScore(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192C894
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsAutoGPGSSignIn(IntPtr L)
    {
        ToLua.CheckArgsCount(L, 0);
        bool ret = GameServiceSupport.IsAutoGPGSSignIn();
        LuaDLL.lua_pushboolean(L, ret);
        return 1;
    }

    // RVA: 0x192C9F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowAchievements(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            GameServiceSupport obj =
                (GameServiceSupport)ToLua.CheckObject<GameServiceSupport>(L, 1);
            Action arg0 = (Action)ToLua.CheckDelegate<Action>(L, 2);
            obj.ShowAchievements(arg0);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x192CF14
    public GameServiceSupportWrap()
    {
    }
}
