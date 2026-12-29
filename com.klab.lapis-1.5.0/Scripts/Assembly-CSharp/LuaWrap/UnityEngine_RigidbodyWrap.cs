using System;
using LuaInterface;
using UnityEngine;
using DG.Tweening;

public class UnityEngine_RigidbodyWrap
{
    // RVA: 0x2410BF4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Rigidbody), typeof(Component), null);
        L.RegFunction("SetDensity", SetDensity);
        L.RegFunction("MovePosition", MovePosition);
        L.RegFunction("MoveRotation", MoveRotation);
        L.RegFunction("Sleep", Sleep);
        L.RegFunction("IsSleeping", IsSleeping);
        L.RegFunction("WakeUp", WakeUp);
        L.RegFunction("ResetCenterOfMass", ResetCenterOfMass);
        L.RegFunction("ResetInertiaTensor", ResetInertiaTensor);
        L.RegFunction("GetRelativePointVelocity", GetRelativePointVelocity);
        L.RegFunction("GetPointVelocity", GetPointVelocity);
        L.RegFunction("AddForce", AddForce);
        L.RegFunction("AddRelativeForce", AddRelativeForce);
        L.RegFunction("AddTorque", AddTorque);
        L.RegFunction("AddRelativeTorque", AddRelativeTorque);
        L.RegFunction("AddForceAtPosition", AddForceAtPosition);
        L.RegFunction("AddExplosionForce", AddExplosionForce);
        L.RegFunction("ClosestPointOnBounds", ClosestPointOnBounds);
        L.RegFunction("SweepTest", SweepTest);
        L.RegFunction("SweepTestAll", SweepTestAll);
        L.RegFunction("DOTogglePause", DOTogglePause);
        L.RegFunction("DOSmoothRewind", DOSmoothRewind);
        L.RegFunction("DORewind", DORewind);
        L.RegFunction("DORestart", DORestart);
        L.RegFunction("DOPlayForward", DOPlayForward);
        L.RegFunction("DOPlayBackwards", DOPlayBackwards);
        L.RegFunction("DOPlay", DOPlay);
        L.RegFunction("DOPause", DOPause);
        L.RegFunction("DOGoto", DOGoto);
        L.RegFunction("DOFlip", DOFlip);
        L.RegFunction("DOKill", DOKill);
        L.RegFunction("DOComplete", DOComplete);
        L.RegFunction("New", _CreateUnityEngine_Rigidbody);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("velocity", get_velocity, set_velocity);
        L.RegVar("angularVelocity", get_angularVelocity, set_angularVelocity);
        L.RegVar("drag", get_drag, set_drag);
        L.RegVar("angularDrag", get_angularDrag, set_angularDrag);
        L.RegVar("mass", get_mass, set_mass);
        L.RegVar("useGravity", get_useGravity, set_useGravity);
        L.RegVar("maxDepenetrationVelocity", get_maxDepenetrationVelocity, set_maxDepenetrationVelocity);
        L.RegVar("isKinematic", get_isKinematic, set_isKinematic);
        L.RegVar("freezeRotation", get_freezeRotation, set_freezeRotation);
        L.RegVar("constraints", get_constraints, set_constraints);
        L.RegVar("collisionDetectionMode", get_collisionDetectionMode, set_collisionDetectionMode);
        L.RegVar("centerOfMass", get_centerOfMass, set_centerOfMass);
        L.RegVar("worldCenterOfMass", get_worldCenterOfMass, null);
        L.RegVar("inertiaTensorRotation", get_inertiaTensorRotation, set_inertiaTensorRotation);
        L.RegVar("inertiaTensor", get_inertiaTensor, set_inertiaTensor);
        L.RegVar("detectCollisions", get_detectCollisions, set_detectCollisions);
        L.RegVar("position", get_position, set_position);
        L.RegVar("rotation", get_rotation, set_rotation);
        L.RegVar("interpolation", get_interpolation, set_interpolation);
        L.RegVar("solverIterations", get_solverIterations, set_solverIterations);
        L.RegVar("sleepThreshold", get_sleepThreshold, set_sleepThreshold);
        L.RegVar("maxAngularVelocity", get_maxAngularVelocity, set_maxAngularVelocity);
        L.RegVar("solverVelocityIterations", get_solverVelocityIterations, set_solverVelocityIterations);
        L.EndClass();
    }

    // RVA: 0x2405BA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Rigidbody(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Rigidbody.New");
            ToLua.Push(L, new Rigidbody());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2405D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetDensity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            target.SetDensity((float)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2405F30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MovePosition(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            target.MovePosition(ToLua.ToVector3(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24060DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MoveRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            target.MoveRotation(ToLua.ToQuaternion(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2406288
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Sleep(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            target.Sleep();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2406410
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsSleeping(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushboolean(L, target.IsSleeping());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24065D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int WakeUp(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            target.WakeUp();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240675C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetCenterOfMass(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            target.ResetCenterOfMass();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24068E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetInertiaTensor(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            target.ResetInertiaTensor();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2406A6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetRelativePointVelocity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            ToLua.Push(L, target.GetRelativePointVelocity(ToLua.ToVector3(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2406C2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPointVelocity(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            ToLua.Push(L, target.GetPointVelocity(ToLua.ToVector3(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2406DEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddForce(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddForce(ToLua.ToVector3(L, 2));
                return 0;
            }
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddForce((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 5)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddForce((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (ForceMode)ToLua.CheckObject(L, 5, typeof(ForceMode)));
                return 0;
            }
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddForce(ToLua.ToVector3(L, 2), (ForceMode)ToLua.CheckObject(L, 3, typeof(ForceMode)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.AddForce");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2407420
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRelativeForce(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeForce(ToLua.ToVector3(L, 2));
                return 0;
            }
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeForce((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 5)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeForce((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (ForceMode)ToLua.CheckObject(L, 5, typeof(ForceMode)));
                return 0;
            }
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeForce(ToLua.ToVector3(L, 2), (ForceMode)ToLua.CheckObject(L, 3, typeof(ForceMode)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.AddRelativeForce");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2407A54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddTorque(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddTorque(ToLua.ToVector3(L, 2));
                return 0;
            }
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddTorque((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 5)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddTorque((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (ForceMode)ToLua.CheckObject(L, 5, typeof(ForceMode)));
                return 0;
            }
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddTorque(ToLua.ToVector3(L, 2), (ForceMode)ToLua.CheckObject(L, 3, typeof(ForceMode)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.AddTorque");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2408088
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddRelativeTorque(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeTorque(ToLua.ToVector3(L, 2));
                return 0;
            }
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeTorque((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 5)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeTorque((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (ForceMode)ToLua.CheckObject(L, 5, typeof(ForceMode)));
                return 0;
            }
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddRelativeTorque(ToLua.ToVector3(L, 2), (ForceMode)ToLua.CheckObject(L, 3, typeof(ForceMode)));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.AddRelativeTorque");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24086BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddForceAtPosition(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddForceAtPosition(ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), (ForceMode)ToLua.CheckObject(L, 4, typeof(ForceMode)));
                return 0;
            }
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddForceAtPosition(ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.AddForceAtPosition");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2408AAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AddExplosionForce(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 6)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddExplosionForce((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (ForceMode)ToLua.CheckObject(L, 6, typeof(ForceMode)));
                return 0;
            }
            if (count == 5)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddExplosionForce((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5));
                return 0;
            }
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                target.AddExplosionForce((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.AddExplosionForce");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2409054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClosestPointOnBounds(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            ToLua.Push(L, target.ClosestPointOnBounds(ToLua.ToVector3(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2409214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SweepTest(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                bool ok = target.SweepTest(ToLua.ToVector3(L, 2), out RaycastHit output, (float)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction)));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                bool ok = target.SweepTest(ToLua.ToVector3(L, 2), out RaycastHit output, (float)LuaDLL.luaL_checknumber(L, 4));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                bool ok = target.SweepTest(ToLua.ToVector3(L, 2), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.SweepTest");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24097D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SweepTestAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                ToLua.Push(L, target.SweepTestAll(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (QueryTriggerInteraction)ToLua.CheckObject(L, 4, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                ToLua.Push(L, target.SweepTestAll(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                ToLua.Push(L, target.SweepTestAll(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.SweepTestAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2409CDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOTogglePause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2409E9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOSmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOSmoothRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240A05C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORewind(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORewind());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.DORewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240A368
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORestart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORestart(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORestart());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.DORestart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240A674
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlayForward());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240A834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlayBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240A9F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240ABB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240AD74
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOGoto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.DOGoto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240B0CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFlip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOFlip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240B28C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.DOKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240B598
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOComplete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOComplete(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Rigidbody target = (Rigidbody)ToLua.CheckObject<Rigidbody>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOComplete());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Rigidbody.DOComplete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240B8A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x240BAE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).velocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x240BC94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_angularVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).angularVelocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index angularVelocity on a nil value"); }
    }

    // RVA: 0x240BE40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_drag(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Rigidbody)obj).drag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index drag on a nil value"); }
    }

    // RVA: 0x240C020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_angularDrag(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Rigidbody)obj).angularDrag);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index angularDrag on a nil value"); }
    }

    // RVA: 0x240C200
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Rigidbody)obj).mass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mass on a nil value"); }
    }

    // RVA: 0x240C3E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useGravity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Rigidbody)obj).useGravity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useGravity on a nil value"); }
    }

    // RVA: 0x240C5B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxDepenetrationVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Rigidbody)obj).maxDepenetrationVelocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxDepenetrationVelocity on a nil value"); }
    }

    // RVA: 0x240C794
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isKinematic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Rigidbody)obj).isKinematic);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isKinematic on a nil value"); }
    }

    // RVA: 0x240C968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_freezeRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Rigidbody)obj).freezeRotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index freezeRotation on a nil value"); }
    }

    // RVA: 0x240CB3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_constraints(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).constraints);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index constraints on a nil value"); }
    }

    // RVA: 0x240CD08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_collisionDetectionMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).collisionDetectionMode);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index collisionDetectionMode on a nil value"); }
    }

    // RVA: 0x240CED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_centerOfMass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).centerOfMass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index centerOfMass on a nil value"); }
    }

    // RVA: 0x240D080
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_worldCenterOfMass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).worldCenterOfMass);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index worldCenterOfMass on a nil value"); }
    }

    // RVA: 0x240D22C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inertiaTensorRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).inertiaTensorRotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inertiaTensorRotation on a nil value"); }
    }

    // RVA: 0x240D3D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inertiaTensor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).inertiaTensor);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inertiaTensor on a nil value"); }
    }

    // RVA: 0x240D584
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_detectCollisions(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Rigidbody)obj).detectCollisions);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index detectCollisions on a nil value"); }
    }

    // RVA: 0x240D758
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_position(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).position);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index position on a nil value"); }
    }

    // RVA: 0x240D904
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).rotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rotation on a nil value"); }
    }

    // RVA: 0x240DAB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_interpolation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Rigidbody)obj).interpolation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index interpolation on a nil value"); }
    }

    // RVA: 0x240DC7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_solverIterations(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Rigidbody)obj).solverIterations);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index solverIterations on a nil value"); }
    }

    // RVA: 0x240DE50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sleepThreshold(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Rigidbody)obj).sleepThreshold);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sleepThreshold on a nil value"); }
    }

    // RVA: 0x240E030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_maxAngularVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((Rigidbody)obj).maxAngularVelocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxAngularVelocity on a nil value"); }
    }

    // RVA: 0x240E210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_solverVelocityIterations(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Rigidbody)obj).solverVelocityIterations);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index solverVelocityIterations on a nil value"); }
    }

    // RVA: 0x240E3E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_velocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).velocity = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocity on a nil value"); }
    }

    // RVA: 0x240E590
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_angularVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).angularVelocity = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index angularVelocity on a nil value"); }
    }

    // RVA: 0x240E73C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_drag(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).drag = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index drag on a nil value"); }
    }

    // RVA: 0x240E910
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_angularDrag(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).angularDrag = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index angularDrag on a nil value"); }
    }

    // RVA: 0x240EAE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_mass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).mass = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index mass on a nil value"); }
    }

    // RVA: 0x240ECB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useGravity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).useGravity = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useGravity on a nil value"); }
    }

    // RVA: 0x240EE8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxDepenetrationVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).maxDepenetrationVelocity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxDepenetrationVelocity on a nil value"); }
    }

    // RVA: 0x240F060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isKinematic(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).isKinematic = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isKinematic on a nil value"); }
    }

    // RVA: 0x240F234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_freezeRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).freezeRotation = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index freezeRotation on a nil value"); }
    }

    // RVA: 0x240F408
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_constraints(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).constraints = (RigidbodyConstraints)ToLua.CheckObject(L, 2, typeof(RigidbodyConstraints));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index constraints on a nil value"); }
    }

    // RVA: 0x240F62C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_collisionDetectionMode(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).collisionDetectionMode = (CollisionDetectionMode)ToLua.CheckObject(L, 2, typeof(CollisionDetectionMode));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index collisionDetectionMode on a nil value"); }
    }

    // RVA: 0x240F850
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_centerOfMass(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).centerOfMass = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index centerOfMass on a nil value"); }
    }

    // RVA: 0x240F9FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inertiaTensorRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).inertiaTensorRotation = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inertiaTensorRotation on a nil value"); }
    }

    // RVA: 0x240FBA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_inertiaTensor(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).inertiaTensor = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inertiaTensor on a nil value"); }
    }

    // RVA: 0x240FD54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_detectCollisions(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).detectCollisions = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index detectCollisions on a nil value"); }
    }

    // RVA: 0x240FF28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_position(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).position = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index position on a nil value"); }
    }

    // RVA: 0x24100D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).rotation = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rotation on a nil value"); }
    }

    // RVA: 0x2410280
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_interpolation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).interpolation = (RigidbodyInterpolation)ToLua.CheckObject(L, 2, typeof(RigidbodyInterpolation));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index interpolation on a nil value"); }
    }

    // RVA: 0x24104A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_solverIterations(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).solverIterations = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index solverIterations on a nil value"); }
    }

    // RVA: 0x2410678
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sleepThreshold(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).sleepThreshold = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sleepThreshold on a nil value"); }
    }

    // RVA: 0x241084C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_maxAngularVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).maxAngularVelocity = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index maxAngularVelocity on a nil value"); }
    }

    // RVA: 0x2410A20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_solverVelocityIterations(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Rigidbody)obj).solverVelocityIterations = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index solverVelocityIterations on a nil value"); }
    }

    // RVA: 0x2411E74
    public UnityEngine_RigidbodyWrap() { }
}
