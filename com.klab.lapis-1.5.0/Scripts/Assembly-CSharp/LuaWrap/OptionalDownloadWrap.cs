// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16AD2D0
using System;
using LuaInterface;

public class OptionalDownloadWrap
{
    // RVA: 0x16ACDDC
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(OptionalDownload), typeof(UnityEngine.MonoBehaviour), null);
        L.RegFunction("Update", Update);
        L.RegFunction("RequestOptionalDownload", RequestOptionalDownload);
        L.RegFunction("ContinueDownload", ContinueDownload);
        L.RegFunction("CancleContinueDownload", CancleContinueDownload);
        L.RegFunction("CancelOptionalDownload", CancelOptionalDownload);
        L.RegFunction("AddCallback", AddCallback);
        L.RegFunction("RemoveCallback", RemoveCallback);
        L.RegFunction("CheckIsDownload", CheckIsDownload);
        L.RegFunction("GetOptionalDownloadSize", GetOptionalDownloadSize);
        L.RegFunction("DelectExistAsset", DelectExistAsset);
        L.RegFunction("GetOptionalAlreadyDownloadSize", GetOptionalAlreadyDownloadSize);
        L.RegFunction("CheckBundleExist", CheckBundleExist);
        L.RegFunction("CheckDownloadExit", CheckDownloadExit);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Instance", get_Instance, set_Instance);
        L.EndClass();
    }

    // RVA: 0x16AAB70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Update(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            obj.Update();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AACF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RequestOptionalDownload(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
                string[] arg0 = ToLua.CheckStringArray(L, 2);
                Action<float, string> arg1 = (Action<float, string>)ToLua.CheckDelegate<Action<float, string>>(L, 3);
                Action arg2 = (Action)ToLua.CheckDelegate<Action>(L, 4);
                Action<string> arg3 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 5);
                LuaDLL.lua_pushinteger(L, obj.RequestOptionalDownload(arg0, arg1, arg2, arg3, false));
                return 1;
            }
            else if (count == 6)
            {
                OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
                string[] arg0 = ToLua.CheckStringArray(L, 2);
                Action<float, string> arg1 = (Action<float, string>)ToLua.CheckDelegate<Action<float, string>>(L, 3);
                Action arg2 = (Action)ToLua.CheckDelegate<Action>(L, 4);
                Action<string> arg3 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 5);
                bool arg4 = LuaDLL.luaL_checkboolean(L, 6);
                LuaDLL.lua_pushinteger(L, obj.RequestOptionalDownload(arg0, arg1, arg2, arg3, arg4));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: OptionalDownload.RequestOptionalDownload");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AB208
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ContinueDownload(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            obj.ContinueDownload();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AB38C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CancleContinueDownload(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            obj.CancleContinueDownload();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AB510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CancelOptionalDownload(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.CancelOptionalDownload(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AB6E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 5);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            Action arg1 = (Action)ToLua.CheckDelegate<Action>(L, 3);
            Action<string> arg2 = (Action<string>)ToLua.CheckDelegate<Action<string>>(L, 4);
            Action<float, string> arg3 = (Action<float, string>)ToLua.CheckDelegate<Action<float, string>>(L, 5);
            obj.AddCallback(arg0, arg1, arg2, arg3);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AB994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveCallback(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            obj.RemoveCallback(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16ABB64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckIsDownload(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            LuaDLL.lua_pushboolean(L, obj.CheckIsDownload(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16ABD4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOptionalDownloadSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            string[] arg0 = ToLua.CheckStringArray(L, 2);
            LuaDLL.lua_pushstring(L, obj.GetOptionalDownloadSize(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16ABF38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DelectExistAsset(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            string[] arg0 = ToLua.CheckStringArray(L, 2);
            LuaDLL.lua_pushboolean(L, obj.DelectExistAsset(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AC124
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOptionalAlreadyDownloadSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            string[] arg0 = ToLua.CheckStringArray(L, 2);
            LuaDLL.lua_pushstring(L, obj.GetOptionalAlreadyDownloadSize(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AC308
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckBundleExist(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2 && TypeChecker.CheckTypes<string>(L, 2))
            {
                OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
                string arg0 = ToLua.ToString(L, 2);
                LuaDLL.lua_pushboolean(L, obj.CheckBundleExist(arg0));
                return 1;
            }
            else if (count == 2 && TypeChecker.CheckTypes<string[]>(L, 2))
            {
                OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
                string[] arg0 = ToLua.ToStringArray(L, 2);
                LuaDLL.lua_pushboolean(L, obj.CheckBundleExist(arg0));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: OptionalDownload.CheckBundleExist");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AC6AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckDownloadExit(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            OptionalDownload obj = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            LuaDLL.lua_pushboolean(L, obj.CheckDownloadExit(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16AC898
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

    // RVA: 0x16ACADC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        try
        {
            ToLua.Push(L, OptionalDownload.Instance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16ACC38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_Instance(IntPtr L)
    {
        try
        {
            OptionalDownload.Instance = (OptionalDownload)ToLua.CheckObject<OptionalDownload>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }
}
