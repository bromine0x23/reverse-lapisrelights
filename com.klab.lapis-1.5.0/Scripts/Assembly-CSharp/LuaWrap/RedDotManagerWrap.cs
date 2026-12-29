// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  RedDotManagerWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;

public class RedDotManagerWrap
{
    // RVA: 0x154216C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RedDotManager), typeof(object), null);
        L.RegFunction("GetOrAddNode", GetOrAddNode);
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveAllListener", RemoveAllListener);
        L.RegFunction("ChangeValue", ChangeValue);
        L.RegFunction("ModifyValue", ModifyValue);
        L.RegFunction("ChangeNodeLockState", ChangeNodeLockState);
        L.RegFunction("ChangeNodeViewState", ChangeNodeViewState);
        L.RegFunction("RemoveTreeNode", RemoveTreeNode);
        L.RegFunction("Clear", Clear);
        L.RegFunction("New", _CreateRedDotManager);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("SplitChar", get_SplitChar, set_SplitChar);
        L.RegVar("Instance", get_Instance, null);
        L.RegVar("Root", get_Root, null);
        L.RegVar("CachedSb", get_CachedSb, null);
        L.EndClass();
    }

    // RVA: 0x1540CA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateRedDotManager(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 0)
            {
                RedDotManager obj = new RedDotManager();
                ToLua.PushObject(L, obj);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: RedDotManager.New");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1540E58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOrAddNode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string path = ToLua.CheckString(L, 1);
            RedDotNode ret = RedDotManager.GetOrAddNode(path);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1540FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string path = ToLua.CheckString(L, 1);
            Action<RedDotNode> callback = (Action<RedDotNode>)ToLua.CheckDelegate<Action<RedDotNode>>(L, 2);
            RedDotNode ret = RedDotManager.AddListener(path, callback);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1541150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string path = ToLua.CheckString(L, 1);
            RedDotManager.RemoveAllListener(path);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x154128C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string path = ToLua.CheckString(L, 1);
            double value = LuaDLL.luaL_checknumber(L, 2);
            RedDotManager.ChangeValue(path, (int)value);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1541410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ModifyValue(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string path = ToLua.CheckString(L, 1);
            double modifyValue = LuaDLL.luaL_checknumber(L, 2);
            RedDotManager.ModifyValue(path, (int)modifyValue);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1541594
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeNodeLockState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string path = ToLua.CheckString(L, 1);
            bool isLock = LuaDLL.luaL_checkboolean(L, 2);
            RedDotManager.ChangeNodeLockState(path, isLock);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1541718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeNodeViewState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            string path = ToLua.CheckString(L, 1);
            bool isView = LuaDLL.luaL_checkboolean(L, 2);
            RedDotManager.ChangeNodeViewState(path, isView);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x154189C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveTreeNode(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string path = ToLua.CheckString(L, 1);
            RedDotManager.RemoveTreeNode(path);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x15419D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            RedDotManager.Clear();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1541B00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SplitChar(IntPtr L)
    {
        LuaDLL.lua_pushnumber(L, RedDotManager.SplitChar);
        return 1;
    }

    // RVA: 0x1541C38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Instance(IntPtr L)
    {
        ToLua.PushObject(L, RedDotManager.Instance);
        return 1;
    }

    // RVA: 0x1541D64
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Root(IntPtr L)
    {
        ToLua.PushObject(L, RedDotManager.Root);
        return 1;
    }

    // RVA: 0x1541EC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CachedSb(IntPtr L)
    {
        ToLua.PushSealed(L, RedDotManager.CachedSb);
        return 1;
    }

    // RVA: 0x1542024
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_SplitChar(IntPtr L)
    {
        RedDotManager.SplitChar = (char)LuaDLL.luaL_checknumber(L, 2);
        return 0;
    }

    // RVA: 0x154262C
    public RedDotManagerWrap()
    {
    }
}
