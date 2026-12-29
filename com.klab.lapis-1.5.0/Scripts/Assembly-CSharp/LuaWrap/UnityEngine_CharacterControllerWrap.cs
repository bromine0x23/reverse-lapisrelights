// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x23D76C0
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_CharacterControllerWrap
{
    // RVA: 0x23D7040
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(CharacterController), typeof(Collider), null);
        L.RegFunction("SimpleMove", SimpleMove);
        L.RegFunction("Move", Move);
        L.RegFunction("New", _CreateUnityEngine_CharacterController);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("velocity", get_velocity, null);
        L.RegVar("isGrounded", get_isGrounded, null);
        L.RegVar("collisionFlags", get_collisionFlags, null);
        L.RegVar("radius", get_radius, set_radius);
        L.RegVar("height", get_height, set_height);
        L.RegVar("center", get_center, set_center);
        L.RegVar("slopeLimit", get_slopeLimit, set_slopeLimit);
        L.RegVar("stepOffset", get_stepOffset, set_stepOffset);
        L.RegVar("skinWidth", get_skinWidth, set_skinWidth);
        L.RegVar("minMoveDistance", get_minMoveDistance, set_minMoveDistance);
        L.RegVar("detectCollisions", get_detectCollisions, set_detectCollisions);
        L.RegVar("enableOverlapRecovery", get_enableOverlapRecovery, set_enableOverlapRecovery);
        L.EndClass();
    }

    // RVA: 0x23D4258
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_CharacterController(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.CharacterController.New");
            ToLua.Push(L, new CharacterController());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D4410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SimpleMove(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            CharacterController obj = (CharacterController)ToLua.CheckObject<CharacterController>(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 2);
            bool ret = obj.SimpleMove(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D45F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Move(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            CharacterController obj = (CharacterController)ToLua.CheckObject<CharacterController>(L, 1);
            Vector3 arg0 = ToLua.ToVector3(L, 2);
            CollisionFlags ret = obj.Move(arg0);
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23D47D0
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

    // RVA: 0x23D4A14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((CharacterController)o).velocity;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x23D4BC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isGrounded(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((CharacterController)o).isGrounded;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index isGrounded on a nil value"); }
    }

    // RVA: 0x23D4D94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_collisionFlags(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CollisionFlags ret = ((CharacterController)o).collisionFlags;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index collisionFlags on a nil value"); }
    }

    // RVA: 0x23D4F60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_radius(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CharacterController)o).radius;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index radius on a nil value"); }
    }

    // RVA: 0x23D5FF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_radius(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).radius = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index radius on a nil value"); }
    }

    // RVA: 0x23D5140
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CharacterController)o).height;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23D61C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_height(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).height = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index height on a nil value"); }
    }

    // RVA: 0x23D54CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_slopeLimit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CharacterController)o).slopeLimit;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index slopeLimit on a nil value"); }
    }

    // RVA: 0x23D6548
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_slopeLimit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).slopeLimit = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index slopeLimit on a nil value"); }
    }

    // RVA: 0x23D56AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_stepOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CharacterController)o).stepOffset;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index stepOffset on a nil value"); }
    }

    // RVA: 0x23D671C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_stepOffset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).stepOffset = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index stepOffset on a nil value"); }
    }

    // RVA: 0x23D588C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_skinWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CharacterController)o).skinWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index skinWidth on a nil value"); }
    }

    // RVA: 0x23D68F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_skinWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).skinWidth = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index skinWidth on a nil value"); }
    }

    // RVA: 0x23D5A6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minMoveDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((CharacterController)o).minMoveDistance;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minMoveDistance on a nil value"); }
    }

    // RVA: 0x23D6AC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_minMoveDistance(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).minMoveDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minMoveDistance on a nil value"); }
    }

    // RVA: 0x23D5320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Vector3 ret = ((CharacterController)o).center;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x23D639C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_center(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).center = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index center on a nil value"); }
    }

    // RVA: 0x23D5C4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_detectCollisions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((CharacterController)o).detectCollisions;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index detectCollisions on a nil value"); }
    }

    // RVA: 0x23D6C98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_detectCollisions(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).detectCollisions = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index detectCollisions on a nil value"); }
    }

    // RVA: 0x23D5E20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_enableOverlapRecovery(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((CharacterController)o).enableOverlapRecovery;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enableOverlapRecovery on a nil value"); }
    }

    // RVA: 0x23D6E6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_enableOverlapRecovery(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((CharacterController)o).enableOverlapRecovery = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index enableOverlapRecovery on a nil value"); }
    }

}
