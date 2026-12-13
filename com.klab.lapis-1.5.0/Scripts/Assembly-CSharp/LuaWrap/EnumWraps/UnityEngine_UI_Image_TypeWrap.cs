// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  tolua 生成的枚举包装：UnityEngine.UI.Image.Type
//  来源：dump_model.json（方法名与 RVA）；模板对照 tolua 1.0.7.392
// =============================================================================

using System;
using LuaInterface;

public class UnityEngine_UI_Image_TypeWrap
{
    // RVA: 0x1D12020
    public static void Register(LuaState L)
    {
        L.BeginEnum(typeof(UnityEngine.UI.Image.Type));
        L.RegVar("Simple", get_Simple, null);
        L.RegVar("Sliced", get_Sliced, null);
        L.RegVar("Tiled", get_Tiled, null);
        L.RegVar("Filled", get_Filled, null);
        L.EndEnum();
        TypeTraits<UnityEngine.UI.Image.Type>.Check = CheckType;
        StackTraits<UnityEngine.UI.Image.Type>.Push = Push;
    }

    // RVA: 0x1D122DC
    private static void Push(IntPtr L, UnityEngine.UI.Image.Type arg)
    {
        ToLua.Push(L, arg);
    }

    // RVA: 0x1D12378
    private static bool CheckType(IntPtr L, int pos)
    {
        return TypeChecker.CheckEnumType(typeof(UnityEngine.UI.Image.Type), L, pos);
    }

    // RVA: 0x1D11CD4
    private static int get_Simple(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.UI.Image.Type.Simple);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D11D70
    private static int get_Sliced(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.UI.Image.Type.Sliced);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D11E10
    private static int get_Tiled(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.UI.Image.Type.Tiled);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D11EB0
    private static int get_Filled(IntPtr L)
    {
        try
        {
            ToLua.Push(L, UnityEngine.UI.Image.Type.Filled);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D11F50
    private static int IntToEnum(IntPtr L)
    {
        try
        {
            UnityEngine.UI.Image.Type e = (UnityEngine.UI.Image.Type)(int)LuaDLL.lua_tonumber(L, 1);
            ToLua.Push(L, e);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1D12434
    public UnityEngine_UI_Image_TypeWrap() : base() { }
}
