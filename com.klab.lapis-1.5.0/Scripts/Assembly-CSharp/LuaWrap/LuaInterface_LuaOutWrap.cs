// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  LuaInterface_LuaOutWrap
//  来源：dump_model.json + IDA ARM64（0x1F8243C / 0x1F821E4）
// =============================================================================

using System;
using LuaInterface;

public class LuaInterface_LuaOutWrap
{
    // RVA: 0x1F8243C
    public static void Register(LuaState L)
    {
        L.BeginPreLoad();
        L.RegFunction("tolua.out", LuaOpen_ToLua_Out);
        L.EndPreLoad();
    }

    // RVA: 0x1F821E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LuaOpen_ToLua_Out(IntPtr L)
    {
        try
        {
            LuaDLL.lua_newtable(L);
            RawSetOutType<int>(L);
            RawSetOutType<uint>(L);
            RawSetOutType<float>(L);
            RawSetOutType<double>(L);
            RawSetOutType<long>(L);
            RawSetOutType<ulong>(L);
            RawSetOutType<byte>(L);
            RawSetOutType<sbyte>(L);
            RawSetOutType<char>(L);
            RawSetOutType<short>(L);
            RawSetOutType<ushort>(L);
            RawSetOutType<bool>(L);
            RawSetOutType<string>(L);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    private static void RawSetOutType<T>(IntPtr L)
    {
        LuaDLL.lua_pushstring(L, TypeTraits<T>.GetTypeName());
        ToLua.PushOut<T>(L, new LuaOut<T>());
        LuaDLL.lua_rawset(L, -3);
    }

    // RVA: 0x1F824E0
    public LuaInterface_LuaOutWrap() { }
}
