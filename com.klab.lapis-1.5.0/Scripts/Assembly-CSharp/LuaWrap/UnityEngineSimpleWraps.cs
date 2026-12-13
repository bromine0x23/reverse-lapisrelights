// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  UnityEngine 简单包装类
//  来源：dump_model.json + IDA ARM64
//        UI_OutlineWrap:                 0x21A7828 / 0x21A71C4 / 0x21A75E4
//        UI_BaseMeshEffectWrap:          0x1CF779C / 0x1CF7138 / 0x1CF7558
//        AudioBehaviourWrap:             0x1413658 / 0x141325C / 0x1413414
//        RuntimeAnimatorControllerWrap:  0x2412270 / 0x24120C0 / 0x2411E7C
//        StaticBatchingUtilityWrap:      0x16DD914 / 0x16DD46C / 0x16DD62C
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_OutlineWrap
{
    // RVA: 0x21A7828
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Outline), typeof(Shadow), null);
        L.RegFunction("ModifyMesh", ModifyMesh);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x21A71C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ModifyMesh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Outline obj = (Outline)ToLua.CheckObject(L, 1, typeof(Outline));
            object arg = ToLua.ToObject(L, 2);

            VertexHelper vh = arg as VertexHelper;
            if (vh != null)
            {
                obj.ModifyMesh(vh);
                return 0;
            }

            Mesh mesh = arg as Mesh;
            if (mesh != null)
            {
                obj.ModifyMesh(mesh);
                return 0;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: Outline.ModifyMesh");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x21A75E4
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x21A79B4
    public UnityEngine_UI_OutlineWrap() { }
}

public class UnityEngine_UI_BaseMeshEffectWrap
{
    // RVA: 0x1CF779C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BaseMeshEffect), typeof(UnityEngine.EventSystems.UIBehaviour), null);
        L.RegFunction("ModifyMesh", ModifyMesh);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x1CF7138
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ModifyMesh(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            BaseMeshEffect obj = (BaseMeshEffect)ToLua.CheckObject(L, 1, typeof(BaseMeshEffect));
            object arg = ToLua.ToObject(L, 2);

            VertexHelper vh = arg as VertexHelper;
            if (vh != null)
            {
                obj.ModifyMesh(vh);
                return 0;
            }

            Mesh mesh = arg as Mesh;
            if (mesh != null)
            {
                obj.ModifyMesh(mesh);
                return 0;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: BaseMeshEffect.ModifyMesh");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CF7558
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1CF7928
    public UnityEngine_UI_BaseMeshEffectWrap() { }
}

public class UnityEngine_AudioBehaviourWrap
{
    // RVA: 0x1413658
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(AudioBehaviour), typeof(Behaviour), null);
        L.RegFunction("New", _CreateUnityEngine_AudioBehaviour);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x141325C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_AudioBehaviour(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.AudioBehaviour.New");
                return 0;
            }

            AudioBehaviour obj = new AudioBehaviour();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x1413414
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x14137E4
    public UnityEngine_AudioBehaviourWrap() { }
}

public class UnityEngine_RuntimeAnimatorControllerWrap
{
    // RVA: 0x2412270
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(RuntimeAnimatorController), typeof(UnityEngine.Object), null);
        L.RegVar("animationClips", get_animationClips, null);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x24120C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_animationClips(IntPtr L)
    {
        try
        {
            RuntimeAnimatorController obj =
                (RuntimeAnimatorController)ToLua.ToObject(L, 1);
            ToLua.Push(L, obj.animationClips);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2411E7C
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
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2412400
    public UnityEngine_RuntimeAnimatorControllerWrap() { }
}

public class UnityEngine_StaticBatchingUtilityWrap
{
    // RVA: 0x16DD914
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(StaticBatchingUtility), typeof(object), null);
        L.RegFunction("Combine", Combine);
        L.RegFunction("New", _CreateUnityEngine_StaticBatchingUtility);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.EndClass();
    }

    // RVA: 0x16DD46C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_StaticBatchingUtility(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
            {
                LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.StaticBatchingUtility.New");
                return 0;
            }

            StaticBatchingUtility obj = new StaticBatchingUtility();
            ToLua.PushObject(L, obj);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DD62C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Combine(IntPtr L)
    {
        try
        {
            switch (LuaDLL.lua_gettop(L))
            {
                case 1:
                    StaticBatchingUtility.Combine(
                        (GameObject)ToLua.CheckObject(L, 1, typeof(GameObject)));
                    return 0;
                case 2:
                    StaticBatchingUtility.Combine(
                        ToLua.CheckObjectArray<GameObject>(L, 1),
                        (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject)));
                    return 0;
            }

            LuaDLL.luaL_throw(L, "invalid arguments to method: StaticBatchingUtility.Combine");
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16DDA84
    public UnityEngine_StaticBatchingUtilityWrap() { }
}
