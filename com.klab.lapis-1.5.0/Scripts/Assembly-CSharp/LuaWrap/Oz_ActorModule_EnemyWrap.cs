// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2090844
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_EnemyWrap
{
    // RVA: 0x20904C4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Enemy), null, null);
        L.RegFunction("Build", Build);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("SetMaterialProperty", SetMaterialProperty);
        L.RegFunction("ClearMaterialPropertyBlock", ClearMaterialPropertyBlock);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ModelSystem", get_ModelSystem, null);
        L.RegVar("MotionSystem", get_MotionSystem, null);
        L.RegVar("Root", get_Root, null);
        L.RegVar("ModelRoot", get_ModelRoot, null);
        L.EndClass();
    }

    // RVA: 0x208F004
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Build(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            string arg0 = ToLua.CheckString(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ScaleSettings arg2 = (ScaleSettings)ToLua.CheckObject<ScaleSettings>(L, 3);
            MotionController arg3 = (MotionController)ToLua.CheckObject<MotionController>(L, 4);
            Enemy arg4 = Enemy.Build(arg0, arg1, arg2, arg3);
            ToLua.Push(L, arg4);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208F2AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Enemy obj = (Enemy)ToLua.CheckObject<Enemy>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208F434
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Enemy obj = (Enemy)ToLua.CheckObject<Enemy>(L, 1);
            obj.Destroy();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208F5BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialProperty(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Enemy obj = (Enemy)ToLua.CheckObject<Enemy>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                float arg1 = (float)LuaDLL.lua_tonumber(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Vector4>(L, 3))
            {
                Enemy obj = (Enemy)ToLua.CheckObject<Enemy>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Vector4 arg1 = ToLua.ToVector4(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Color>(L, 3))
            {
                Enemy obj = (Enemy)ToLua.CheckObject<Enemy>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Color arg1 = ToLua.ToColor(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.Enemy.SetMaterialProperty");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208FA58
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMaterialPropertyBlock(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Enemy obj = (Enemy)ToLua.CheckObject<Enemy>(L, 1);
            obj.ClearMaterialPropertyBlock();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x208FBE0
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

    // RVA: 0x208FE24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ModelSystem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Enemy)o).ModelSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ModelSystem on a nil value"); }
    }

    // RVA: 0x208FFC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MotionSystem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Enemy)o).MotionSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MotionSystem on a nil value"); }
    }

    // RVA: 0x2090164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Root(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Enemy)o).Root);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Root on a nil value"); }
    }

    // RVA: 0x209030C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ModelRoot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Enemy)o).ModelRoot);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ModelRoot on a nil value"); }
    }
}
