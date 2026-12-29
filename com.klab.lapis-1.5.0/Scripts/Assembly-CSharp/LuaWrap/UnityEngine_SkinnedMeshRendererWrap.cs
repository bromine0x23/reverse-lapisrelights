// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x16D8AB8
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_SkinnedMeshRendererWrap
{
    // RVA: 0x16D852C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(SkinnedMeshRenderer), typeof(Renderer), null);
        L.RegFunction("GetBlendShapeWeight", GetBlendShapeWeight);
        L.RegFunction("SetBlendShapeWeight", SetBlendShapeWeight);
        L.RegFunction("BakeMesh", BakeMesh);
        L.RegFunction("New", _CreateUnityEngine_SkinnedMeshRenderer);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("quality", get_quality, set_quality);
        L.RegVar("updateWhenOffscreen", get_updateWhenOffscreen, set_updateWhenOffscreen);
        L.RegVar("forceMatrixRecalculationPerRender", get_forceMatrixRecalculationPerRender, set_forceMatrixRecalculationPerRender);
        L.RegVar("rootBone", get_rootBone, set_rootBone);
        L.RegVar("bones", get_bones, set_bones);
        L.RegVar("sharedMesh", get_sharedMesh, set_sharedMesh);
        L.RegVar("skinnedMotionVectors", get_skinnedMotionVectors, set_skinnedMotionVectors);
        L.RegVar("localBounds", get_localBounds, set_localBounds);
        L.EndClass();
    }

    // RVA: 0x16D5DC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_SkinnedMeshRenderer(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.SkinnedMeshRenderer.New");
            ToLua.Push(L, new SkinnedMeshRenderer());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D5F78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetBlendShapeWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkinnedMeshRenderer obj = (SkinnedMeshRenderer)ToLua.CheckObject<SkinnedMeshRenderer>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            float ret = obj.GetBlendShapeWeight(arg0);
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D6164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBlendShapeWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            SkinnedMeshRenderer obj = (SkinnedMeshRenderer)ToLua.CheckObject<SkinnedMeshRenderer>(L, 1);
            int arg0 = (int)LuaDLL.luaL_checknumber(L, 2);
            float arg1 = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.SetBlendShapeWeight(arg0, arg1);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D6360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int BakeMesh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            SkinnedMeshRenderer obj = (SkinnedMeshRenderer)ToLua.CheckObject<SkinnedMeshRenderer>(L, 1);
            Mesh arg0 = (Mesh)ToLua.CheckObject(L, 2, typeof(Mesh));
            obj.BakeMesh(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16D657C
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

    // RVA: 0x16D67C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_quality(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            SkinQuality ret = ((SkinnedMeshRenderer)o).quality;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index quality on a nil value"); }
    }

    // RVA: 0x16D75E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_quality(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).quality = (SkinQuality)ToLua.CheckObject(L, 2, typeof(SkinQuality));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index quality on a nil value"); }
    }

    // RVA: 0x16D698C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_updateWhenOffscreen(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((SkinnedMeshRenderer)o).updateWhenOffscreen;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index updateWhenOffscreen on a nil value"); }
    }

    // RVA: 0x16D7808
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_updateWhenOffscreen(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).updateWhenOffscreen = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index updateWhenOffscreen on a nil value"); }
    }

    // RVA: 0x16D6B60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forceMatrixRecalculationPerRender(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((SkinnedMeshRenderer)o).forceMatrixRecalculationPerRender;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forceMatrixRecalculationPerRender on a nil value"); }
    }

    // RVA: 0x16D79DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_forceMatrixRecalculationPerRender(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).forceMatrixRecalculationPerRender = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index forceMatrixRecalculationPerRender on a nil value"); }
    }

    // RVA: 0x16D724C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_skinnedMotionVectors(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((SkinnedMeshRenderer)o).skinnedMotionVectors;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index skinnedMotionVectors on a nil value"); }
    }

    // RVA: 0x16D8184
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_skinnedMotionVectors(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).skinnedMotionVectors = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index skinnedMotionVectors on a nil value"); }
    }

    // RVA: 0x16D6D34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rootBone(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Transform ret = ((SkinnedMeshRenderer)o).rootBone;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rootBone on a nil value"); }
    }

    // RVA: 0x16D7BB0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rootBone(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).rootBone = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index rootBone on a nil value"); }
    }

    // RVA: 0x16D6EE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_bones(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Transform[] ret = ((SkinnedMeshRenderer)o).bones;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index bones on a nil value"); }
    }

    // RVA: 0x16D7DAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_bones(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).bones = (Transform[])ToLua.CheckObjectArray<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index bones on a nil value"); }
    }

    // RVA: 0x16D7094
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sharedMesh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Mesh ret = ((SkinnedMeshRenderer)o).sharedMesh;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sharedMesh on a nil value"); }
    }

    // RVA: 0x16D7F68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sharedMesh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).sharedMesh = (Mesh)ToLua.CheckObject(L, 2, typeof(Mesh));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sharedMesh on a nil value"); }
    }

    // RVA: 0x16D7420
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localBounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Bounds ret = ((SkinnedMeshRenderer)o).localBounds;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index localBounds on a nil value"); }
    }

    // RVA: 0x16D8358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_localBounds(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((SkinnedMeshRenderer)o).localBounds = ToLua.ToBounds(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index localBounds on a nil value"); }
    }

}
