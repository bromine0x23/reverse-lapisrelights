// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1730540
using System;
using LuaInterface;

public class UIMoveByAxis_MoveAxisWrap
{
    // RVA: 0x17301B4
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UIMoveByAxis.MoveAxis));
        L.RegVar("X", get_X, null);
        L.RegVar("Y", get_Y, null);
        L.RegFunction("IntToEnum", IntToEnum);
        L.EndEnum();
        TypeTraits<UIMoveByAxis.MoveAxis>.Check = CheckType;
        StackTraits<UIMoveByAxis.MoveAxis>.Push = Push;
    }

    // RVA: 0x17303E8
    private static void Push(IntPtr L, UIMoveByAxis.MoveAxis arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x1730484
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UIMoveByAxis.MoveAxis), L, pos);
    }

    // RVA: 0x172FFA8
    private static int get_X(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UIMoveByAxis.MoveAxis.X);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1730044
    private static int get_Y(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UIMoveByAxis.MoveAxis.Y);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x17300E4
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UIMoveByAxis.MoveAxis e = (UIMoveByAxis.MoveAxis)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1730540
    public UIMoveByAxis_MoveAxisWrap()
    {
    }
}
