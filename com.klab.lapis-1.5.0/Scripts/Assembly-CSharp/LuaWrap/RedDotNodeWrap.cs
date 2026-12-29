// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  RedDotNodeWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;

public class RedDotNodeWrap
{
    // RVA: 0x1B71CF8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RedDotNode), typeof(object), null);
        L.RegFunction("GetOrAddChild", GetOrAddChild);
        L.RegFunction("RemoveChild", RemoveChild);
        L.RegFunction("RemoveAllChild", RemoveAllChild);
        L.RegFunction("AddListener", AddListener);
        L.RegFunction("RemoveListener", RemoveListener);
        L.RegFunction("AddViewListener", AddViewListener);
        L.RegFunction("RemoveAllListener", RemoveAllListener);
        L.RegFunction("ChangeValue", ChangeValue);
        L.RegFunction("ChangeLockState", ChangeLockState);
        L.RegFunction("ChangeRefreshState", ChangeRefreshState);
        L.RegFunction("ChangeViewState", ChangeViewState);
        L.RegFunction("Clear", Clear);
        L.RegFunction("New", _CreateRedDotNode);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("Name", get_Name, null);
        L.RegVar("Value", get_Value, null);
        L.RegVar("Parent", get_Parent, null);
        L.RegVar("IsLock", get_IsLock, set_IsLock);
        L.RegVar("IsWaitRefresh", get_IsWaitRefresh, set_IsWaitRefresh);
        L.RegVar("IsViewed", get_IsViewed, set_IsViewed);
        L.RegVar("IsEnable", get_IsEnable, set_IsEnable);
        L.RegVar("Children", get_Children, null);
        L.EndClass();
    }

    // RVA: 0x1B6EE68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateRedDotNode(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 1)
            {
                string name = ToLua.CheckString(L, 1);
                RedDotNode obj = new RedDotNode(name);
                ToLua.PushObject(L, obj);
                return 1;
            }
            if (top == 2)
            {
                string name = ToLua.CheckString(L, 1);
                RedDotNode parent = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 2);
                RedDotNode obj = new RedDotNode(name, parent);
                ToLua.PushObject(L, obj);
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: RedDotNode.New");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6F12C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOrAddChild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            RangeString key = StackTraits<RangeString>.To(L, 2);
            RedDotNode ret = obj.GetOrAddChild(key);
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6F344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveChild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            RangeString key = StackTraits<RangeString>.To(L, 2);
            bool ret = obj.RemoveChild(key);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6F580
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllChild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            obj.RemoveAllChild();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6F704
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            Action<RedDotNode> callback = (Action<RedDotNode>)ToLua.CheckDelegate<Action<RedDotNode>>(L, 2);
            obj.AddListener(callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6F8E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            Action<RedDotNode> callback = (Action<RedDotNode>)ToLua.CheckDelegate<Action<RedDotNode>>(L, 2);
            obj.RemoveListener(callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6FABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddViewListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            Action callback = (Action)ToLua.CheckDelegate<Action>(L, 2);
            obj.AddViewListener(callback);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6FC94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAllListener(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            obj.RemoveAllListener();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B6FE18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeValue(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
                double newValue = LuaDLL.luaL_checknumber(L, 2);
                obj.ChangeValue((int)newValue);
                return 0;
            }
            if (count == 1)
            {
                RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
                obj.ChangeValue();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: RedDotNode.ChangeValue");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B700D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeLockState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            bool isLock = LuaDLL.luaL_checkboolean(L, 2);
            obj.ChangeLockState(isLock);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B702A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeRefreshState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            bool isWaitRefresh = LuaDLL.luaL_checkboolean(L, 2);
            obj.ChangeRefreshState(isWaitRefresh);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B70478
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeViewState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            bool isViewed = LuaDLL.luaL_checkboolean(L, 2);
            obj.ChangeViewState(isViewed);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B70648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            RedDotNode obj = (RedDotNode)ToLua.CheckObject<RedDotNode>(L, 1);
            obj.Clear();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1B707CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Name(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string ret = ((RedDotNode)o).Name;
            LuaDLL.lua_pushstring(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Name on a nil value");
        }
    }

    // RVA: 0x1B70990
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Value(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((RedDotNode)o).Value;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Value on a nil value");
        }
    }

    // RVA: 0x1B70B54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Parent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            RedDotNode ret = ((RedDotNode)o).Parent;
            ToLua.PushObject(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Parent on a nil value");
        }
    }

    // RVA: 0x1B70CF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLock(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((RedDotNode)o).IsLock;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLock on a nil value");
        }
    }

    // RVA: 0x1B70EBC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsWaitRefresh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((RedDotNode)o).IsWaitRefresh;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsWaitRefresh on a nil value");
        }
    }

    // RVA: 0x1B71084
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsViewed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((RedDotNode)o).IsViewed;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsViewed on a nil value");
        }
    }

    // RVA: 0x1B7124C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((RedDotNode)o).IsEnable;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsEnable on a nil value");
        }
    }

    // RVA: 0x1B71414
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Children(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            var ret = ((RedDotNode)o).Children;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index Children on a nil value");
        }
    }

    // RVA: 0x1B715C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsLock(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RedDotNode)o).IsLock = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLock on a nil value");
        }
    }

    // RVA: 0x1B71794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsWaitRefresh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RedDotNode)o).IsWaitRefresh = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsWaitRefresh on a nil value");
        }
    }

    // RVA: 0x1B71960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsViewed(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RedDotNode)o).IsViewed = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsViewed on a nil value");
        }
    }

    // RVA: 0x1B71B2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsEnable(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((RedDotNode)o).IsEnable = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsEnable on a nil value");
        }
    }

    // RVA: 0x1B723F4
    public RedDotNodeWrap()
    {
    }
}
