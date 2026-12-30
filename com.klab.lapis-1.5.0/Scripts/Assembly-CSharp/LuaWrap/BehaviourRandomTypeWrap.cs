// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1999784
using System;
using LuaInterface;

public class BehaviourRandomTypeWrap
{
    // RVA: 0x199932C
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(BehaviourRandomType));
        L.RegVar("RND", get_RND, null);
        L.RegVar("DES", get_DES, null);
        L.RegVar("HLR", get_HLR, null);
        L.RegVar("STG", get_STG, null);
        L.RegVar("TIM", get_TIM, null);
        L.RegFunction("IntToEnum", IntToEnum);
        L.EndEnum();
        TypeTraits<BehaviourRandomType>.Check = CheckType;
        StackTraits<BehaviourRandomType>.Push = Push;
    }

    // RVA: 0x199962C
    private static void Push(IntPtr L, BehaviourRandomType arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x19996C8
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(BehaviourRandomType), L, pos);
    }

    // RVA: 0x1998F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_RND(IntPtr L)
    {
        ToLua.Push(L, BehaviourRandomType.RND);
        return 1;
    }

    // RVA: 0x1998FDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_DES(IntPtr L)
    {
        ToLua.Push(L, BehaviourRandomType.DES);
        return 1;
    }

    // RVA: 0x199907C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_HLR(IntPtr L)
    {
        ToLua.Push(L, BehaviourRandomType.HLR);
        return 1;
    }

    // RVA: 0x199911C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_STG(IntPtr L)
    {
        ToLua.Push(L, BehaviourRandomType.STG);
        return 1;
    }

    // RVA: 0x19991BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_TIM(IntPtr L)
    {
        ToLua.Push(L, BehaviourRandomType.TIM);
        return 1;
    }

    // RVA: 0x199925C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IntToEnum(IntPtr L)
    {
        BehaviourRandomType e = (BehaviourRandomType)(int)LuaDLL.lua_tonumber(L, 1);
        ToLua.Push(L, e);
        return 1;
    }
}
