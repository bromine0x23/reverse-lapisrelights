// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x19983B0
using System;
using LuaInterface;

public class BehaviourDataWrap
{
    // RVA: 0x1997F34
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(BehaviourData), typeof(object), null);
        L.RegFunction("New", _CreateBehaviourData);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("ShowInVoiceList", get_ShowInVoiceList, null);
        L.RegVar("VoiceName", get_VoiceName, null);
        L.RegVar("Level", get_Level, null);
        L.RegVar("WordsID", get_WordsID, null);
        L.RegVar("EmojiID", get_EmojiID, null);
        L.RegVar("AnimClip", get_AnimClip, null);
        L.RegVar("CrossFadeTime", get_CrossFadeTime, null);
        L.RegVar("UseFixedTime", get_UseFixedTime, null);
        L.RegVar("SoundEvent", get_SoundEvent, null);
        L.RegVar("ShowExtraAvatar", get_ShowExtraAvatar, null);
        L.RegVar("ExpressionEvents", get_ExpressionEvents, null);
        L.RegVar("ExpressionEffectEvents", get_ExpressionEffectEvents, null);
        L.EndClass();
    }

    // RVA: 0x199689C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateBehaviourData(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: BehaviourData.New");
            ToLua.PushObject(L, new BehaviourData());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x1996A50
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShowInVoiceList(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((BehaviourData)o).ShowInVoiceList);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShowInVoiceList on a nil value"); }
    }

    // RVA: 0x1996C18
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_VoiceName(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((BehaviourData)o).VoiceName);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index VoiceName on a nil value"); }
    }

    // RVA: 0x1996DDC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_Level(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((BehaviourData)o).Level);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index Level on a nil value"); }
    }

    // RVA: 0x1996FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_WordsID(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushinteger(L, ((BehaviourData)o).WordsID);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index WordsID on a nil value"); }
    }

    // RVA: 0x1997164
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_EmojiID(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((BehaviourData)o).EmojiID);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index EmojiID on a nil value"); }
    }

    // RVA: 0x1997328
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_AnimClip(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushSealed(L, ((BehaviourData)o).AnimClip);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index AnimClip on a nil value"); }
    }

    // RVA: 0x19974D0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_CrossFadeTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushnumber(L, ((BehaviourData)o).CrossFadeTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index CrossFadeTime on a nil value"); }
    }

    // RVA: 0x19976A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_UseFixedTime(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((BehaviourData)o).UseFixedTime);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index UseFixedTime on a nil value"); }
    }

    // RVA: 0x1997868
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_SoundEvent(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((BehaviourData)o).SoundEvent);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index SoundEvent on a nil value"); }
    }

    // RVA: 0x1997A2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ShowExtraAvatar(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushboolean(L, ((BehaviourData)o).ShowExtraAvatar);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ShowExtraAvatar on a nil value"); }
    }

    // RVA: 0x1997BF4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExpressionEvents(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((BehaviourData)o).ExpressionEvents);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionEvents on a nil value"); }
    }

    // RVA: 0x1997D94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_ExpressionEffectEvents(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.Push(L, ((BehaviourData)o).ExpressionEffectEvents);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index ExpressionEffectEvents on a nil value"); }
    }
}
