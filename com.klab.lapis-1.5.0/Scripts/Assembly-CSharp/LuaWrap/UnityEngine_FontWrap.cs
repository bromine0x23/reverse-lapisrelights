// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x24B9380
using System;
using LuaInterface;
using UnityEngine;

public class UnityEngine_FontWrap
{
    // RVA: 0x24B8D84
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(Font), typeof(UnityEngine.Object), null);
        L.RegFunction("CreateDynamicFontFromOSFont", CreateDynamicFontFromOSFont);
        L.RegFunction("GetMaxVertsForString", GetMaxVertsForString);
        L.RegFunction("HasCharacter", HasCharacter);
        L.RegFunction("GetOSInstalledFontNames", GetOSInstalledFontNames);
        L.RegFunction("GetPathsToOSFonts", GetPathsToOSFonts);
        L.RegFunction("GetCharacterInfo", GetCharacterInfo);
        L.RegFunction("RequestCharactersInTexture", RequestCharactersInTexture);
        L.RegFunction("New", _CreateUnityEngine_Font);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("material", get_material, set_material);
        L.RegVar("fontNames", get_fontNames, set_fontNames);
        L.RegVar("dynamic", get_dynamic, null);
        L.RegVar("ascent", get_ascent, null);
        L.RegVar("fontSize", get_fontSize, null);
        L.RegVar("characterInfo", get_characterInfo, set_characterInfo);
        L.RegVar("lineHeight", get_lineHeight, null);
        L.RegVar("textureRebuilt", get_textureRebuilt, set_textureRebuilt);
        L.EndClass();
    }

    // RVA: 0x24B60D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateUnityEngine_Font(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 0)
            {
                ToLua.PushSealed(L, new Font());
                return 1;
            }
            else if (LuaDLL.lua_gettop(L) == 1)
            {
                string arg0 = ToLua.CheckString(L, 1);
                ToLua.PushSealed(L, new Font(arg0));
                return 1;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: UnityEngine.Font.New");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B6310
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int CreateDynamicFontFromOSFont(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 2)
            {
                if (TypeChecker.CheckTypes<string>(L, 1))
                {
                    string arg0 = ToLua.ToString(L, 1);
                    int arg1 = (int)LuaDLL.lua_tonumber(L, 2);
                    Font ret = Font.CreateDynamicFontFromOSFont(arg0, arg1);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                else if (TypeChecker.CheckTypes<string[]>(L, 1))
                {
                    string[] arg0 = ToLua.ToStringArray(L, 1);
                    int arg1 = (int)LuaDLL.lua_tonumber(L, 2);
                    Font ret = Font.CreateDynamicFontFromOSFont(arg0, arg1);
                    ToLua.PushSealed(L, ret);
                    return 1;
                }
                else
                    return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Font.CreateDynamicFontFromOSFont");
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Font.CreateDynamicFontFromOSFont");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B6634
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetMaxVertsForString(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            string arg0 = ToLua.CheckString(L, 1);
            int ret = Font.GetMaxVertsForString(arg0);
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B67B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int HasCharacter(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            Font obj = (Font)ToLua.CheckObject(L, 1, typeof(Font));
            char arg0 = (char)LuaDLL.luaL_checknumber(L, 2);
            bool ret = obj.HasCharacter(arg0);
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B69C8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetOSInstalledFontNames(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string[] ret = Font.GetOSInstalledFontNames();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B6B0C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPathsToOSFonts(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            string[] ret = Font.GetPathsToOSFonts();
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B6C50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetCharacterInfo(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 5)
            {
                Font obj = (Font)ToLua.CheckObject(L, 1, typeof(Font));
                char arg0 = (char)LuaDLL.luaL_checknumber(L, 2);
                CharacterInfo arg1;
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 4);
                FontStyle arg3 = (FontStyle)ToLua.CheckObject(L, 5, typeof(FontStyle));
                bool ret = obj.GetCharacterInfo(arg0, out arg1, arg2, arg3);
                LuaDLL.lua_pushboolean(L, ret);
                ToLua.PushValue(L, arg1);
                return 2;
            }
            else if (LuaDLL.lua_gettop(L) == 4)
            {
                Font obj = (Font)ToLua.CheckObject(L, 1, typeof(Font));
                char arg0 = (char)LuaDLL.luaL_checknumber(L, 2);
                CharacterInfo arg1;
                int arg2 = (int)LuaDLL.luaL_checknumber(L, 4);
                bool ret = obj.GetCharacterInfo(arg0, out arg1, arg2);
                LuaDLL.lua_pushboolean(L, ret);
                ToLua.PushValue(L, arg1);
                return 2;
            }
            else if (LuaDLL.lua_gettop(L) == 3)
            {
                Font obj = (Font)ToLua.CheckObject(L, 1, typeof(Font));
                char arg0 = (char)LuaDLL.luaL_checknumber(L, 2);
                CharacterInfo arg1;
                bool ret = obj.GetCharacterInfo(arg0, out arg1);
                LuaDLL.lua_pushboolean(L, ret);
                ToLua.PushValue(L, arg1);
                return 2;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Font.GetCharacterInfo");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B7284
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RequestCharactersInTexture(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) == 4)
            {
                Font obj = (Font)ToLua.CheckObject(L, 1, typeof(Font));
                string arg0 = ToLua.CheckString(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                FontStyle arg2 = (FontStyle)ToLua.CheckObject(L, 4, typeof(FontStyle));
                obj.RequestCharactersInTexture(arg0, arg1, arg2);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 3)
            {
                Font obj = (Font)ToLua.CheckObject(L, 1, typeof(Font));
                string arg0 = ToLua.CheckString(L, 2);
                int arg1 = (int)LuaDLL.luaL_checknumber(L, 3);
                obj.RequestCharactersInTexture(arg0, arg1);
                return 0;
            }
            else if (LuaDLL.lua_gettop(L) == 2)
            {
                Font obj = (Font)ToLua.CheckObject(L, 1, typeof(Font));
                string arg0 = ToLua.CheckString(L, 2);
                obj.RequestCharactersInTexture(arg0);
                return 0;
            }
            else
                return LuaDLL.luaL_throw(L, "invalid arguments to method: UnityEngine.Font.RequestCharactersInTexture");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B7754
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

    // RVA: 0x24B7998
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            Material ret = ((Font)o).material;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

    // RVA: 0x24B8610
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_material(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Font)o).material = (Material)ToLua.CheckObject<Material>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index material on a nil value"); }
    }

    // RVA: 0x24B7B2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontNames(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            string[] ret = ((Font)o).fontNames;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fontNames on a nil value"); }
    }

    // RVA: 0x24B87F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_fontNames(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Font)o).fontNames = ToLua.CheckStringArray(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fontNames on a nil value"); }
    }

    // RVA: 0x24B7CC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_dynamic(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            bool ret = ((Font)o).dynamic;
            LuaDLL.lua_pushboolean(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index dynamic on a nil value"); }
    }

    // RVA: 0x24B7E78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ascent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Font)o).ascent;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ascent on a nil value"); }
    }

    // RVA: 0x24B8030
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_fontSize(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Font)o).fontSize;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index fontSize on a nil value"); }
    }

    // RVA: 0x24B81E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_characterInfo(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            CharacterInfo[] ret = ((Font)o).characterInfo;
            ToLua.Push(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index characterInfo on a nil value"); }
    }

    // RVA: 0x24B8988
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_characterInfo(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((Font)o).characterInfo = (CharacterInfo[])ToLua.CheckStructArray<CharacterInfo>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index characterInfo on a nil value"); }
    }

    // RVA: 0x24B837C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_lineHeight(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            int ret = ((Font)o).lineHeight;
            LuaDLL.lua_pushinteger(L, ret);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index lineHeight on a nil value"); }
    }

    // RVA: 0x24B8534
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_textureRebuilt(IntPtr L)
    {
        try
        {
            ToLua.Push(L, new EventObject(typeof(Action<Font>)));
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x24B8B28
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_textureRebuilt(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_isuserdata(L, 2) != 0)
            {
                EventObject ev = ToLua.ToObject(L, 2) as EventObject;
                if (ev != null)
                {
                    if (ev.op == EventOp.Add)
                        Font.textureRebuilt += (Action<Font>)ev.func;
                    else if (ev.op == EventOp.Sub)
                        Font.textureRebuilt -= (Action<Font>)ev.func;
                    return 0;
                }
            }
            return LuaDLL.luaL_throw(L, "The event 'UnityEngine.Font.textureRebuilt' can only appear on the left hand side of += or -= when used outside of the type 'UnityEngine.Font'");
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

}
