using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_PhysicsWrap
{
    // RVA: 0x27B8AEC
    public static void Register(LuaState L)
    {
        L.BeginStaticLibs("Physics");
        L.RegFunction("IgnoreCollision", IgnoreCollision);
        L.RegFunction("IgnoreLayerCollision", IgnoreLayerCollision);
        L.RegFunction("GetIgnoreLayerCollision", GetIgnoreLayerCollision);
        L.RegFunction("GetIgnoreCollision", GetIgnoreCollision);
        L.RegFunction("Raycast", Raycast);
        L.RegFunction("Linecast", Linecast);
        L.RegFunction("CapsuleCast", CapsuleCast);
        L.RegFunction("SphereCast", SphereCast);
        L.RegFunction("BoxCast", BoxCast);
        L.RegFunction("RaycastAll", RaycastAll);
        L.RegFunction("RaycastNonAlloc", RaycastNonAlloc);
        L.RegFunction("CapsuleCastAll", CapsuleCastAll);
        L.RegFunction("SphereCastAll", SphereCastAll);
        L.RegFunction("OverlapCapsule", OverlapCapsule);
        L.RegFunction("OverlapSphere", OverlapSphere);
        L.RegFunction("Simulate", Simulate);
        L.RegFunction("SyncTransforms", SyncTransforms);
        L.RegFunction("ComputePenetration", ComputePenetration);
        L.RegFunction("ClosestPoint", ClosestPoint);
        L.RegFunction("OverlapSphereNonAlloc", OverlapSphereNonAlloc);
        L.RegFunction("CheckSphere", CheckSphere);
        L.RegFunction("CapsuleCastNonAlloc", CapsuleCastNonAlloc);
        L.RegFunction("SphereCastNonAlloc", SphereCastNonAlloc);
        L.RegFunction("CheckCapsule", CheckCapsule);
        L.RegFunction("CheckBox", CheckBox);
        L.RegFunction("OverlapBox", OverlapBox);
        L.RegFunction("OverlapBoxNonAlloc", OverlapBoxNonAlloc);
        L.RegFunction("BoxCastNonAlloc", BoxCastNonAlloc);
        L.RegFunction("BoxCastAll", BoxCastAll);
        L.RegFunction("OverlapCapsuleNonAlloc", OverlapCapsuleNonAlloc);
        L.RegFunction("RebuildBroadphaseRegions", RebuildBroadphaseRegions);
        L.RegFunction("BakeMesh", BakeMesh);
        L.RegConstant("IgnoreRaycastLayer", 4);
        L.RegConstant("DefaultRaycastLayers", -5);
        L.RegConstant("AllLayers", -1);
        L.RegVar("gravity", get_gravity, set_gravity);
        L.RegVar("defaultContactOffset", get_defaultContactOffset, set_defaultContactOffset);
        L.RegVar("sleepThreshold", get_sleepThreshold, set_sleepThreshold);
        L.RegVar("queriesHitTriggers", get_queriesHitTriggers, set_queriesHitTriggers);
        L.RegVar("queriesHitBackfaces", get_queriesHitBackfaces, set_queriesHitBackfaces);
        L.RegVar("bounceThreshold", get_bounceThreshold, set_bounceThreshold);
        L.RegVar("defaultSolverIterations", get_defaultSolverIterations, set_defaultSolverIterations);
        L.RegVar("defaultSolverVelocityIterations", get_defaultSolverVelocityIterations, set_defaultSolverVelocityIterations);
        L.RegVar("defaultMaxAngularSpeed", get_defaultMaxAngularSpeed, set_defaultMaxAngularSpeed);
        L.RegVar("defaultPhysicsScene", get_defaultPhysicsScene, null);
        L.RegVar("autoSimulation", get_autoSimulation, set_autoSimulation);
        L.RegVar("autoSyncTransforms", get_autoSyncTransforms, set_autoSyncTransforms);
        L.RegVar("reuseCollisionCallbacks", get_reuseCollisionCallbacks, set_reuseCollisionCallbacks);
        L.RegVar("interCollisionDistance", get_interCollisionDistance, set_interCollisionDistance);
        L.RegVar("interCollisionStiffness", get_interCollisionStiffness, set_interCollisionStiffness);
        L.RegVar("interCollisionSettingsToggle", get_interCollisionSettingsToggle, set_interCollisionSettingsToggle);
        L.RegVar("clothGravity", get_clothGravity, set_clothGravity);
        L.EndStaticLibs();
    }

    // RVA: 0x27A8448
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IgnoreCollision(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Physics.IgnoreCollision((Collider)ToLua.CheckObject<Collider>(L, 1), (Collider)ToLua.CheckObject<Collider>(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Physics.IgnoreCollision((Collider)ToLua.CheckObject<Collider>(L, 1), (Collider)ToLua.CheckObject<Collider>(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.IgnoreCollision");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27A87C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IgnoreLayerCollision(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Physics.IgnoreLayerCollision((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Physics.IgnoreLayerCollision((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.IgnoreLayerCollision");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27A8A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIgnoreLayerCollision(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, Physics.GetIgnoreLayerCollision((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27A8BC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetIgnoreCollision(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, Physics.GetIgnoreCollision((Collider)ToLua.CheckObject<Collider>(L, 1), (Collider)ToLua.CheckObject<Collider>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27A8DDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Raycast(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToRay(L, 1)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, Vector3, float, int, QueryTriggerInteraction>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (QueryTriggerInteraction)ToLua.ToObject(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Ray, float, int>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, float, int, QueryTriggerInteraction>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (QueryTriggerInteraction)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Ray, float>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 6)
            {
                bool ok = Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), out RaycastHit output, (float)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (QueryTriggerInteraction)ToLua.CheckObject(L, 6, typeof(QueryTriggerInteraction)));
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            if (count == 5 && TypeChecker.CheckTypes<Ray, LuaOut<RaycastHit>, float, int, QueryTriggerInteraction>(L, 1))
            {
                bool ok = Physics.Raycast(ToLua.ToRay(L, 1), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (QueryTriggerInteraction)ToLua.ToObject(L, 5));
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3, Vector3, float>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, Vector3, float, int>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Vector3, Vector3>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, Vector3, LuaOut<RaycastHit>, float, int>(L, 1))
            {
                bool ok = Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5));
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<Ray, LuaOut<RaycastHit>, float>(L, 1))
            {
                bool ok = Physics.Raycast(ToLua.ToRay(L, 1), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 3));
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, LuaOut<RaycastHit>, float, int>(L, 1))
            {
                bool ok = Physics.Raycast(ToLua.ToRay(L, 1), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            if (count == 2 && TypeChecker.CheckTypes<Ray, LuaOut<RaycastHit>>(L, 1))
            {
                bool ok = Physics.Raycast(ToLua.ToRay(L, 1), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3, Vector3, LuaOut<RaycastHit>>(L, 1))
            {
                bool ok = Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, Vector3, LuaOut<RaycastHit>, float>(L, 1))
            {
                bool ok = Physics.Raycast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 4));
                LuaDLL.lua_pushboolean(L, ok);
                if (ok) ToLua.Push(L, output);
                else LuaDLL.lua_pushnil(L);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.Raycast");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27AA544
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Linecast(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushboolean(L, Physics.Linecast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<int, QueryTriggerInteraction>(L, 3))
            {
                LuaDLL.lua_pushboolean(L, Physics.Linecast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (QueryTriggerInteraction)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 5)
            {
                bool ok = Physics.Linecast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), out RaycastHit output, (int)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction)));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<int>(L, 3))
            {
                LuaDLL.lua_pushboolean(L, Physics.Linecast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<LuaOut<RaycastHit>, int>(L, 3))
            {
                bool ok = Physics.Linecast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), out RaycastHit output, (int)LuaDLL.lua_tonumber(L, 4));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<LuaOut<RaycastHit>>(L, 3))
            {
                bool ok = Physics.Linecast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.Linecast");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27AAE18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CapsuleCast(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                LuaDLL.lua_pushboolean(L, Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4)));
                return 1;
            }
            if (count == 8)
            {
                bool ok = Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), out RaycastHit output, (float)LuaDLL.luaL_checknumber(L, 6), (int)LuaDLL.luaL_checknumber(L, 7), (QueryTriggerInteraction)ToLua.CheckObject(L, 8, typeof(QueryTriggerInteraction)));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 6 && TypeChecker.CheckTypes<float, int>(L, 5))
            {
                LuaDLL.lua_pushboolean(L, Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (int)LuaDLL.lua_tonumber(L, 6)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<float, int, QueryTriggerInteraction>(L, 5))
            {
                LuaDLL.lua_pushboolean(L, Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (int)LuaDLL.lua_tonumber(L, 6), (QueryTriggerInteraction)ToLua.ToObject(L, 7)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<float>(L, 5))
            {
                LuaDLL.lua_pushboolean(L, Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<LuaOut<RaycastHit>, float>(L, 5))
            {
                bool ok = Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 6));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 7 && TypeChecker.CheckTypes<LuaOut<RaycastHit>, float, int>(L, 5))
            {
                bool ok = Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 6), (int)LuaDLL.lua_tonumber(L, 7));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 5 && TypeChecker.CheckTypes<LuaOut<RaycastHit>>(L, 5))
            {
                bool ok = Physics.CapsuleCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.CapsuleCast");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27ABC1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SphereCast(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushboolean(L, Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Ray, float, LuaOut<RaycastHit>, float, int, QueryTriggerInteraction>(L, 1))
            {
                bool ok = Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (QueryTriggerInteraction)ToLua.ToObject(L, 6));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, float, float, int>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Ray, float, float, int, QueryTriggerInteraction>(L, 1))
            {
                LuaDLL.lua_pushboolean(L, Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (QueryTriggerInteraction)ToLua.ToObject(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                LuaDLL.lua_pushboolean(L, Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 7)
            {
                bool ok = Physics.SphereCast(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output, (float)LuaDLL.luaL_checknumber(L, 5), (int)LuaDLL.luaL_checknumber(L, 6), (QueryTriggerInteraction)ToLua.CheckObject(L, 7, typeof(QueryTriggerInteraction)));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, float, Vector3, LuaOut<RaycastHit>, float, int>(L, 1))
            {
                bool ok = Physics.SphereCast(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 5), (int)LuaDLL.lua_tonumber(L, 6));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, float, LuaOut<RaycastHit>, float>(L, 1))
            {
                bool ok = Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 4));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 5 && TypeChecker.CheckTypes<Ray, float, LuaOut<RaycastHit>, float, int>(L, 1))
            {
                bool ok = Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 3 && TypeChecker.CheckTypes<LuaOut<RaycastHit>>(L, 3))
            {
                bool ok = Physics.SphereCast(ToLua.ToRay(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, float, Vector3, LuaOut<RaycastHit>>(L, 1))
            {
                bool ok = Physics.SphereCast(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, float, Vector3, LuaOut<RaycastHit>, float>(L, 1))
            {
                bool ok = Physics.SphereCast(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output, (float)LuaDLL.lua_tonumber(L, 5));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.SphereCast");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27ACD54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BoxCast(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                LuaDLL.lua_pushboolean(L, Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<Quaternion, float, int, QueryTriggerInteraction>(L, 4))
            {
                LuaDLL.lua_pushboolean(L, Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (int)LuaDLL.lua_tonumber(L, 6), (QueryTriggerInteraction)ToLua.ToObject(L, 7)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Quaternion, float>(L, 4))
            {
                LuaDLL.lua_pushboolean(L, Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Quaternion, float, int>(L, 4))
            {
                LuaDLL.lua_pushboolean(L, Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (int)LuaDLL.lua_tonumber(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Quaternion>(L, 4))
            {
                LuaDLL.lua_pushboolean(L, Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4)));
                return 1;
            }
            if (count == 8)
            {
                bool ok = Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output, ToLua.ToQuaternion(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (int)LuaDLL.luaL_checknumber(L, 7), (QueryTriggerInteraction)ToLua.CheckObject(L, 8, typeof(QueryTriggerInteraction)));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 7 && TypeChecker.CheckTypes<LuaOut<RaycastHit>, Quaternion, float, int>(L, 4))
            {
                bool ok = Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output, ToLua.ToQuaternion(L, 5), (float)LuaDLL.lua_tonumber(L, 6), (int)LuaDLL.lua_tonumber(L, 7));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 5 && TypeChecker.CheckTypes<LuaOut<RaycastHit>, Quaternion>(L, 4))
            {
                bool ok = Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output, ToLua.ToQuaternion(L, 5));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 6 && TypeChecker.CheckTypes<LuaOut<RaycastHit>, Quaternion, float>(L, 4))
            {
                bool ok = Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output, ToLua.ToQuaternion(L, 5), (float)LuaDLL.lua_tonumber(L, 6));
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            if (count == 4 && TypeChecker.CheckTypes<LuaOut<RaycastHit>>(L, 4))
            {
                bool ok = Physics.BoxCast(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), out RaycastHit output);
                LuaDLL.lua_pushboolean(L, ok);
                ToLua.Push(L, output);
                return 2;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.BoxCast");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27ADE4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RaycastAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 1)
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToRay(L, 1)));
                return 1;
            }
            if (count == 5)
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Ray, float, int>(L, 1))
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, float, int, QueryTriggerInteraction>(L, 1))
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (QueryTriggerInteraction)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Ray, float>(L, 1))
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3, Vector3, float>(L, 1))
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, Vector3, float, int>(L, 1))
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<Vector3, Vector3>(L, 1))
            {
                ToLua.Push(L, Physics.RaycastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.RaycastAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27AE834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RaycastNonAlloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToRay(L, 1), ToLua.CheckStructArray<RaycastHit>(L, 2)));
                return 1;
            }
            if (count == 6)
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.CheckStructArray<RaycastHit>(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (QueryTriggerInteraction)ToLua.CheckObject(L, 6, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, RaycastHit[], float, int>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToRay(L, 1), ToLua.ToStructArray<RaycastHit>(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Ray, RaycastHit[], float, int, QueryTriggerInteraction>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToRay(L, 1), ToLua.ToStructArray<RaycastHit>(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (QueryTriggerInteraction)ToLua.ToObject(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Ray, RaycastHit[], float>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToRay(L, 1), ToLua.ToStructArray<RaycastHit>(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, Vector3, RaycastHit[], float>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToStructArray<RaycastHit>(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, Vector3, RaycastHit[], float, int>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToStructArray<RaycastHit>(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3, Vector3, RaycastHit[]>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.RaycastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToStructArray<RaycastHit>(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.RaycastNonAlloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27AF374
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CapsuleCastAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                ToLua.Push(L, Physics.CapsuleCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4)));
                return 1;
            }
            if (count == 6)
            {
                ToLua.Push(L, Physics.CapsuleCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (int)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            if (count == 7)
            {
                ToLua.Push(L, Physics.CapsuleCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (int)LuaDLL.luaL_checknumber(L, 6), (QueryTriggerInteraction)ToLua.CheckObject(L, 7, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 5)
            {
                ToLua.Push(L, Physics.CapsuleCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.CapsuleCastAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27AFA50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SphereCastAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToRay(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6)
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (QueryTriggerInteraction)ToLua.CheckObject(L, 6, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, float, float, int>(L, 1))
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Ray, float, float, int, QueryTriggerInteraction>(L, 1))
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (QueryTriggerInteraction)ToLua.ToObject(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Ray, float, float>(L, 1))
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, float, Vector3, float>(L, 1))
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, float, Vector3, float, int>(L, 1))
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3, float, Vector3>(L, 1))
            {
                ToLua.Push(L, Physics.SphereCastAll(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.SphereCastAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B0550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverlapCapsule(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                ToLua.Push(L, Physics.OverlapCapsule(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 4)
            {
                ToLua.Push(L, Physics.OverlapCapsule(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                ToLua.Push(L, Physics.OverlapCapsule(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.OverlapCapsule");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B0A38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverlapSphere(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                ToLua.Push(L, Physics.OverlapSphere(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (QueryTriggerInteraction)ToLua.CheckObject(L, 4, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 3)
            {
                ToLua.Push(L, Physics.OverlapSphere(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                ToLua.Push(L, Physics.OverlapSphere(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.OverlapSphere");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B0E90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Simulate(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Physics.Simulate((float)LuaDLL.luaL_checknumber(L, 1));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B0FF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SyncTransforms(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            Physics.SyncTransforms();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B1124
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ComputePenetration(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 8);
            bool ok = Physics.ComputePenetration((Collider)ToLua.CheckObject<Collider>(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (Collider)ToLua.CheckObject<Collider>(L, 4), ToLua.ToVector3(L, 5), ToLua.ToQuaternion(L, 6), out Vector3 output, out float distance);
            LuaDLL.lua_pushboolean(L, ok);
            ToLua.Push(L, output);
            LuaDLL.lua_pushnumber(L, distance);
            return 3;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B144C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClosestPoint(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ToLua.Push(L, Physics.ClosestPoint(ToLua.ToVector3(L, 1), (Collider)ToLua.CheckObject<Collider>(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B1694
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverlapSphereNonAlloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapSphereNonAlloc(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckObjectArray<Collider>(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapSphereNonAlloc(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckObjectArray<Collider>(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapSphereNonAlloc(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckObjectArray<Collider>(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.OverlapSphereNonAlloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B1B4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckSphere(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckSphere(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3), (QueryTriggerInteraction)ToLua.CheckObject(L, 4, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckSphere(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), (int)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckSphere(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.CheckSphere");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B1FA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CapsuleCastNonAlloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, Physics.CapsuleCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), ToLua.CheckStructArray<RaycastHit>(L, 5)));
                return 1;
            }
            if (count == 7)
            {
                LuaDLL.lua_pushinteger(L, Physics.CapsuleCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), ToLua.CheckStructArray<RaycastHit>(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (int)LuaDLL.luaL_checknumber(L, 7)));
                return 1;
            }
            if (count == 8)
            {
                LuaDLL.lua_pushinteger(L, Physics.CapsuleCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), ToLua.CheckStructArray<RaycastHit>(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (int)LuaDLL.luaL_checknumber(L, 7), (QueryTriggerInteraction)ToLua.CheckObject(L, 8, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 6)
            {
                LuaDLL.lua_pushinteger(L, Physics.CapsuleCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.ToVector3(L, 4), ToLua.CheckStructArray<RaycastHit>(L, 5), (float)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.CapsuleCastNonAlloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B2718
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SphereCastNonAlloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToRay(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), ToLua.CheckStructArray<RaycastHit>(L, 3)));
                return 1;
            }
            if (count == 7)
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToVector3(L, 1), (float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), ToLua.CheckStructArray<RaycastHit>(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (int)LuaDLL.luaL_checknumber(L, 6), (QueryTriggerInteraction)ToLua.CheckObject(L, 7, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Ray, float, RaycastHit[], float, int>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToStructArray<RaycastHit>(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Ray, float, RaycastHit[], float, int, QueryTriggerInteraction>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToStructArray<RaycastHit>(L, 3), (float)LuaDLL.lua_tonumber(L, 4), (int)LuaDLL.lua_tonumber(L, 5), (QueryTriggerInteraction)ToLua.ToObject(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Ray, float, RaycastHit[], float>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToRay(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToStructArray<RaycastHit>(L, 3), (float)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, float, Vector3, RaycastHit[], float>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), ToLua.ToStructArray<RaycastHit>(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, float, Vector3, RaycastHit[], float, int>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), ToLua.ToStructArray<RaycastHit>(L, 4), (float)LuaDLL.lua_tonumber(L, 5), (int)LuaDLL.lua_tonumber(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, float, Vector3, RaycastHit[]>(L, 1))
            {
                LuaDLL.lua_pushinteger(L, Physics.SphereCastNonAlloc(ToLua.ToVector3(L, 1), (float)LuaDLL.lua_tonumber(L, 2), ToLua.ToVector3(L, 3), ToLua.ToStructArray<RaycastHit>(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.SphereCastNonAlloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B333C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckCapsule(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckCapsule(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 4)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckCapsule(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckCapsule(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.CheckCapsule");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B3824
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CheckBox(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2)));
                return 1;
            }
            if (count == 4)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 5)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 3)
            {
                LuaDLL.lua_pushboolean(L, Physics.CheckBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.CheckBox");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B3DF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverlapBox(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ToLua.Push(L, Physics.OverlapBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2)));
                return 1;
            }
            if (count == 4)
            {
                ToLua.Push(L, Physics.OverlapBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 5)
            {
                ToLua.Push(L, Physics.OverlapBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (QueryTriggerInteraction)ToLua.CheckObject(L, 5, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 3)
            {
                ToLua.Push(L, Physics.OverlapBox(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.OverlapBox");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B438C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverlapBoxNonAlloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapBoxNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.CheckObjectArray<Collider>(L, 3)));
                return 1;
            }
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapBoxNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.CheckObjectArray<Collider>(L, 3), ToLua.ToQuaternion(L, 4), (int)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 6)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapBoxNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.CheckObjectArray<Collider>(L, 3), ToLua.ToQuaternion(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (QueryTriggerInteraction)ToLua.CheckObject(L, 6, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapBoxNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.CheckObjectArray<Collider>(L, 3), ToLua.ToQuaternion(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.OverlapBoxNonAlloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B49E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BoxCastNonAlloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, Physics.BoxCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.CheckStructArray<RaycastHit>(L, 4)));
                return 1;
            }
            if (count == 8)
            {
                LuaDLL.lua_pushinteger(L, Physics.BoxCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.CheckStructArray<RaycastHit>(L, 4), ToLua.ToQuaternion(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (int)LuaDLL.luaL_checknumber(L, 7), (QueryTriggerInteraction)ToLua.CheckObject(L, 8, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 6)
            {
                LuaDLL.lua_pushinteger(L, Physics.BoxCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.CheckStructArray<RaycastHit>(L, 4), ToLua.ToQuaternion(L, 5), (float)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            if (count == 7)
            {
                LuaDLL.lua_pushinteger(L, Physics.BoxCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.CheckStructArray<RaycastHit>(L, 4), ToLua.ToQuaternion(L, 5), (float)LuaDLL.luaL_checknumber(L, 6), (int)LuaDLL.luaL_checknumber(L, 7)));
                return 1;
            }
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, Physics.BoxCastNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.CheckStructArray<RaycastHit>(L, 4), ToLua.ToQuaternion(L, 5)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.BoxCastNonAlloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B52A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BoxCastAll(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ToLua.Push(L, Physics.BoxCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            if (count == 7)
            {
                ToLua.Push(L, Physics.BoxCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (int)LuaDLL.luaL_checknumber(L, 6), (QueryTriggerInteraction)ToLua.CheckObject(L, 7, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 5)
            {
                ToLua.Push(L, Physics.BoxCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 6)
            {
                ToLua.Push(L, Physics.BoxCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), (int)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            if (count == 4)
            {
                ToLua.Push(L, Physics.BoxCastAll(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), ToLua.ToQuaternion(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.BoxCastAll");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B5A6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OverlapCapsuleNonAlloc(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 6)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapCapsuleNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.CheckObjectArray<Collider>(L, 4), (int)LuaDLL.luaL_checknumber(L, 5), (QueryTriggerInteraction)ToLua.CheckObject(L, 6, typeof(QueryTriggerInteraction))));
                return 1;
            }
            if (count == 5)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapCapsuleNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.CheckObjectArray<Collider>(L, 4), (int)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                LuaDLL.lua_pushinteger(L, Physics.OverlapCapsuleNonAlloc(ToLua.ToVector3(L, 1), ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), ToLua.CheckObjectArray<Collider>(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Physics.OverlapCapsuleNonAlloc");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B5FB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RebuildBroadphaseRegions(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Physics.RebuildBroadphaseRegions(ToLua.ToBounds(L, 1), (int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B614C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BakeMesh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Physics.BakeMesh((int)LuaDLL.luaL_checknumber(L, 1), LuaDLL.luaL_checkboolean(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B62E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_gravity(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Physics.gravity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B643C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultContactOffset(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, Physics.defaultContactOffset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B6578
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sleepThreshold(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, Physics.sleepThreshold);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B66B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_queriesHitTriggers(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Physics.queriesHitTriggers);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B67E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_queriesHitBackfaces(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Physics.queriesHitBackfaces);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B6914
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bounceThreshold(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, Physics.bounceThreshold);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B6A50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultSolverIterations(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, Physics.defaultSolverIterations);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B6B80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultSolverVelocityIterations(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushinteger(L, Physics.defaultSolverVelocityIterations);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B6CB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultMaxAngularSpeed(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, Physics.defaultMaxAngularSpeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B6DEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultPhysicsScene(IntPtr L)
    {
        try
        {
            ToLua.PushValue(L, Physics.defaultPhysicsScene);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B6F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoSimulation(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Physics.autoSimulation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B7054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_autoSyncTransforms(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Physics.autoSyncTransforms);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B7184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_reuseCollisionCallbacks(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Physics.reuseCollisionCallbacks);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B72B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_interCollisionDistance(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, Physics.interCollisionDistance);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B73F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_interCollisionStiffness(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushnumber(L, Physics.interCollisionStiffness);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B752C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_interCollisionSettingsToggle(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, Physics.interCollisionSettingsToggle);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B765C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_clothGravity(IntPtr L)
    {
        try
        {
            ToLua.Push(L, Physics.clothGravity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B77B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_gravity(IntPtr L)
    {
        try
        {
            Physics.gravity = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B78E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultContactOffset(IntPtr L)
    {
        try
        {
            Physics.defaultContactOffset = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B7A18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sleepThreshold(IntPtr L)
    {
        try
        {
            Physics.sleepThreshold = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B7B4C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_queriesHitTriggers(IntPtr L)
    {
        try
        {
            Physics.queriesHitTriggers = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B7C80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_queriesHitBackfaces(IntPtr L)
    {
        try
        {
            Physics.queriesHitBackfaces = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B7DB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bounceThreshold(IntPtr L)
    {
        try
        {
            Physics.bounceThreshold = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B7EE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultSolverIterations(IntPtr L)
    {
        try
        {
            Physics.defaultSolverIterations = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B801C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultSolverVelocityIterations(IntPtr L)
    {
        try
        {
            Physics.defaultSolverVelocityIterations = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B8150
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_defaultMaxAngularSpeed(IntPtr L)
    {
        try
        {
            Physics.defaultMaxAngularSpeed = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B8284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoSimulation(IntPtr L)
    {
        try
        {
            Physics.autoSimulation = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B83B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_autoSyncTransforms(IntPtr L)
    {
        try
        {
            Physics.autoSyncTransforms = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B84EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_reuseCollisionCallbacks(IntPtr L)
    {
        try
        {
            Physics.reuseCollisionCallbacks = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B8620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_interCollisionDistance(IntPtr L)
    {
        try
        {
            Physics.interCollisionDistance = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B8754
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_interCollisionStiffness(IntPtr L)
    {
        try
        {
            Physics.interCollisionStiffness = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B8888
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_interCollisionSettingsToggle(IntPtr L)
    {
        try
        {
            Physics.interCollisionSettingsToggle = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B89BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_clothGravity(IntPtr L)
    {
        try
        {
            Physics.clothGravity = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x27B9A7C
    public UnityEngine_PhysicsWrap() { }
}
