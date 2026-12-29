// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1D11CCC
using System;
using LuaInterface;
using UnityEngine;
using UnityEngine.UI;

public class UnityEngine_UI_ImageWrap
{
    // RVA: 0x1D1118C
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Image), typeof(MaskableGraphic), null);
        L.RegFunction("DisableSpriteOptimizations", DisableSpriteOptimizations);
        L.RegFunction("OnBeforeSerialize", OnBeforeSerialize);
        L.RegFunction("OnAfterDeserialize", OnAfterDeserialize);
        L.RegFunction("SetNativeSize", SetNativeSize);
        L.RegFunction("CalculateLayoutInputHorizontal", CalculateLayoutInputHorizontal);
        L.RegFunction("CalculateLayoutInputVertical", CalculateLayoutInputVertical);
        L.RegFunction("IsRaycastLocationValid", IsRaycastLocationValid);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("sprite", get_sprite, set_sprite);
        L.RegVar("overrideSprite", get_overrideSprite, set_overrideSprite);
        L.RegVar("type", get_type, set_type);
        L.RegVar("preserveAspect", get_preserveAspect, set_preserveAspect);
        L.RegVar("fillCenter", get_fillCenter, set_fillCenter);
        L.RegVar("fillMethod", get_fillMethod, set_fillMethod);
        L.RegVar("fillAmount", get_fillAmount, set_fillAmount);
        L.RegVar("fillClockwise", get_fillClockwise, set_fillClockwise);
        L.RegVar("fillOrigin", get_fillOrigin, set_fillOrigin);
        L.RegVar("alphaHitTestMinimumThreshold", get_alphaHitTestMinimumThreshold, set_alphaHitTestMinimumThreshold);
        L.RegVar("useSpriteMesh", get_useSpriteMesh, set_useSpriteMesh);
        L.RegVar("defaultETC1GraphicMaterial", get_defaultETC1GraphicMaterial, null);
        L.RegVar("mainTexture", get_mainTexture, null);
        L.RegVar("hasBorder", get_hasBorder, null);
        L.RegVar("pixelsPerUnitMultiplier", get_pixelsPerUnitMultiplier, set_pixelsPerUnitMultiplier);
        L.RegVar("pixelsPerUnit", get_pixelsPerUnit, null);
        L.RegVar("material", get_material, set_material);
        L.RegVar("minWidth", get_minWidth, null);
        L.RegVar("preferredWidth", get_preferredWidth, null);
        L.RegVar("flexibleWidth", get_flexibleWidth, null);
        L.RegVar("minHeight", get_minHeight, null);
        L.RegVar("preferredHeight", get_preferredHeight, null);
        L.RegVar("flexibleHeight", get_flexibleHeight, null);
        L.RegVar("layoutPriority", get_layoutPriority, null);
        L.EndClass();
    }

    // RVA: 0x1D0BCA8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DisableSpriteOptimizations(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Image obj = (Image)ToLua.CheckObject<Image>(L, 1);
            obj.DisableSpriteOptimizations();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0BE30
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnBeforeSerialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Image obj = (Image)ToLua.CheckObject<Image>(L, 1);
            obj.OnBeforeSerialize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0BFE8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int OnAfterDeserialize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Image obj = (Image)ToLua.CheckObject<Image>(L, 1);
            obj.OnAfterDeserialize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0C1A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetNativeSize(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Image obj = (Image)ToLua.CheckObject<Image>(L, 1);
            obj.SetNativeSize();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0C358
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputHorizontal(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Image obj = (Image)ToLua.CheckObject<Image>(L, 1);
            obj.CalculateLayoutInputHorizontal();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0C510
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CalculateLayoutInputVertical(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            Image obj = (Image)ToLua.CheckObject<Image>(L, 1);
            obj.CalculateLayoutInputVertical();
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0C6C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int IsRaycastLocationValid(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 3);
            Image obj = (Image)ToLua.CheckObject<Image>(L, 1);
            Vector2 arg0 = ToLua.ToVector2(L, 2);
            Camera arg1 = (Camera)ToLua.CheckObject(L, 3, typeof(Camera));
            bool ret = obj.IsRaycastLocationValid(arg0, arg1);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0C984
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

    // RVA: 0x1D0CBC8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_sprite(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Sprite ret = ((Image)o).sprite;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sprite on a nil value"); }
    }

    // RVA: 0x1D0F844
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_sprite(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).sprite = (Sprite)ToLua.CheckObject(L, 2, typeof(Sprite));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index sprite on a nil value"); }
    }

    // RVA: 0x1D0CD70
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_overrideSprite(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Sprite ret = ((Image)o).overrideSprite;
            ToLua.PushSealed(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index overrideSprite on a nil value"); }
    }

    // RVA: 0x1D0FA60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_overrideSprite(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).overrideSprite = (Sprite)ToLua.CheckObject(L, 2, typeof(Sprite));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index overrideSprite on a nil value"); }
    }

    // RVA: 0x1D0CF28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Image.Type ret = ((Image)o).type;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index type on a nil value"); }
    }

    // RVA: 0x1D0FC7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_type(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).type = (Image.Type)ToLua.CheckObject(L, 2, typeof(Image.Type));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index type on a nil value"); }
    }

    // RVA: 0x1D0D0E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preserveAspect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Image)o).preserveAspect;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preserveAspect on a nil value"); }
    }

    // RVA: 0x1D0FEA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_preserveAspect(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).preserveAspect = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preserveAspect on a nil value"); }
    }

    // RVA: 0x1D0D2AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fillCenter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Image)o).fillCenter;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillCenter on a nil value"); }
    }

    // RVA: 0x1D10074
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fillCenter(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).fillCenter = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillCenter on a nil value"); }
    }

    // RVA: 0x1D0D800
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fillClockwise(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Image)o).fillClockwise;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillClockwise on a nil value"); }
    }

    // RVA: 0x1D10640
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fillClockwise(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).fillClockwise = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillClockwise on a nil value"); }
    }

    // RVA: 0x1D0DD5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_useSpriteMesh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Image)o).useSpriteMesh;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useSpriteMesh on a nil value"); }
    }

    // RVA: 0x1D10BB4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_useSpriteMesh(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).useSpriteMesh = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index useSpriteMesh on a nil value"); }
    }

    // RVA: 0x1D0D474
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fillMethod(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Image.FillMethod ret = ((Image)o).fillMethod;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillMethod on a nil value"); }
    }

    // RVA: 0x1D10248
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fillMethod(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).fillMethod = (Image.FillMethod)ToLua.CheckObject(L, 2, typeof(Image.FillMethod));
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillMethod on a nil value"); }
    }

    // RVA: 0x1D0D630
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fillAmount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).fillAmount;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillAmount on a nil value"); }
    }

    // RVA: 0x1D1046C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fillAmount(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).fillAmount = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillAmount on a nil value"); }
    }

    // RVA: 0x1D0DB8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_alphaHitTestMinimumThreshold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).alphaHitTestMinimumThreshold;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alphaHitTestMinimumThreshold on a nil value"); }
    }

    // RVA: 0x1D109E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_alphaHitTestMinimumThreshold(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).alphaHitTestMinimumThreshold = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index alphaHitTestMinimumThreshold on a nil value"); }
    }

    // RVA: 0x1D0E430
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelsPerUnitMultiplier(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).pixelsPerUnitMultiplier;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelsPerUnitMultiplier on a nil value"); }
    }

    // RVA: 0x1D10D88
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_pixelsPerUnitMultiplier(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).pixelsPerUnitMultiplier = (float)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelsPerUnitMultiplier on a nil value"); }
    }

    // RVA: 0x1D0D9C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fillOrigin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Image)o).fillOrigin;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillOrigin on a nil value"); }
    }

    // RVA: 0x1D10814
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fillOrigin(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).fillOrigin = (int)LuaDLL.luaL_checknumber(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fillOrigin on a nil value"); }
    }

    // RVA: 0x1D0DF24
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_defaultETC1GraphicMaterial(IntPtr L)
    {
        try
        {
            Material ret = Image.defaultETC1GraphicMaterial;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1D0E078
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_mainTexture(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Texture ret = ((Image)o).mainTexture;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index mainTexture on a nil value"); }
    }

    // RVA: 0x1D0E25C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_hasBorder(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Image)o).hasBorder;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index hasBorder on a nil value"); }
    }

    // RVA: 0x1D0E600
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_pixelsPerUnit(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).pixelsPerUnit;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index pixelsPerUnit on a nil value"); }
    }

    // RVA: 0x1D0E7E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Material ret = ((Image)o).material;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

    // RVA: 0x1D10F5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Image)o).material = (Material)ToLua.CheckObject<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

    // RVA: 0x1D0E9C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).minWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minWidth on a nil value"); }
    }

    // RVA: 0x1D0EBD8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).preferredWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredWidth on a nil value"); }
    }

    // RVA: 0x1D0EDEC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleWidth(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).flexibleWidth;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flexibleWidth on a nil value"); }
    }

    // RVA: 0x1D0F000
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_minHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).minHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index minHeight on a nil value"); }
    }

    // RVA: 0x1D0F214
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_preferredHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).preferredHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index preferredHeight on a nil value"); }
    }

    // RVA: 0x1D0F428
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_flexibleHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            float ret = ((Image)o).flexibleHeight;
            LuaDLL.lua_pushnumber(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index flexibleHeight on a nil value"); }
    }

    // RVA: 0x1D0F63C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_layoutPriority(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Image)o).layoutPriority;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index layoutPriority on a nil value"); }
    }

}
