// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24DFFC0
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class UnityEngine_XR_ARFoundation_ARSessionOriginWrap
{
    // RVA: 0x24DFD88
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ARSessionOrigin), typeof(MonoBehaviour), null);
        L.RegFunction("MakeContentAppearAt", MakeContentAppearAt);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("camera", get_camera, set_camera);
        L.RegVar("trackablesParent", get_trackablesParent, null);
        L.EndClass();
    }

    // RVA: 0x24DF070
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MakeContentAppearAt(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 4)
            {
                ARSessionOrigin obj = (ARSessionOrigin)ToLua.CheckObject<ARSessionOrigin>(L, 1);
                Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                Vector3 arg1 = ToLua.ToVector3(L, 3);
                Quaternion arg2 = ToLua.ToQuaternion(L, 4);
                obj.MakeContentAppearAt(arg0, arg1, arg2);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 3)
            {
                if (TypeChecker.CheckTypes<Vector3>(L, 3))
                {
                    ARSessionOrigin obj = (ARSessionOrigin)ToLua.CheckObject<ARSessionOrigin>(L, 1);
                    Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                    Vector3 arg1 = ToLua.ToVector3(L, 3);
                    obj.MakeContentAppearAt(arg0, arg1);
                    return 0;
                }
                else if (TypeChecker.CheckTypes<Quaternion>(L, 3))
                {
                    ARSessionOrigin obj = (ARSessionOrigin)ToLua.CheckObject<ARSessionOrigin>(L, 1);
                    Transform arg0 = (Transform)ToLua.CheckObject<Transform>(L, 2);
                    Quaternion arg1 = ToLua.ToQuaternion(L, 3);
                    obj.MakeContentAppearAt(arg0, arg1);
                    return 0;
                }
                else
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.XR.ARFoundation.ARSessionOrigin.MakeContentAppearAt");
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.XR.ARFoundation.ARSessionOrigin.MakeContentAppearAt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24DF5F4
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

    // RVA: 0x24DF838
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_camera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Camera ret = ((ARSessionOrigin)o).camera;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index camera on a nil value"); }
    }

    // RVA: 0x24DF9E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_trackablesParent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Transform ret = ((ARSessionOrigin)o).trackablesParent;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index trackablesParent on a nil value"); }
    }

    // RVA: 0x24DFB80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_camera(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((ARSessionOrigin)o).camera = (Camera)ToLua.CheckObject(L, 2, typeof(Camera));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index camera on a nil value"); }
    }

}
