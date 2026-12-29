using System;
using LuaInterface;
using UnityEngine;
using System.Collections.Generic;
using Unity.Collections;

public class UnityEngine_ParticleSystemWrap
{
    // RVA: 0x2331D34
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ParticleSystem), typeof(Component), null);
        L.RegFunction("SetParticles", SetParticles);
        L.RegFunction("GetParticles", GetParticles);
        L.RegFunction("SetCustomParticleData", SetCustomParticleData);
        L.RegFunction("GetCustomParticleData", GetCustomParticleData);
        L.RegFunction("GetPlaybackState", GetPlaybackState);
        L.RegFunction("SetPlaybackState", SetPlaybackState);
        L.RegFunction("GetTrails", GetTrails);
        L.RegFunction("SetTrails", SetTrails);
        L.RegFunction("Simulate", Simulate);
        L.RegFunction("Play", Play);
        L.RegFunction("Pause", Pause);
        L.RegFunction("Stop", Stop);
        L.RegFunction("Clear", Clear);
        L.RegFunction("IsAlive", IsAlive);
        L.RegFunction("Emit", Emit);
        L.RegFunction("TriggerSubEmitter", TriggerSubEmitter);
        L.RegFunction("ResetPreMappedBufferMemory", ResetPreMappedBufferMemory);
        L.RegFunction("SetMaximumPreMappedBufferCounts", SetMaximumPreMappedBufferCounts);
        L.RegFunction("New", _CreateUnityEngine_ParticleSystem);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("isPlaying", get_isPlaying, null);
        L.RegVar("isEmitting", get_isEmitting, null);
        L.RegVar("isStopped", get_isStopped, null);
        L.RegVar("isPaused", get_isPaused, null);
        L.RegVar("particleCount", get_particleCount, null);
        L.RegVar("time", get_time, set_time);
        L.RegVar("randomSeed", get_randomSeed, set_randomSeed);
        L.RegVar("useAutoRandomSeed", get_useAutoRandomSeed, set_useAutoRandomSeed);
        L.RegVar("proceduralSimulationSupported", get_proceduralSimulationSupported, null);
        L.RegVar("main", get_main, null);
        L.RegVar("emission", get_emission, null);
        L.RegVar("shape", get_shape, null);
        L.RegVar("velocityOverLifetime", get_velocityOverLifetime, null);
        L.RegVar("limitVelocityOverLifetime", get_limitVelocityOverLifetime, null);
        L.RegVar("inheritVelocity", get_inheritVelocity, null);
        L.RegVar("forceOverLifetime", get_forceOverLifetime, null);
        L.RegVar("colorOverLifetime", get_colorOverLifetime, null);
        L.RegVar("colorBySpeed", get_colorBySpeed, null);
        L.RegVar("sizeOverLifetime", get_sizeOverLifetime, null);
        L.RegVar("sizeBySpeed", get_sizeBySpeed, null);
        L.RegVar("rotationOverLifetime", get_rotationOverLifetime, null);
        L.RegVar("rotationBySpeed", get_rotationBySpeed, null);
        L.RegVar("externalForces", get_externalForces, null);
        L.RegVar("noise", get_noise, null);
        L.RegVar("collision", get_collision, null);
        L.RegVar("trigger", get_trigger, null);
        L.RegVar("textureSheetAnimation", get_textureSheetAnimation, null);
        L.RegVar("lights", get_lights, null);
        L.RegVar("trails", get_trails, null);
        L.RegVar("customData", get_customData, null);
        L.EndClass();
    }

    // RVA: 0x2329CEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_ParticleSystem(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.ParticleSystem.New");
            ToLua.PushSealed(L, new ParticleSystem());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2329EAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetParticles(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<ParticleSystem.Particle[], int, int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.SetParticles(ToLua.ToStructArray<ParticleSystem.Particle>(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<ParticleSystem.Particle[], int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.SetParticles(ToLua.ToStructArray<ParticleSystem.Particle>(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<ParticleSystem.Particle[]>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.SetParticles(ToLua.ToStructArray<ParticleSystem.Particle>(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<NativeArray<ParticleSystem.Particle>, int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.SetParticles(StackTraits<NativeArray<ParticleSystem.Particle>>.To(L, 2), (int)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<NativeArray<ParticleSystem.Particle>>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.SetParticles(StackTraits<NativeArray<ParticleSystem.Particle>>.To(L, 2));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<NativeArray<ParticleSystem.Particle>, int, int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.SetParticles(StackTraits<NativeArray<ParticleSystem.Particle>>.To(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.SetParticles");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232A8B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetParticles(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4 && TypeChecker.CheckTypes<ParticleSystem.Particle[], int, int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushinteger(L, target.GetParticles(ToLua.ToStructArray<ParticleSystem.Particle>(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<ParticleSystem.Particle[], int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushinteger(L, target.GetParticles(ToLua.ToStructArray<ParticleSystem.Particle>(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<ParticleSystem.Particle[]>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushinteger(L, target.GetParticles(ToLua.ToStructArray<ParticleSystem.Particle>(L, 2)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<NativeArray<ParticleSystem.Particle>, int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushinteger(L, target.GetParticles(StackTraits<NativeArray<ParticleSystem.Particle>>.To(L, 2), (int)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 2 && TypeChecker.CheckTypes<NativeArray<ParticleSystem.Particle>>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushinteger(L, target.GetParticles(StackTraits<NativeArray<ParticleSystem.Particle>>.To(L, 2)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<NativeArray<ParticleSystem.Particle>, int, int>(L, 2))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushinteger(L, target.GetParticles(StackTraits<NativeArray<ParticleSystem.Particle>>.To(L, 2), (int)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.GetParticles");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232B38C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCustomParticleData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
            target.SetCustomParticleData((List<Vector4>)ToLua.CheckObject(L, 2, typeof(List<Vector4>)), (ParticleSystemCustomData)ToLua.CheckObject(L, 3, typeof(ParticleSystemCustomData)));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232B620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCustomParticleData(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
            LuaDLL.lua_pushinteger(L, target.GetCustomParticleData((List<Vector4>)ToLua.CheckObject(L, 2, typeof(List<Vector4>)), (ParticleSystemCustomData)ToLua.CheckObject(L, 3, typeof(ParticleSystemCustomData))));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232B8F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPlaybackState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
            ToLua.PushValue(L, target.GetPlaybackState());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232BAD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPlaybackState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
            target.SetPlaybackState(StackTraits<ParticleSystem.PlaybackState>.Check(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232BD04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetTrails(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
            ToLua.PushValue(L, target.GetTrails());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232BEE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetTrails(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
            target.SetTrails(StackTraits<ParticleSystem.Trails>.Check(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232C11C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Simulate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Simulate((float)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            if (count == 4)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Simulate((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3), LuaDLL.luaL_checkboolean(L, 4));
                return 0;
            }
            if (count == 5)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Simulate((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3), LuaDLL.luaL_checkboolean(L, 4), LuaDLL.luaL_checkboolean(L, 5));
                return 0;
            }
            if (count == 3)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Simulate((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.Simulate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232C710
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Play(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Play();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.Play");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232CA18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Pause(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Pause(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Pause();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.Pause");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232CD20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Stop(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Stop(LuaDLL.luaL_checkboolean(L, 2), (ParticleSystemStopBehavior)ToLua.CheckObject(L, 3, typeof(ParticleSystemStopBehavior)));
                return 0;
            }
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Stop(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Stop();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.Stop");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232D180
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Clear(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Clear(LuaDLL.luaL_checkboolean(L, 2));
                return 0;
            }
            if (count == 1)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Clear();
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.Clear");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232D488
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsAlive(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushboolean(L, target.IsAlive(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                LuaDLL.lua_pushboolean(L, target.IsAlive());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.IsAlive");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232D7DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Emit(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Emit(StackTraits<ParticleSystem.EmitParams>.Check(L, 2), (int)LuaDLL.luaL_checknumber(L, 3));
                return 0;
            }
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.Emit((int)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.Emit");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232DBD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TriggerSubEmitter(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<ParticleSystem.Particle>(L, 3))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                int index = (int)LuaDLL.luaL_checknumber(L, 2);
                ParticleSystem.Particle particle = StackTraits<ParticleSystem.Particle>.To(L, 3);
                target.TriggerSubEmitter(index, ref particle);
                ToLua.PushValue(L, particle);
                return 1;
            }
            if (count == 2)
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.TriggerSubEmitter((int)LuaDLL.luaL_checknumber(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<List<ParticleSystem.Particle>>(L, 3))
            {
                ParticleSystem target = (ParticleSystem)ToLua.CheckObject(L, 1, typeof(ParticleSystem));
                target.TriggerSubEmitter((int)LuaDLL.luaL_checknumber(L, 2), (List<ParticleSystem.Particle>)ToLua.ToObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.ParticleSystem.TriggerSubEmitter");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232E1A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetPreMappedBufferMemory(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            ParticleSystem.ResetPreMappedBufferMemory();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232E2D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaximumPreMappedBufferCounts(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ParticleSystem.SetMaximumPreMappedBufferCounts((int)LuaDLL.luaL_checknumber(L, 1), (int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x232E468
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

    // RVA: 0x232E6AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPlaying(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ParticleSystem)obj).isPlaying);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPlaying on a nil value"); }
    }

    // RVA: 0x232E864
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isEmitting(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ParticleSystem)obj).isEmitting);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isEmitting on a nil value"); }
    }

    // RVA: 0x232EA1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isStopped(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ParticleSystem)obj).isStopped);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isStopped on a nil value"); }
    }

    // RVA: 0x232EBD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isPaused(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ParticleSystem)obj).isPaused);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index isPaused on a nil value"); }
    }

    // RVA: 0x232ED8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_particleCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((ParticleSystem)obj).particleCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index particleCount on a nil value"); }
    }

    // RVA: 0x232EF44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ParticleSystem)obj).time);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x232F108
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_randomSeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((ParticleSystem)obj).randomSeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index randomSeed on a nil value"); }
    }

    // RVA: 0x232F2C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useAutoRandomSeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ParticleSystem)obj).useAutoRandomSeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useAutoRandomSeed on a nil value"); }
    }

    // RVA: 0x232F478
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_proceduralSimulationSupported(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ParticleSystem)obj).proceduralSimulationSupported);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index proceduralSimulationSupported on a nil value"); }
    }

    // RVA: 0x232F630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_main(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).main);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index main on a nil value"); }
    }

    // RVA: 0x232F7CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_emission(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).emission);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index emission on a nil value"); }
    }

    // RVA: 0x232F968
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_shape(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).shape);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index shape on a nil value"); }
    }

    // RVA: 0x232FB04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_velocityOverLifetime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).velocityOverLifetime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index velocityOverLifetime on a nil value"); }
    }

    // RVA: 0x232FCA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_limitVelocityOverLifetime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).limitVelocityOverLifetime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index limitVelocityOverLifetime on a nil value"); }
    }

    // RVA: 0x232FE3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_inheritVelocity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).inheritVelocity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index inheritVelocity on a nil value"); }
    }

    // RVA: 0x232FFD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forceOverLifetime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).forceOverLifetime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index forceOverLifetime on a nil value"); }
    }

    // RVA: 0x2330174
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_colorOverLifetime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).colorOverLifetime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorOverLifetime on a nil value"); }
    }

    // RVA: 0x2330310
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_colorBySpeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).colorBySpeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index colorBySpeed on a nil value"); }
    }

    // RVA: 0x23304AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sizeOverLifetime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).sizeOverLifetime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sizeOverLifetime on a nil value"); }
    }

    // RVA: 0x2330648
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sizeBySpeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).sizeBySpeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index sizeBySpeed on a nil value"); }
    }

    // RVA: 0x23307E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rotationOverLifetime(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).rotationOverLifetime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rotationOverLifetime on a nil value"); }
    }

    // RVA: 0x2330980
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rotationBySpeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).rotationBySpeed);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rotationBySpeed on a nil value"); }
    }

    // RVA: 0x2330B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_externalForces(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).externalForces);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index externalForces on a nil value"); }
    }

    // RVA: 0x2330CB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_noise(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).noise);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index noise on a nil value"); }
    }

    // RVA: 0x2330E54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_collision(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).collision);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index collision on a nil value"); }
    }

    // RVA: 0x2330FF0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_trigger(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).trigger);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index trigger on a nil value"); }
    }

    // RVA: 0x233118C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textureSheetAnimation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).textureSheetAnimation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index textureSheetAnimation on a nil value"); }
    }

    // RVA: 0x2331328
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lights(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).lights);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lights on a nil value"); }
    }

    // RVA: 0x23314C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_trails(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).trails);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index trails on a nil value"); }
    }

    // RVA: 0x2331660
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_customData(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((ParticleSystem)obj).customData);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index customData on a nil value"); }
    }

    // RVA: 0x23317FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_time(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ParticleSystem)obj).time = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index time on a nil value"); }
    }

    // RVA: 0x23319B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_randomSeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ParticleSystem)obj).randomSeed = (uint)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index randomSeed on a nil value"); }
    }

    // RVA: 0x2331B7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useAutoRandomSeed(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((ParticleSystem)obj).useAutoRandomSeed = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index useAutoRandomSeed on a nil value"); }
    }

    // RVA: 0x2332BA4
    public UnityEngine_ParticleSystemWrap() { }
}
