// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的包装类（global 命名空间）
//  来源：dump_model.json + IDA ARM64（wrap-batch2.json）
// =============================================================================

using System;
using LuaInterface;

public class UIEmpty4RaycastWrap
{
    // RVA: 0x17207D8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(UIEmpty4Raycast), typeof(UnityEngine.UI.MaskableGraphic), null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1720594
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 = (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 = (UnityEngine.Object)ToLua.ToObject(L, 2);
            bool o = arg0 == arg1;
            LuaDLL.lua_pushboolean(L, o);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1720924
    public UIEmpty4RaycastWrap() : base() { }
}
