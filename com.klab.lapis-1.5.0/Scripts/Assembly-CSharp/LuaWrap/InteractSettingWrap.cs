// Assembly-CSharp 1.5.0 — IDA ARM64，默认构造 RVA: 0x1762D80
using System;
using System.Collections.Generic;
using LuaInterface;

public class InteractSettingWrap
{
    // RVA: 0x1762164
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(InteractSetting), typeof(UnityEngine.ScriptableObject), null);
        L.RegFunction("New", _CreateInteractSetting);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("m_SoundBank", get_m_SoundBank, set_m_SoundBank);
        L.RegVar("m_VowelAsset", get_m_VowelAsset, set_m_VowelAsset);
        L.RegVar("m_AvatarId", get_m_AvatarId, set_m_AvatarId);
        L.RegVar("m_IdleBehaviours", get_m_IdleBehaviours, set_m_IdleBehaviours);
        L.RegVar("m_HelloMorningBehaviours", get_m_HelloMorningBehaviours, set_m_HelloMorningBehaviours);
        L.RegVar("m_HelloNightBehaviours", get_m_HelloNightBehaviours, set_m_HelloNightBehaviours);
        L.RegVar("m_ReadySendGiftToPlayerBehaviours", get_m_ReadySendGiftToPlayerBehaviours, set_m_ReadySendGiftToPlayerBehaviours);
        L.RegVar("m_SendGiftToPlayerBehaviours", get_m_SendGiftToPlayerBehaviours, set_m_SendGiftToPlayerBehaviours);
        L.RegVar("m_SendGiftBehaviours", get_m_SendGiftBehaviours, set_m_SendGiftBehaviours);
        L.RegVar("m_FavouriteBehaviours", get_m_FavouriteBehaviours, set_m_FavouriteBehaviours);
        L.RegVar("m_TouchHeadBehaviours", get_m_TouchHeadBehaviours, set_m_TouchHeadBehaviours);
        L.RegVar("m_TapHeadBehaviours", get_m_TapHeadBehaviours, set_m_TapHeadBehaviours);
        L.RegVar("m_TapBodyBehaviours", get_m_TapBodyBehaviours, set_m_TapBodyBehaviours);
        L.RegVar("m_GetGiftBehaviours", get_m_GetGiftBehaviours, set_m_GetGiftBehaviours);
        L.RegVar("m_LevelUpBehaviours", get_m_LevelUpBehaviours, set_m_LevelUpBehaviours);
        L.RegVar("m_RankUpBehaviours", get_m_RankUpBehaviours, set_m_RankUpBehaviours);
        L.RegVar("m_SupremeBehaviours", get_m_SupremeBehaviours, set_m_SupremeBehaviours);
        L.RegVar("m_ChangeSuitBehaviours", get_m_ChangeSuitBehaviours, set_m_ChangeSuitBehaviours);
        L.RegVar("m_ChangeHeadSuitBehaviours", get_m_ChangeHeadSuitBehaviours, set_m_ChangeHeadSuitBehaviours);
        L.RegVar("m_ChangeBackSuitBehaviours", get_m_ChangeBackSuitBehaviours, set_m_ChangeBackSuitBehaviours);
        L.RegVar("m_ChangeSuitIdleBehaviours", get_m_ChangeSuitIdleBehaviours, set_m_ChangeSuitIdleBehaviours);
        L.RegVar("m_BirthdayGiftBehaviours", get_m_BirthdayGiftBehaviours, set_m_BirthdayGiftBehaviours);
        L.RegVar("m_BirthdaySendBehaviours", get_m_BirthdaySendBehaviours, set_m_BirthdaySendBehaviours);
        L.RegVar("m_HelloAfternoonBehaviours", get_m_HelloAfternoonBehaviours, set_m_HelloAfternoonBehaviours);
        L.RegVar("m_HelloZeroDayBehaviours", get_m_HelloZeroDayBehaviours, set_m_HelloZeroDayBehaviours);
        L.RegVar("m_BirthdayPlayerSendBehaviours", get_m_BirthdayPlayerSendBehaviours, set_m_BirthdayPlayerSendBehaviours);
        L.EndClass();
    }

    // RVA: 0x175C1F8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int _CreateInteractSetting(IntPtr L)
    {
        try
        {
            if (LuaDLL.lua_gettop(L) != 0)
                return LuaDLL.luaL_throw(L, "invalid arguments to ctor method: InteractSetting.New");
            ToLua.PushObject(L, new InteractSetting());
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e); }
    }

    // RVA: 0x175C3B0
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

    // RVA: 0x175C5F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_SoundBank(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((InteractSetting)o).m_SoundBank);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SoundBank on a nil value"); }
    }

    // RVA: 0x175F0A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_SoundBank(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_SoundBank = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SoundBank on a nil value"); }
    }

    // RVA: 0x175C7B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_VowelAsset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((InteractSetting)o).m_VowelAsset);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_VowelAsset on a nil value"); }
    }

    // RVA: 0x175F244
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_VowelAsset(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_VowelAsset = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_VowelAsset on a nil value"); }
    }

    // RVA: 0x175C97C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_AvatarId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            LuaDLL.lua_pushstring(L, ((InteractSetting)o).m_AvatarId);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_AvatarId on a nil value"); }
    }

    // RVA: 0x175F3E8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_AvatarId(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_AvatarId = ToLua.CheckString(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_AvatarId on a nil value"); }
    }

    // RVA: 0x175CB40
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_IdleBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_IdleBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_IdleBehaviours on a nil value"); }
    }

    // RVA: 0x175F58C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_IdleBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_IdleBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_IdleBehaviours on a nil value"); }
    }

    // RVA: 0x175CCE0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_HelloMorningBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_HelloMorningBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloMorningBehaviours on a nil value"); }
    }

    // RVA: 0x175F774
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_HelloMorningBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_HelloMorningBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloMorningBehaviours on a nil value"); }
    }

    // RVA: 0x175CE80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_HelloNightBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_HelloNightBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloNightBehaviours on a nil value"); }
    }

    // RVA: 0x175F95C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_HelloNightBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_HelloNightBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloNightBehaviours on a nil value"); }
    }

    // RVA: 0x175D020
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ReadySendGiftToPlayerBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_ReadySendGiftToPlayerBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ReadySendGiftToPlayerBehaviours on a nil value"); }
    }

    // RVA: 0x175FB44
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ReadySendGiftToPlayerBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_ReadySendGiftToPlayerBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ReadySendGiftToPlayerBehaviours on a nil value"); }
    }

    // RVA: 0x175D1C0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_SendGiftToPlayerBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_SendGiftToPlayerBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SendGiftToPlayerBehaviours on a nil value"); }
    }

    // RVA: 0x175FD2C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_SendGiftToPlayerBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_SendGiftToPlayerBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SendGiftToPlayerBehaviours on a nil value"); }
    }

    // RVA: 0x175D360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_SendGiftBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_SendGiftBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SendGiftBehaviours on a nil value"); }
    }

    // RVA: 0x175FF14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_SendGiftBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_SendGiftBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SendGiftBehaviours on a nil value"); }
    }

    // RVA: 0x175D500
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_FavouriteBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_FavouriteBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_FavouriteBehaviours on a nil value"); }
    }

    // RVA: 0x17600FC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_FavouriteBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_FavouriteBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_FavouriteBehaviours on a nil value"); }
    }

    // RVA: 0x175D6A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_TouchHeadBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_TouchHeadBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_TouchHeadBehaviours on a nil value"); }
    }

    // RVA: 0x17602E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_TouchHeadBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_TouchHeadBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_TouchHeadBehaviours on a nil value"); }
    }

    // RVA: 0x175D840
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_TapHeadBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_TapHeadBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_TapHeadBehaviours on a nil value"); }
    }

    // RVA: 0x17604CC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_TapHeadBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_TapHeadBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_TapHeadBehaviours on a nil value"); }
    }

    // RVA: 0x175D9E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_TapBodyBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_TapBodyBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_TapBodyBehaviours on a nil value"); }
    }

    // RVA: 0x17606B4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_TapBodyBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_TapBodyBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_TapBodyBehaviours on a nil value"); }
    }

    // RVA: 0x175DB80
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_GetGiftBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_GetGiftBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_GetGiftBehaviours on a nil value"); }
    }

    // RVA: 0x176089C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_GetGiftBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_GetGiftBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_GetGiftBehaviours on a nil value"); }
    }

    // RVA: 0x175DD20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_LevelUpBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_LevelUpBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_LevelUpBehaviours on a nil value"); }
    }

    // RVA: 0x1760A84
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_LevelUpBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_LevelUpBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_LevelUpBehaviours on a nil value"); }
    }

    // RVA: 0x175DEC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_RankUpBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_RankUpBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_RankUpBehaviours on a nil value"); }
    }

    // RVA: 0x1760C6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_RankUpBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_RankUpBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_RankUpBehaviours on a nil value"); }
    }

    // RVA: 0x175E060
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_SupremeBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_SupremeBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SupremeBehaviours on a nil value"); }
    }

    // RVA: 0x1760E54
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_SupremeBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_SupremeBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_SupremeBehaviours on a nil value"); }
    }

    // RVA: 0x175E200
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ChangeSuitBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_ChangeSuitBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeSuitBehaviours on a nil value"); }
    }

    // RVA: 0x176103C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ChangeSuitBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_ChangeSuitBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeSuitBehaviours on a nil value"); }
    }

    // RVA: 0x175E3A0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ChangeHeadSuitBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_ChangeHeadSuitBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeHeadSuitBehaviours on a nil value"); }
    }

    // RVA: 0x1761224
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ChangeHeadSuitBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_ChangeHeadSuitBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeHeadSuitBehaviours on a nil value"); }
    }

    // RVA: 0x175E540
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ChangeBackSuitBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_ChangeBackSuitBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeBackSuitBehaviours on a nil value"); }
    }

    // RVA: 0x176140C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ChangeBackSuitBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_ChangeBackSuitBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeBackSuitBehaviours on a nil value"); }
    }

    // RVA: 0x175E6E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_ChangeSuitIdleBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_ChangeSuitIdleBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeSuitIdleBehaviours on a nil value"); }
    }

    // RVA: 0x17615F4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_ChangeSuitIdleBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_ChangeSuitIdleBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_ChangeSuitIdleBehaviours on a nil value"); }
    }

    // RVA: 0x175E880
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_BirthdayGiftBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_BirthdayGiftBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_BirthdayGiftBehaviours on a nil value"); }
    }

    // RVA: 0x17617DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_BirthdayGiftBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_BirthdayGiftBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_BirthdayGiftBehaviours on a nil value"); }
    }

    // RVA: 0x175EA20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_BirthdaySendBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_BirthdaySendBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_BirthdaySendBehaviours on a nil value"); }
    }

    // RVA: 0x17619C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_BirthdaySendBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_BirthdaySendBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_BirthdaySendBehaviours on a nil value"); }
    }

    // RVA: 0x175EBC0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_HelloAfternoonBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_HelloAfternoonBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloAfternoonBehaviours on a nil value"); }
    }

    // RVA: 0x1761BAC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_HelloAfternoonBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_HelloAfternoonBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloAfternoonBehaviours on a nil value"); }
    }

    // RVA: 0x175ED60
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_HelloZeroDayBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_HelloZeroDayBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloZeroDayBehaviours on a nil value"); }
    }

    // RVA: 0x1761D94
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_HelloZeroDayBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_HelloZeroDayBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_HelloZeroDayBehaviours on a nil value"); }
    }

    // RVA: 0x175EF00
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_m_BirthdayPlayerSendBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ToLua.PushObject(L, ((InteractSetting)o).m_BirthdayPlayerSendBehaviours);
            return 1;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_BirthdayPlayerSendBehaviours on a nil value"); }
    }

    // RVA: 0x1761F7C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_m_BirthdayPlayerSendBehaviours(IntPtr L)
    {
        object o = null;
        try
        {
            o = ToLua.ToObject(L, 1);
            ((InteractSetting)o).m_BirthdayPlayerSendBehaviours = (BehaviourGroup)ToLua.CheckObject<BehaviourGroup>(L, 2);
            return 0;
        }
        catch (Exception e) { return LuaDLL.toluaL_exception(L, e, o, "attempt to index m_BirthdayPlayerSendBehaviours on a nil value"); }
    }
}
