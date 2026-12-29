// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1B8A900
using System;
using System.Collections.Generic;
using LuaInterface;

public class ScenarioSaveLoadWrap
{
    // RVA: 0x1B8A48C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ScenarioSaveLoad), typeof(Module), null);
        L.RegFunction("RegistEvent", RegistEvent);
        L.RegFunction("UnRegistEvent", UnRegistEvent);
        L.RegFunction("AddCheckPoint", AddCheckPoint);
        L.RegFunction("Save", Save);
        L.RegFunction("LoadStr", LoadStr);
        L.RegFunction("Load", Load);
        L.RegFunction("GetSaveString", GetSaveString);
        L.RegFunction("LoadLanguageGetSaveString", LoadLanguageGetSaveString);
        L.RegFunction("ShowSave", ShowSave);
        L.RegFunction("CompressBytes", CompressBytes);
        L.RegFunction("DecompressBytes", DecompressBytes);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("SaveData", get_SaveData, set_SaveData);
        L.EndClass();
    }

    // RVA: 0x1B88C44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSaveLoad obj = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 1);
            obj.RegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B88DF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UnRegistEvent(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSaveLoad obj = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 1);
            obj.UnRegistEvent();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B88FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddCheckPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSaveLoad obj = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 1);
            ScenarioSaveLoadData.CheckPoint arg0 =
                (ScenarioSaveLoadData.CheckPoint)ToLua.CheckObject<ScenarioSaveLoadData.CheckPoint>(L, 2);
            obj.AddCheckPoint(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B891A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Save(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSaveLoad obj = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 1);
            LuaDLL.lua_pushstring(L, obj.Save());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B89398
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadStr(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            ScenarioSaveLoadData o = ScenarioSaveLoad.LoadStr(arg0);
            ToLua.PushObject(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B894EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Load(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSaveLoad obj = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            LuaDLL.lua_pushboolean(L, obj.Load(arg0));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B89710
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSaveString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ScenarioSaveLoad obj = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 1);
            string arg0 = ToLua.CheckString(L, 2);
            List<ScenarioSaveLoadStringData> o = obj.GetSaveString(arg0);
            ToLua.PushSealed(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B89918
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LoadLanguageGetSaveString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string arg0 = ToLua.CheckString(L, 1);
            string arg1 = ToLua.CheckString(L, 2);
            List<ScenarioSaveLoadStringData> o = ScenarioSaveLoad.LoadLanguageGetSaveString(arg0, arg1);
            ToLua.PushSealed(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B89A94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ShowSave(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ScenarioSaveLoad obj = (ScenarioSaveLoad)ToLua.CheckObject<ScenarioSaveLoad>(L, 1);
            obj.ShowSave();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B89C18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CompressBytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] o = ScenarioSaveLoad.CompressBytes(arg0);
            ToLua.Push(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B89D6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DecompressBytes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            byte[] arg0 = ToLua.CheckByteBuffer(L, 1);
            byte[] o = ScenarioSaveLoad.DecompressBytes(arg0);
            ToLua.Push(L, o);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1B89EC0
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

    // RVA: 0x1B8A104
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SaveData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ScenarioSaveLoad)o).SaveData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SaveData on a nil value"); }
    }

    // RVA: 0x1B8A2A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SaveData(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ScenarioSaveLoad)o).SaveData = (ScenarioSaveLoadData)ToLua.CheckObject<ScenarioSaveLoadData>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SaveData on a nil value"); }
    }
}
