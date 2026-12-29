using System;
using LuaInterface;
using UnityEngine;
using DG.Tweening;
using DG.Tweening.Plugins.Core.PathCore;

public class UnityEngine_TransformWrap
{
    // RVA: 0x1704F30
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Transform), typeof(Component), null);
        L.RegFunction("SetParent", SetParent);
        L.RegFunction("SetPositionAndRotation", SetPositionAndRotation);
        L.RegFunction("Translate", Translate);
        L.RegFunction("Rotate", Rotate);
        L.RegFunction("RotateAround", RotateAround);
        L.RegFunction("LookAt", LookAt);
        L.RegFunction("TransformDirection", TransformDirection);
        L.RegFunction("InverseTransformDirection", InverseTransformDirection);
        L.RegFunction("TransformVector", TransformVector);
        L.RegFunction("InverseTransformVector", InverseTransformVector);
        L.RegFunction("TransformPoint", TransformPoint);
        L.RegFunction("InverseTransformPoint", InverseTransformPoint);
        L.RegFunction("DetachChildren", DetachChildren);
        L.RegFunction("SetAsFirstSibling", SetAsFirstSibling);
        L.RegFunction("SetAsLastSibling", SetAsLastSibling);
        L.RegFunction("SetSiblingIndex", SetSiblingIndex);
        L.RegFunction("GetSiblingIndex", GetSiblingIndex);
        L.RegFunction("Find", Find);
        L.RegFunction("IsChildOf", IsChildOf);
        L.RegFunction("GetEnumerator", GetEnumerator);
        L.RegFunction("GetChild", GetChild);
        L.RegFunction("DOTogglePause", DOTogglePause);
        L.RegFunction("DOSmoothRewind", DOSmoothRewind);
        L.RegFunction("DORewind", DORewind);
        L.RegFunction("DORestart", DORestart);
        L.RegFunction("DOPlayForward", DOPlayForward);
        L.RegFunction("DOPlayBackwards", DOPlayBackwards);
        L.RegFunction("DOPlay", DOPlay);
        L.RegFunction("DOPause", DOPause);
        L.RegFunction("DOGoto", DOGoto);
        L.RegFunction("DOFlip", DOFlip);
        L.RegFunction("DOKill", DOKill);
        L.RegFunction("DOComplete", DOComplete);
        L.RegFunction("DOBlendableScaleBy", DOBlendableScaleBy);
        L.RegFunction("DOBlendablePunchRotation", DOBlendablePunchRotation);
        L.RegFunction("DOBlendableLocalRotateBy", DOBlendableLocalRotateBy);
        L.RegFunction("DOBlendableRotateBy", DOBlendableRotateBy);
        L.RegFunction("DOBlendableLocalMoveBy", DOBlendableLocalMoveBy);
        L.RegFunction("DOBlendableMoveBy", DOBlendableMoveBy);
        L.RegFunction("DOLocalPath", DOLocalPath);
        L.RegFunction("DOPath", DOPath);
        L.RegFunction("DOLocalJump", DOLocalJump);
        L.RegFunction("DOJump", DOJump);
        L.RegFunction("DOShakeScale", DOShakeScale);
        L.RegFunction("DOShakeRotation", DOShakeRotation);
        L.RegFunction("DOShakePosition", DOShakePosition);
        L.RegFunction("DOPunchRotation", DOPunchRotation);
        L.RegFunction("DOPunchScale", DOPunchScale);
        L.RegFunction("DOPunchPosition", DOPunchPosition);
        L.RegFunction("DOLookAt", DOLookAt);
        L.RegFunction("DOScaleZ", DOScaleZ);
        L.RegFunction("DOScaleY", DOScaleY);
        L.RegFunction("DOScaleX", DOScaleX);
        L.RegFunction("DOScale", DOScale);
        L.RegFunction("DOLocalRotateQuaternion", DOLocalRotateQuaternion);
        L.RegFunction("DOLocalRotate", DOLocalRotate);
        L.RegFunction("DORotateQuaternion", DORotateQuaternion);
        L.RegFunction("DORotate", DORotate);
        L.RegFunction("DOLocalMoveZ", DOLocalMoveZ);
        L.RegFunction("DOLocalMoveY", DOLocalMoveY);
        L.RegFunction("DOLocalMoveX", DOLocalMoveX);
        L.RegFunction("DOLocalMove", DOLocalMove);
        L.RegFunction("DOMoveZ", DOMoveZ);
        L.RegFunction("DOMoveY", DOMoveY);
        L.RegFunction("DOMoveX", DOMoveX);
        L.RegFunction("DOMove", DOMove);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("position", get_position, set_position);
        L.RegVar("localPosition", get_localPosition, set_localPosition);
        L.RegVar("eulerAngles", get_eulerAngles, set_eulerAngles);
        L.RegVar("localEulerAngles", get_localEulerAngles, set_localEulerAngles);
        L.RegVar("right", get_right, set_right);
        L.RegVar("up", get_up, set_up);
        L.RegVar("forward", get_forward, set_forward);
        L.RegVar("rotation", get_rotation, set_rotation);
        L.RegVar("localRotation", get_localRotation, set_localRotation);
        L.RegVar("localScale", get_localScale, set_localScale);
        L.RegVar("parent", get_parent, set_parent);
        L.RegVar("worldToLocalMatrix", get_worldToLocalMatrix, null);
        L.RegVar("localToWorldMatrix", get_localToWorldMatrix, null);
        L.RegVar("root", get_root, null);
        L.RegVar("childCount", get_childCount, null);
        L.RegVar("lossyScale", get_lossyScale, null);
        L.RegVar("hasChanged", get_hasChanged, set_hasChanged);
        L.RegVar("hierarchyCapacity", get_hierarchyCapacity, set_hierarchyCapacity);
        L.RegVar("hierarchyCount", get_hierarchyCount, null);
        L.EndClass();
    }

    // RVA: 0x16EFFC4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetParent(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.SetParent((Transform)ToLua.CheckObject<Transform>(L, 2), LuaDLL.luaL_checkboolean(L, 3));
                return 0;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.SetParent((Transform)ToLua.CheckObject<Transform>(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.SetParent");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F0344
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetPositionAndRotation(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            target.SetPositionAndRotation(ToLua.ToVector3(L, 2), ToLua.ToQuaternion(L, 3));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F0554
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Translate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Translate(ToLua.ToVector3(L, 2));
                return 0;
            }
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Translate((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<Space>(L, 5))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Translate((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (Space)ToLua.ToObject(L, 5));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<Space>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Translate(ToLua.ToVector3(L, 2), (Space)ToLua.ToObject(L, 3));
                return 0;
            }
            if (count == 5 && TypeChecker.CheckTypes<Transform>(L, 5))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Translate((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (Transform)ToLua.ToObject(L, 5));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<Transform>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Translate(ToLua.ToVector3(L, 2), (Transform)ToLua.ToObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.Translate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F0E7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Rotate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Rotate(ToLua.ToVector3(L, 2));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<float, float, float>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Rotate((float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (float)LuaDLL.lua_tonumber(L, 4));
                return 0;
            }
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Rotate((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4), (Space)ToLua.CheckObject(L, 5, typeof(Space)));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Rotate(ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3));
                return 0;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, float, Space>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Rotate(ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (Space)ToLua.ToObject(L, 4));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<Space>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.Rotate(ToLua.ToVector3(L, 2), (Space)ToLua.ToObject(L, 3));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.Rotate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F17B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RotateAround(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            target.RotateAround(ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3), (float)LuaDLL.luaL_checknumber(L, 4));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F1A00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int LookAt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<Transform, Vector3>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.LookAt((Transform)ToLua.ToObject(L, 2), ToLua.ToVector3(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Transform>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.LookAt((Transform)ToLua.ToObject(L, 2));
                return 0;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3, Vector3>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.LookAt(ToLua.ToVector3(L, 2), ToLua.ToVector3(L, 3));
                return 0;
            }
            if (count == 2 && TypeChecker.CheckTypes<Vector3>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                target.LookAt(ToLua.ToVector3(L, 2));
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.LookAt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F2010
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TransformDirection(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.TransformDirection((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.TransformDirection(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.TransformDirection");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F236C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InverseTransformDirection(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.InverseTransformDirection((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.InverseTransformDirection(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.InverseTransformDirection");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F26C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TransformVector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.TransformVector((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.TransformVector(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.TransformVector");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F2A24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InverseTransformVector(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.InverseTransformVector((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.InverseTransformVector(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.InverseTransformVector");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F2D80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TransformPoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.TransformPoint((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.TransformPoint(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.TransformPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F30DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InverseTransformPoint(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.InverseTransformPoint((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (float)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.Push(L, target.InverseTransformPoint(ToLua.ToVector3(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.InverseTransformPoint");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F3438
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DetachChildren(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            target.DetachChildren();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F35C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAsFirstSibling(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            target.SetAsFirstSibling();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F3748
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAsLastSibling(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            target.SetAsLastSibling();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F38D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetSiblingIndex(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            target.SetSiblingIndex((int)LuaDLL.luaL_checknumber(L, 2));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F3AA4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetSiblingIndex(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.GetSiblingIndex());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F3C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Find(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.Push(L, target.Find(ToLua.CheckString(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F3E34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsChildOf(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushboolean(L, target.IsChildOf((Transform)ToLua.CheckObject<Transform>(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F4058
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetEnumerator(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.Push(L, target.GetEnumerator());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F41F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetChild(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.Push(L, target.GetChild((int)LuaDLL.luaL_checknumber(L, 2)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F43E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOTogglePause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOTogglePause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F45A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOSmoothRewind(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOSmoothRewind());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F4764
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORewind(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORewind(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORewind());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DORewind");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F4A70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORestart(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORestart(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DORestart());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DORestart");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F4D7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayForward(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlayForward());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F4F3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlayBackwards(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlayBackwards());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F50FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPlay(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPlay());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F52BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPause(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOPause());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F547C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOGoto(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2), LuaDLL.luaL_checkboolean(L, 3)));
                return 1;
            }
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOGoto((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOGoto");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F57D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOFlip(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            LuaDLL.lua_pushinteger(L, target.DOFlip());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F5994
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOKill(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOKill(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOKill());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOKill");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F5CA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOComplete(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOComplete(LuaDLL.luaL_checkboolean(L, 2)));
                return 1;
            }
            if (count == 1)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                LuaDLL.lua_pushinteger(L, target.DOComplete());
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOComplete");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F5FAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendableScaleBy(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.PushObject(L, target.DOBlendableScaleBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F61D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendablePunchRotation(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendablePunchRotation(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendablePunchRotation(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendablePunchRotation(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOBlendablePunchRotation");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F66F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendableLocalRotateBy(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableLocalRotateBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (RotateMode)ToLua.CheckObject(L, 4, typeof(RotateMode))));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableLocalRotateBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOBlendableLocalRotateBy");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F6B1C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendableRotateBy(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableRotateBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (RotateMode)ToLua.CheckObject(L, 4, typeof(RotateMode))));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableRotateBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOBlendableRotateBy");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F6F48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendableLocalMoveBy(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableLocalMoveBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableLocalMoveBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOBlendableLocalMoveBy");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F7304
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOBlendableMoveBy(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableMoveBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOBlendableMoveBy(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOBlendableMoveBy");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F76C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalPath(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<Path, float>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalPath((Path)ToLua.ToObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 7)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalPath(ToLua.CheckStructArray<Vector3>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (PathType)ToLua.CheckObject(L, 4, typeof(PathType)), (PathMode)ToLua.CheckObject(L, 5, typeof(PathMode)), (int)LuaDLL.luaL_checknumber(L, 6), ToLua.CheckNullable<Color>(L, 7)));
                return 1;
            }
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalPath(ToLua.CheckStructArray<Vector3>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (PathType)ToLua.CheckObject(L, 4, typeof(PathType)), (PathMode)ToLua.CheckObject(L, 5, typeof(PathMode))));
                return 1;
            }
            if (count == 6)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalPath(ToLua.CheckStructArray<Vector3>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (PathType)ToLua.CheckObject(L, 4, typeof(PathType)), (PathMode)ToLua.CheckObject(L, 5, typeof(PathMode)), (int)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Path, float, PathMode>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalPath((Path)ToLua.ToObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (PathMode)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3[], float>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalPath(ToLua.ToStructArray<Vector3>(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3[], float, PathType>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalPath(ToLua.ToStructArray<Vector3>(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (PathType)ToLua.ToObject(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLocalPath");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F856C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPath(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<Path, float>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPath((Path)ToLua.ToObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 7)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPath(ToLua.CheckStructArray<Vector3>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (PathType)ToLua.CheckObject(L, 4, typeof(PathType)), (PathMode)ToLua.CheckObject(L, 5, typeof(PathMode)), (int)LuaDLL.luaL_checknumber(L, 6), ToLua.CheckNullable<Color>(L, 7)));
                return 1;
            }
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPath(ToLua.CheckStructArray<Vector3>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (PathType)ToLua.CheckObject(L, 4, typeof(PathType)), (PathMode)ToLua.CheckObject(L, 5, typeof(PathMode))));
                return 1;
            }
            if (count == 6)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPath(ToLua.CheckStructArray<Vector3>(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (PathType)ToLua.CheckObject(L, 4, typeof(PathType)), (PathMode)ToLua.CheckObject(L, 5, typeof(PathMode)), (int)LuaDLL.luaL_checknumber(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Path, float, PathMode>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPath((Path)ToLua.ToObject(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (PathMode)ToLua.ToObject(L, 4)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3[], float>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPath(ToLua.ToStructArray<Vector3>(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3[], float, PathType>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPath(ToLua.ToStructArray<Vector3>(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (PathType)ToLua.ToObject(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOPath");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F9418
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalJump(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 6)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushSealed(L, target.DOLocalJump(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), LuaDLL.luaL_checkboolean(L, 6)));
                return 1;
            }
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushSealed(L, target.DOLocalJump(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLocalJump");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F9860
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOJump(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 6)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushSealed(L, target.DOJump(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), LuaDLL.luaL_checkboolean(L, 6)));
                return 1;
            }
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushSealed(L, target.DOJump(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOJump");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16F9CA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOShakeScale(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<float, int, float, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<float, int>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<float, int, float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, int, float, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, int>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, int, float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeScale((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOShakeScale");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FAB04
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOShakeRotation(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<float, int, float, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<float, int>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<float, int, float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, int, float, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, int>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, int, float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakeRotation((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOShakeRotation");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FB960
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOShakePosition(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 2)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<float, int, float, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<float, int>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<float, int, float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<float, int, float, bool, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6), LuaDLL.lua_toboolean(L, 7)));
                return 1;
            }
            if (count == 6 && TypeChecker.CheckTypes<Vector3, int, float, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6)));
                return 1;
            }
            if (count == 4 && TypeChecker.CheckTypes<Vector3, int>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4)));
                return 1;
            }
            if (count == 5 && TypeChecker.CheckTypes<Vector3, int, float>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3)));
                return 1;
            }
            if (count == 7 && TypeChecker.CheckTypes<Vector3, int, float, bool, bool>(L, 3))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOShakePosition((float)LuaDLL.luaL_checknumber(L, 2), ToLua.ToVector3(L, 3), (int)LuaDLL.lua_tonumber(L, 4), (float)LuaDLL.lua_tonumber(L, 5), LuaDLL.lua_toboolean(L, 6), LuaDLL.lua_toboolean(L, 7)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOShakePosition");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FCB40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPunchRotation(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchRotation(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchRotation(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchRotation(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOPunchRotation");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FD05C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPunchScale(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchScale(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchScale(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchScale(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOPunchScale");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FD578
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOPunchPosition(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchPosition(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchPosition(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5)));
                return 1;
            }
            if (count == 6)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchPosition(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4), (float)LuaDLL.luaL_checknumber(L, 5), LuaDLL.luaL_checkboolean(L, 6)));
                return 1;
            }
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOPunchPosition(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (int)LuaDLL.luaL_checknumber(L, 4)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOPunchPosition");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FDC08
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLookAt(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLookAt(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (AxisConstraint)ToLua.CheckObject(L, 4, typeof(AxisConstraint)), ToLua.CheckNullable<Vector3>(L, 5)));
                return 1;
            }
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLookAt(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (AxisConstraint)ToLua.CheckObject(L, 4, typeof(AxisConstraint))));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLookAt(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLookAt");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FE210
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOScaleZ(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.PushObject(L, target.DOScaleZ((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FE420
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOScaleY(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.PushObject(L, target.DOScaleY((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FE630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOScaleX(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.PushObject(L, target.DOScaleX((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FE840
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOScale(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 3 && TypeChecker.CheckTypes<float, float>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOScale((float)LuaDLL.lua_tonumber(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            if (count == 3 && TypeChecker.CheckTypes<Vector3, float>(L, 2))
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOScale(ToLua.ToVector3(L, 2), (float)LuaDLL.lua_tonumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOScale");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FEC48
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalRotateQuaternion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.PushObject(L, target.DOLocalRotateQuaternion(ToLua.ToQuaternion(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FEE78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalRotate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalRotate(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (RotateMode)ToLua.CheckObject(L, 4, typeof(RotateMode))));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalRotate(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLocalRotate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FF2A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORotateQuaternion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
            ToLua.PushObject(L, target.DORotateQuaternion(ToLua.ToQuaternion(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FF4D4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DORotate(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DORotate(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), (RotateMode)ToLua.CheckObject(L, 4, typeof(RotateMode))));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DORotate(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DORotate");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FF900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalMoveZ(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMoveZ((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMoveZ((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLocalMoveZ");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x16FFC94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalMoveY(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMoveY((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMoveY((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLocalMoveY");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1700028
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalMoveX(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMoveX((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMoveX((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLocalMoveX");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17003BC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOLocalMove(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMove(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOLocalMove(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOLocalMove");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1700778
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOMoveZ(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMoveZ((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMoveZ((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOMoveZ");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1700B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOMoveY(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMoveY((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMoveY((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOMoveY");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1700EA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOMoveX(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMoveX((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMoveX((float)LuaDLL.luaL_checknumber(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOMoveX");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1701234
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DOMove(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 4)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMove(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3), LuaDLL.luaL_checkboolean(L, 4)));
                return 1;
            }
            if (count == 3)
            {
                Transform target = (Transform)ToLua.CheckObject<Transform>(L, 1);
                ToLua.PushObject(L, target.DOMove(ToLua.ToVector3(L, 2), (float)LuaDLL.luaL_checknumber(L, 3)));
                return 1;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Transform.DOMove");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x17015F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)ToLua.ToObject(L, 1) == (UnityEngine.Object)ToLua.ToObject(L, 2));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1701834
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_position(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).position);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index position on a nil value"); }
    }

    // RVA: 0x17019E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).localPosition);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localPosition on a nil value"); }
    }

    // RVA: 0x1701B8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_eulerAngles(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).eulerAngles);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index eulerAngles on a nil value"); }
    }

    // RVA: 0x1701D38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localEulerAngles(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).localEulerAngles);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localEulerAngles on a nil value"); }
    }

    // RVA: 0x1701EE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_right(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).right);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index right on a nil value"); }
    }

    // RVA: 0x1702090
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_up(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).up);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index up on a nil value"); }
    }

    // RVA: 0x170223C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_forward(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).forward);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index forward on a nil value"); }
    }

    // RVA: 0x17023E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_rotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).rotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rotation on a nil value"); }
    }

    // RVA: 0x1702594
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).localRotation);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localRotation on a nil value"); }
    }

    // RVA: 0x1702740
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).localScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localScale on a nil value"); }
    }

    // RVA: 0x17028EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_parent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).parent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index parent on a nil value"); }
    }

    // RVA: 0x1702A9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_worldToLocalMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Transform)obj).worldToLocalMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index worldToLocalMatrix on a nil value"); }
    }

    // RVA: 0x1702C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_localToWorldMatrix(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.PushValue(L, ((Transform)obj).localToWorldMatrix);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localToWorldMatrix on a nil value"); }
    }

    // RVA: 0x1702E34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_root(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).root);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index root on a nil value"); }
    }

    // RVA: 0x1702FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_childCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Transform)obj).childCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index childCount on a nil value"); }
    }

    // RVA: 0x17031B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lossyScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((Transform)obj).lossyScale);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index lossyScale on a nil value"); }
    }

    // RVA: 0x1703364
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((Transform)obj).hasChanged);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hasChanged on a nil value"); }
    }

    // RVA: 0x1703538
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hierarchyCapacity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Transform)obj).hierarchyCapacity);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hierarchyCapacity on a nil value"); }
    }

    // RVA: 0x170370C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hierarchyCount(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((Transform)obj).hierarchyCount);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hierarchyCount on a nil value"); }
    }

    // RVA: 0x17038E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_position(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).position = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index position on a nil value"); }
    }

    // RVA: 0x1703A8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_localPosition(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).localPosition = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localPosition on a nil value"); }
    }

    // RVA: 0x1703C38
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_eulerAngles(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).eulerAngles = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index eulerAngles on a nil value"); }
    }

    // RVA: 0x1703DE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_localEulerAngles(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).localEulerAngles = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localEulerAngles on a nil value"); }
    }

    // RVA: 0x1703F90
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_right(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).right = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index right on a nil value"); }
    }

    // RVA: 0x170413C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_up(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).up = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index up on a nil value"); }
    }

    // RVA: 0x17042E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_forward(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).forward = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index forward on a nil value"); }
    }

    // RVA: 0x1704494
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_rotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).rotation = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index rotation on a nil value"); }
    }

    // RVA: 0x1704640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_localRotation(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).localRotation = ToLua.ToQuaternion(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localRotation on a nil value"); }
    }

    // RVA: 0x17047EC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_localScale(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).localScale = ToLua.ToVector3(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index localScale on a nil value"); }
    }

    // RVA: 0x1704998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_parent(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).parent = (Transform)ToLua.CheckObject<Transform>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index parent on a nil value"); }
    }

    // RVA: 0x1704B88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hasChanged(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).hasChanged = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hasChanged on a nil value"); }
    }

    // RVA: 0x1704D5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_hierarchyCapacity(IntPtr L)
    {
        object obj = null;
        try
        {
            obj = ToLua.ToObject(L, 1);
            ((Transform)obj).hierarchyCapacity = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, obj, "attempt to index hierarchyCapacity on a nil value"); }
    }

    // RVA: 0x17067DC
    public UnityEngine_TransformWrap() { }
}
