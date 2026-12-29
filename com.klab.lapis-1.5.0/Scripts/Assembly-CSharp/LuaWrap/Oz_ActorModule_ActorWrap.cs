// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x208A7C8
using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_ActorWrap
{
    // RVA: 0x208A1D4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Actor), null, null);
        L.RegFunction("Init", Init);
        L.RegFunction("Create", Create);
        L.RegFunction("Destroy", Destroy);
        L.RegFunction("SetMaterialProperty", SetMaterialProperty);
        L.RegFunction("ClearMaterialPropertyBlock", ClearMaterialPropertyBlock);
        L.RegFunction("SetMaterialPropertyAlphaForRTRendering", SetMaterialPropertyAlphaForRTRendering);
        L.RegFunction("ResetState", ResetState);
        L.RegFunction("ResetBehaviour", ResetBehaviour);
        L.RegFunction("PlayBehaviour", PlayBehaviour);
        L.RegFunction("PlayBehaviourImmediately", PlayBehaviourImmediately);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("InteractSettingFile", get_InteractSettingFile, set_InteractSettingFile);
        L.RegVar("SkeletonRoot", get_SkeletonRoot, null);
        L.RegVar("Root", get_Root, null);
        L.RegVar("SkeletonSystem", get_SkeletonSystem, null);
        L.RegVar("AvatarSystem", get_AvatarSystem, null);
        L.RegVar("MotionSystem", get_MotionSystem, null);
        L.RegVar("ExpressionSystem", get_ExpressionSystem, null);
        L.RegVar("IsLoli", get_IsLoli, null);
        L.EndClass();
    }

    // RVA: 0x2087628
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 9);
            Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
            GameObject arg1 = (GameObject)ToLua.CheckObject(L, 2, typeof(GameObject));
            ScaleSettings arg2 = (ScaleSettings)ToLua.CheckObject<ScaleSettings>(L, 3);
            AvatarPart[] arg3 = ToLua.CheckObjectArray<AvatarPart>(L, 4);
            MotionController arg4 = (MotionController)ToLua.CheckObject<MotionController>(L, 5);
            FacialSettings arg5 = (FacialSettings)ToLua.CheckObject<FacialSettings>(L, 6);
            EyeSettings arg6 = (EyeSettings)ToLua.CheckObject<EyeSettings>(L, 7);
            VowelSetting arg7 = (VowelSetting)ToLua.CheckObject<VowelSetting>(L, 8);
            ExpressionEffectSettings arg8 = (ExpressionEffectSettings)ToLua.CheckObject<ExpressionEffectSettings>(L, 9);
            obj.Init(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2087AE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Create(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
            obj.Create();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2087C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Destroy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
            obj.Destroy();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2087DF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialProperty(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                float arg1 = (float)LuaDLL.lua_tonumber(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Vector4>(L, 3))
            {
                Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Vector4 arg1 = ToLua.ToVector4(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            else if (count == 3 && TypeChecker.CheckTypes<Color>(L, 3))
            {
                Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
                string arg0 = ToLua.CheckString(L, 2);
                Color arg1 = ToLua.ToColor(L, 3);
                obj.SetMaterialProperty(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.Actor.SetMaterialProperty");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2088290
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearMaterialPropertyBlock(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
            obj.ClearMaterialPropertyBlock();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2088418
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetMaterialPropertyAlphaForRTRendering(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
            float arg0 = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetMaterialPropertyAlphaForRTRendering(arg0);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20885EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetState(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
            obj.ResetState();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2088774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ResetBehaviour(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
            obj.ResetBehaviour();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x20888FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayBehaviour(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
                BehaviourData arg0 = (BehaviourData)ToLua.CheckObject<BehaviourData>(L, 2);
                obj.PlayBehaviour(arg0, null);
                return 0;
            }
            else if (count == 3)
            {
                Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
                BehaviourData arg0 = (BehaviourData)ToLua.CheckObject<BehaviourData>(L, 2);
                Action arg1 = (Action)ToLua.CheckDelegate<Action>(L, 3);
                obj.PlayBehaviour(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.Actor.PlayBehaviour");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2088CA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int PlayBehaviourImmediately(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
                BehaviourData arg0 = (BehaviourData)ToLua.CheckObject<BehaviourData>(L, 2);
                obj.PlayBehaviourImmediately(arg0, null);
                return 0;
            }
            else if (count == 3)
            {
                Actor obj = (Actor)ToLua.CheckObject<Actor>(L, 1);
                BehaviourData arg0 = (BehaviourData)ToLua.CheckObject<BehaviourData>(L, 2);
                Action arg1 = (Action)ToLua.CheckDelegate<Action>(L, 3);
                obj.PlayBehaviourImmediately(arg0, arg1);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: Oz.ActorModule.Actor.PlayBehaviourImmediately");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2089054
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            var left = (UnityEngine.Object)ToLua.ToObject(L, 1);
            var right = (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, left == right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x2089298
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_InteractSettingFile(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Actor)o).InteractSettingFile);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index InteractSettingFile on a nil value"); }
    }

    // RVA: 0x2089438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SkeletonRoot(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Actor)o).SkeletonRoot);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SkeletonRoot on a nil value"); }
    }

    // RVA: 0x20895F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Root(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((Actor)o).Root);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Root on a nil value"); }
    }

    // RVA: 0x2089798
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SkeletonSystem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Actor)o).SkeletonSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SkeletonSystem on a nil value"); }
    }

    // RVA: 0x2089938
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AvatarSystem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Actor)o).AvatarSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AvatarSystem on a nil value"); }
    }

    // RVA: 0x2089AD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MotionSystem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Actor)o).MotionSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index MotionSystem on a nil value"); }
    }

    // RVA: 0x2089C78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExpressionSystem(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((Actor)o).ExpressionSystem);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionSystem on a nil value"); }
    }

    // RVA: 0x2089E18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsLoli(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Actor)o).IsLoli;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index IsLoli on a nil value"); }
    }

    // RVA: 0x2089FEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_InteractSettingFile(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Actor)o).InteractSettingFile = (InteractSetting)ToLua.CheckObject<InteractSetting>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index InteractSettingFile on a nil value"); }
    }
}
