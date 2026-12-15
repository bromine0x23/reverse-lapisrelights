// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz_ActorModule_ExpressionAnimatorWrap
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using System;
using LuaInterface;
using Oz.ActorModule;
using UnityEngine;

public class Oz_ActorModule_ExpressionAnimatorWrap
{
    // RVA: 0x2094FF4
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(ExpressionAnimator), typeof(MonoBehaviour), null);
        L.RegFunction("Init", Init);
        L.RegFunction("InitParam", InitParam);
        L.RegFunction("ClearChanges", ClearChanges);
        L.RegFunction("ClearBlendWeight", ClearBlendWeight);
        L.RegFunction("ClearCheekPower", ClearCheekPower);
        L.RegFunction("ClearForeheadShade", ClearForeheadShade);
        L.RegFunction("ClearEyeHighlight", ClearEyeHighlight);
        L.RegFunction("ClearEyeScale", ClearEyeScale);
        L.RegFunction("MixExpression", MixExpression);
        L.RegFunction("MixBlendWeight", MixBlendWeight);
        L.RegFunction("MixCheekPower", MixCheekPower);
        L.RegFunction("MixForeheadShade", MixForeheadShade);
        L.RegFunction("MixEyeHighlight", MixEyeHighlight);
        L.RegFunction("MixEyeScale", MixEyeScale);
        L.RegFunction("SetExpressionMouth", SetExpressionMouth);
        L.RegFunction("SetExpression", SetExpression);
        L.RegFunction("SetBlendWeight", SetBlendWeight);
        L.RegFunction("SetCheekPower", SetCheekPower);
        L.RegFunction("SetForeheadShade", SetForeheadShade);
        L.RegFunction("SetEyeHighlight", SetEyeHighlight);
        L.RegFunction("SetEyeScale", SetEyeScale);
        L.RegFunction("ApplyChanges", ApplyChanges);
        L.RegFunction("ApplyBlendWeight", ApplyBlendWeight);
        L.RegFunction("ApplyFaceMaterial", ApplyFaceMaterial);
        L.RegFunction("ApplyEyeHighlight", ApplyEyeHighlight);
        L.RegFunction("ApplyEyeScale", ApplyEyeScale);
        L.RegFunction("Play", Play);
        L.RegFunction("CrossFade", CrossFade);
        L.RegFunction("ForceBlink", ForceBlink);
        L.RegFunction("SetAutoBlink", SetAutoBlink);
        L.RegFunction("SetBlinkRatio", SetBlinkRatio);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("IsBlinkActive", get_IsBlinkActive, null);
        L.RegVar("IsBlinkAnimating", get_IsBlinkAnimating, null);
        L.RegVar("Voice", get_Voice, null);
        L.RegVar("LipSyncVoice", get_LipSyncVoice, null);
        L.RegVar("MaterialPropertyBlock", get_MaterialPropertyBlock, null);
        L.EndClass();
    }

    // RVA: 0x209084C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                ExpressionAnimator obj =
                    (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
                AvatarSystem avatarSystem =
                    (AvatarSystem)ToLua.CheckObject<AvatarSystem>(L, 2);
                FacialSettings facialSettings =
                    (FacialSettings)ToLua.CheckObject<FacialSettings>(L, 3);
                VowelSetting vowelSetting =
                    (VowelSetting)ToLua.CheckObject<VowelSetting>(L, 4);
                EyeDirection eyeDirection =
                    (EyeDirection)ToLua.CheckObject<EyeDirection>(L, 5);
                obj.Init(avatarSystem, facialSettings, vowelSetting, eyeDirection);
                return 0;
            }
            if (count == 3)
            {
                ExpressionAnimator obj =
                    (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
                FacialSettings facialSettings =
                    (FacialSettings)ToLua.CheckObject<FacialSettings>(L, 2);
                VowelSetting vowelSetting =
                    (VowelSetting)ToLua.CheckObject<VowelSetting>(L, 3);
                obj.Init(facialSettings, vowelSetting);
                return 0;
            }
            return LuaDLL.luaL_throw(
                L, "invalid arguments to method: Oz.ActorModule.ExpressionAnimator.Init");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2090D44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InitParam(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            BlendShapeHandle[] browList =
                ToLua.CheckObjectArray<BlendShapeHandle>(L, 2);
            BlendShapeHandle[] eyeList =
                ToLua.CheckObjectArray<BlendShapeHandle>(L, 3);
            BlendShapeHandle[] mouthList =
                ToLua.CheckObjectArray<BlendShapeHandle>(L, 4);
            obj.InitParam(browList, eyeList, mouthList);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2090F40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearChanges(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            obj.ClearChanges();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20910C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearBlendWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            BlendWeight[] targetList =
                ToLua.CheckObjectArray<BlendWeight>(L, 2);
            obj.ClearBlendWeight(targetList);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2091284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearCheekPower(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            obj.ClearCheekPower();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209140C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearForeheadShade(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            obj.ClearForeheadShade();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2091594
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearEyeHighlight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            obj.ClearEyeHighlight();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209171C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearEyeScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            obj.ClearEyeScale();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20918A4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MixExpression(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            int expression = (int)LuaDLL.luaL_checknumber(L, 2);
            bool mouthOpen = LuaDLL.luaL_checkboolean(L, 3);
            float weight = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.MixExpression(expression, mouthOpen, weight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2091ABC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MixBlendWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            BlendWeight[] targetList =
                ToLua.CheckObjectArray<BlendWeight>(L, 2);
            BlendWeight[] blendList =
                ToLua.CheckObjectArray<BlendWeight>(L, 3);
            float weight = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.MixBlendWeight(targetList, blendList, weight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2091CD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MixCheekPower(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float cheekPower = (float)LuaDLL.luaL_checknumber(L, 2);
            float weight = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.MixCheekPower(cheekPower, weight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2091ED0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MixForeheadShade(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float foreheadShade = (float)LuaDLL.luaL_checknumber(L, 2);
            float weight = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.MixForeheadShade(foreheadShade, weight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20920D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MixEyeHighlight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float highlight = (float)LuaDLL.luaL_checknumber(L, 2);
            float weight = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.MixEyeHighlight(highlight, weight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20922D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int MixEyeScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float eyeScale = (float)LuaDLL.luaL_checknumber(L, 2);
            float weight = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.MixEyeScale(eyeScale, weight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20924D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetExpressionMouth(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            int expression = (int)LuaDLL.luaL_checknumber(L, 2);
            bool mouthOpen = LuaDLL.luaL_checkboolean(L, 3);
            obj.SetExpressionMouth(expression, mouthOpen);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20926CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetExpression(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            int expression = (int)LuaDLL.luaL_checknumber(L, 2);
            bool mouthOpen = LuaDLL.luaL_checkboolean(L, 3);
            obj.SetExpression(expression, mouthOpen);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20928C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBlendWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            BlendWeight[] targetList =
                ToLua.CheckObjectArray<BlendWeight>(L, 2);
            BlendWeight[] blendList =
                ToLua.CheckObjectArray<BlendWeight>(L, 3);
            obj.SetBlendWeight(targetList, blendList);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2092A9C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetCheekPower(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float cheekPower = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetCheekPower(cheekPower);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2092C68
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetForeheadShade(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float foreheadShade = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetForeheadShade(foreheadShade);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2092E34
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEyeHighlight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float highlight = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetEyeHighlight(highlight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetEyeScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float scale = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetEyeScale(scale);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x20931CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyChanges(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            obj.ApplyChanges();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093354
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyBlendWeight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            BlendWeight[] browList =
                ToLua.CheckObjectArray<BlendWeight>(L, 2);
            BlendWeight[] eyeList =
                ToLua.CheckObjectArray<BlendWeight>(L, 3);
            BlendWeight[] mouthList =
                ToLua.CheckObjectArray<BlendWeight>(L, 4);
            obj.ApplyBlendWeight(browList, eyeList, mouthList);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093550
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyFaceMaterial(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float cheekPower = (float)LuaDLL.luaL_checknumber(L, 2);
            float foreheadShade = (float)LuaDLL.luaL_checknumber(L, 3);
            obj.ApplyFaceMaterial(cheekPower, foreheadShade);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyEyeHighlight(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float highlight = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.ApplyEyeHighlight(highlight);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093924
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ApplyEyeScale(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float scale = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.ApplyEyeScale(scale);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093AF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Play(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            eFaceExpression expression =
                (eFaceExpression)ToLua.CheckObject(L, 2, typeof(eFaceExpression));
            bool mouthOpen = LuaDLL.luaL_checkboolean(L, 3);
            obj.Play(expression, mouthOpen);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093D60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CrossFade(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 4);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            eFaceExpression expression =
                (eFaceExpression)ToLua.CheckObject(L, 2, typeof(eFaceExpression));
            bool mouthOpen = LuaDLL.luaL_checkboolean(L, 3);
            float duration = (float)LuaDLL.luaL_checknumber(L, 4);
            obj.CrossFade(expression, mouthOpen, duration);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2093FE4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ForceBlink(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            obj.ForceBlink();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209416C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetAutoBlink(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            bool flag = LuaDLL.luaL_checkboolean(L, 2);
            obj.SetAutoBlink(flag);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2094340
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBlinkRatio(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            ExpressionAnimator obj =
                (ExpressionAnimator)ToLua.CheckObject<ExpressionAnimator>(L, 1);
            float ratio = (float)LuaDLL.luaL_checknumber(L, 2);
            obj.SetBlinkRatio(ratio);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x209450C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            UnityEngine.Object arg0 =
                (UnityEngine.Object)ToLua.ToObject(L, 1);
            UnityEngine.Object arg1 =
                (UnityEngine.Object)ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, arg0 == arg1);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x2094750
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsBlinkActive(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ExpressionAnimator)o).IsBlinkActive);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index IsBlinkActive on a nil value");
        }
    }

    // RVA: 0x2094918
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsBlinkAnimating(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((ExpressionAnimator)o).IsBlinkAnimating);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index IsBlinkAnimating on a nil value");
        }
    }

    // RVA: 0x2094AEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Voice(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ExpressionAnimator)o).Voice);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index Voice on a nil value");
        }
    }

    // RVA: 0x2094C8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_LipSyncVoice(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((ExpressionAnimator)o).LipSyncVoice);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index LipSyncVoice on a nil value");
        }
    }

    // RVA: 0x2094E3C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_MaterialPropertyBlock(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed<MaterialPropertyBlock>(
                L, ((ExpressionAnimator)o).MaterialPropertyBlock);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(
                L, e, o, "attempt to index MaterialPropertyBlock on a nil value");
        }
    }

    // RVA: 0x2095A54
    public Oz_ActorModule_ExpressionAnimatorWrap()
    {
    }
}
