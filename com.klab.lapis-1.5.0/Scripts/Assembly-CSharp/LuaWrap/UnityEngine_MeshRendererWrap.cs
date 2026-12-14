// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x2324B00
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_MeshRendererWrap
{
    // RVA: 0x23248C8
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(MeshRenderer), typeof(Renderer), null);
        L.RegFunction("New", _CreateUnityEngine_MeshRenderer);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("additionalVertexStreams", get_additionalVertexStreams, set_additionalVertexStreams);
        L.RegVar("subMeshStartIndex", get_subMeshStartIndex, null);
        L.EndClass();
    }

    // RVA: 0x2323F24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_MeshRenderer(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.MeshRenderer.New");
            ToLua.Push(L, new MeshRenderer());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x23240DC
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

    // RVA: 0x2324320
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_additionalVertexStreams(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((MeshRenderer)o).additionalVertexStreams);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index additionalVertexStreams on a nil value"); }
    }

    // RVA: 0x23244D8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_subMeshStartIndex(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((MeshRenderer)o).subMeshStartIndex;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index subMeshStartIndex on a nil value"); }
    }

    // RVA: 0x23246AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_additionalVertexStreams(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((MeshRenderer)o).additionalVertexStreams = (Mesh)ToLua.CheckObject(L, 2, typeof(Mesh));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index additionalVertexStreams on a nil value"); }
    }
}
