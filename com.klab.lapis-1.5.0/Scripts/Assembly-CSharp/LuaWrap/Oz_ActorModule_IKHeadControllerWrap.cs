// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz_ActorModule_IKHeadControllerWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_IKHeadControllerWrap
{
    // RVA: 0x209C07C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Oz.ActorModule.IKHeadController),
            typeof(MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("ApplyTimelineLookAtTarget", ApplyTimelineLookAtTarget);
        L.RegFunction("ReleaseTimelineControl", ReleaseTimelineControl);
        L.RegFunction("SetLookAtTarget", SetLookAtTarget);
        L.RegFunction("SetLookAtTargetImmediate", SetLookAtTargetImmediate);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_Target", get_m_Target, set_m_Target);
        L.RegVar("m_TargetWeight", get_m_TargetWeight, set_m_TargetWeight);
        L.RegVar("WeightParts", get_WeightParts, set_WeightParts);
        L.RegVar("m_Weight", get_m_Weight, set_m_Weight);
        L.RegVar("m_WeightVelocity", get_m_WeightVelocity, set_m_WeightVelocity);
        L.RegVar("m_Position", get_m_Position, set_m_Position);
        L.RegVar("m_PositionVelocity", get_m_PositionVelocity, set_m_PositionVelocity);
        L.RegVar("ForwardTarget", get_ForwardTarget, null);
        L.RegVar("TargetPos", get_TargetPos, null);
        L.EndClass();
    }

    // RVA: 0x20994B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            IKHeadController obj =
                (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
            Animator animator =
                (Animator)ToLua.CheckObject<Animator>(L, 2);
            obj.Init(animator);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20996AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyTimelineLookAtTarget(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                IKHeadController obj =
                    (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
                Vector3 position = ToLua.ToVector3(L, 2);
                obj.ApplyTimelineLookAtTarget(position, 1f);
            }
            else if (top == 3)
            {
                IKHeadController obj =
                    (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
                Vector3 position = ToLua.ToVector3(L, 2);
                float weight = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.ApplyTimelineLookAtTarget(position, weight);
            }
            else
            {
                return LuaDLL.luaL_throw(
                    L,
                    "invalid arguments to method: Oz.ActorModule.IKHeadController.ApplyTimelineLookAtTarget");
            }
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20999E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ReleaseTimelineControl(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            IKHeadController obj =
                (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
            obj.ReleaseTimelineControl();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2099B68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLookAtTarget(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                IKHeadController obj =
                    (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                obj.SetLookAtTarget(target, 1f);
            }
            else if (top == 3)
            {
                IKHeadController obj =
                    (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                float weight = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.SetLookAtTarget(target, weight);
            }
            else
            {
                return LuaDLL.luaL_throw(
                    L,
                    "invalid arguments to method: Oz.ActorModule.IKHeadController.SetLookAtTarget");
            }
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2099F04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetLookAtTargetImmediate(IntPtr L)
    {
        try
        {
            int top = LuaDLL.lua_gettop(L);
            if (top == 2)
            {
                IKHeadController obj =
                    (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                obj.SetLookAtTargetImmediate(target, 1f);
            }
            else if (top == 3)
            {
                IKHeadController obj =
                    (IKHeadController)ToLua.CheckObject<IKHeadController>(L, 1);
                Transform target =
                    (Transform)ToLua.CheckObject<Transform>(L, 2);
                float weight = (float)LuaDLL.luaL_checknumber(L, 3);
                obj.SetLookAtTargetImmediate(target, weight);
            }
            else
            {
                return LuaDLL.luaL_throw(
                    L,
                    "invalid arguments to method: Oz.ActorModule.IKHeadController.SetLookAtTargetImmediate");
            }
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209A2A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 =
                (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 =
                (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209A4E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_Target(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((IKHeadController)o).m_Target);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_Target on a nil value");
        }
    }

    // RVA: 0x209A684
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_TargetWeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((IKHeadController)o).m_TargetWeight);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_TargetWeight on a nil value");
        }
    }

    // RVA: 0x209A854
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_WeightParts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((IKHeadController)o).WeightParts);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index WeightParts on a nil value");
        }
    }

    // RVA: 0x209A9F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_Weight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((IKHeadController)o).m_Weight);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_Weight on a nil value");
        }
    }

    // RVA: 0x209ABC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_WeightVelocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((IKHeadController)o).m_WeightVelocity);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_WeightVelocity on a nil value");
        }
    }

    // RVA: 0x209AD98
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_Position(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((IKHeadController)o).m_Position);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_Position on a nil value");
        }
    }

    // RVA: 0x209AF3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_PositionVelocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((IKHeadController)o).m_PositionVelocity);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_PositionVelocity on a nil value");
        }
    }

    // RVA: 0x209B0E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ForwardTarget(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((IKHeadController)o).ForwardTarget);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index ForwardTarget on a nil value");
        }
    }

    // RVA: 0x209B28C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TargetPos(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((IKHeadController)o).TargetPos);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index TargetPos on a nil value");
        }
    }

    // RVA: 0x209B438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_Target(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((IKHeadController)o).m_Target =
                (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_Target on a nil value");
        }
    }

    // RVA: 0x209B620
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_TargetWeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((IKHeadController)o).m_TargetWeight =
                (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_TargetWeight on a nil value");
        }
    }

    // RVA: 0x209B7EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_WeightParts(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((IKHeadController)o).WeightParts = ToLua.ToVector4(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index WeightParts on a nil value");
        }
    }

    // RVA: 0x209B994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_Weight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((IKHeadController)o).m_Weight =
                (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_Weight on a nil value");
        }
    }

    // RVA: 0x209BB60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_WeightVelocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((IKHeadController)o).m_WeightVelocity =
                (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_WeightVelocity on a nil value");
        }
    }

    // RVA: 0x209BD2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_Position(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((IKHeadController)o).m_Position = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_Position on a nil value");
        }
    }

    // RVA: 0x209BED4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_PositionVelocity(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((IKHeadController)o).m_PositionVelocity = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index m_PositionVelocity on a nil value");
        }
    }

    // RVA: 0x209C668
    public Oz_ActorModule_IKHeadControllerWrap()
    {
    }
}
