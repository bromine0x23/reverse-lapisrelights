// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  NotificationSenderWrap
//  来源：dump_model.json + libil2cpp.so ARM64 反汇编
// =============================================================================

using System;
using LuaInterface;
using UnityEngine;

public class NotificationSenderWrap
{
    // RVA: 0x16A5D10
    public static void Register(LuaState L)
    {
        L.BeginClass(typeof(NotificationSender), typeof(MonoBehaviour), null);
        L.RegFunction("InitPush", InitPush);
        L.RegFunction("SDKVersion", SDKVersion);
        L.RegFunction("TPNSToken", TPNSToken);
        L.RegFunction("ClearCache", ClearCache);
        L.RegFunction("SetBadge", SetBadge);
        L.RegFunction("UpsertAccounts", UpsertAccounts);
        L.RegFunction("DeleteAccountsByKeys", DeleteAccountsByKeys);
        L.RegFunction("ClearAccounts", ClearAccounts);
        L.RegFunction("AppendTags", AppendTags);
        L.RegFunction("DeleteTags", DeleteTags);
        L.RegFunction("ClearTags", ClearTags);
        L.RegFunction("ClearAndAppendTags", ClearAndAppendTags);
        L.RegFunction("UpsertAttributes", UpsertAttributes);
        L.RegFunction("DeleteAttributesByKeys", DeleteAttributesByKeys);
        L.RegFunction("ClearAttributes", ClearAttributes);
        L.RegFunction("ClearAndAppendAttributes", ClearAndAppendAttributes);
        L.RegFunction("Init", Init);
        L.RegFunction("SendNotification", SendNotification);
        L.RegFunction("RemoveNotification", RemoveNotification);
        L.RegFunction("RemoveAll", RemoveAll);
        L.RegFunction("ChangeFocus", ChangeFocus);
        L.RegFunction("GetPermission", GetPermission);
        L.RegFunction("GetNotificationTime", GetNotificationTime);
        L.RegFunction("__eq", op_Equality);
        L.RegFunction("__tostring", ToLua.op_ToString);
        L.RegVar("isInitialized", get_isInitialized, set_isInitialized);
        L.RegVar("IsFocus", get_IsFocus, set_IsFocus);
        L.RegVar("questionCall", get_questionCall, set_questionCall);
        L.EndClass();
    }

    // RVA: 0x16A2FA0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int InitPush(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.InitPush();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A30E4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SDKVersion(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.SDKVersion();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A3228
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int TPNSToken(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.TPNSToken();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A336C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearCache(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.ClearCache();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A34B0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SetBadge(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            double num = LuaDLL.luaL_checknumber(L, 1);
            NotificationSender.SetBadge((int)num);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A362C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpsertAccounts(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.UpsertAccounts(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A3784
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeleteAccountsByKeys(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.DeleteAccountsByKeys(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A38DC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearAccounts(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.ClearAccounts();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A3A20
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int AppendTags(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.AppendTags(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A3B78
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeleteTags(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.DeleteTags(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A3CD0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearTags(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.ClearTags();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A3E14
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearAndAppendTags(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.ClearAndAppendTags(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A3F6C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int UpsertAttributes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.UpsertAttributes(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A40C4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int DeleteAttributesByKeys(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.DeleteAttributesByKeys(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A421C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearAttributes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.ClearAttributes();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A4360
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ClearAndAppendAttributes(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaTable table = ToLua.CheckLuaTable(L, 1);
            NotificationSender.ClearAndAppendAttributes(table);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A44B8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int Init(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            LuaFunction luaCallBack = ToLua.CheckLuaFunction(L, 1);
            NotificationSender.Init(luaCallBack);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A461C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int SendNotification(IntPtr L)
    {
        try
        {
            int count = LuaDLL.lua_gettop(L);
            if (count == 5)
            {
                double index = LuaDLL.luaL_checknumber(L, 1);
                double type = LuaDLL.luaL_checknumber(L, 2);
                string title = ToLua.CheckString(L, 3);
                string text = ToLua.CheckString(L, 4);
                double time = LuaDLL.luaL_checknumber(L, 5);
                NotificationSender.SendNotification((int)index, (int)type, title, text, (int)time, false, null);
                return 0;
            }
            if (count == 6)
            {
                double index = LuaDLL.luaL_checknumber(L, 1);
                double type = LuaDLL.luaL_checknumber(L, 2);
                string title = ToLua.CheckString(L, 3);
                string text = ToLua.CheckString(L, 4);
                double time = LuaDLL.luaL_checknumber(L, 5);
                bool focusShow = LuaDLL.luaL_checkboolean(L, 6);
                NotificationSender.SendNotification((int)index, (int)type, title, text, (int)time, focusShow, null);
                return 0;
            }
            if (count == 7)
            {
                double index = LuaDLL.luaL_checknumber(L, 1);
                double type = LuaDLL.luaL_checknumber(L, 2);
                string title = ToLua.CheckString(L, 3);
                string text = ToLua.CheckString(L, 4);
                double time = LuaDLL.luaL_checknumber(L, 5);
                bool focusShow = LuaDLL.luaL_checkboolean(L, 6);
                string icon = ToLua.CheckString(L, 7);
                NotificationSender.SendNotification((int)index, (int)type, title, text, (int)time, focusShow, icon);
                return 0;
            }
            return LuaDLL.luaL_throw(L, "invalid arguments to method: NotificationSender.SendNotification");
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A4AF8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveNotification(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            double index = LuaDLL.luaL_checknumber(L, 1);
            NotificationSender.RemoveNotification((int)index);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A4C8C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int RemoveAll(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            NotificationSender.RemoveAll();
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A4DD4
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int ChangeFocus(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            bool isFocus = LuaDLL.luaL_checkboolean(L, 1);
            NotificationSender.ChangeFocus(isFocus);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A4F5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetPermission(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 0);
            bool result = NotificationSender.GetPermission();
            LuaDLL.lua_pushboolean(L, result);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A50E0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int GetNotificationTime(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 1);
            NotificationInfo notificationInfo = (NotificationInfo)ToLua.CheckObject<NotificationInfo>(L, 1);
            DateTime result = NotificationSender.GetNotificationTime(notificationInfo);
            ToLua.PushValue<DateTime>(L, result);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A52AC
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int op_Equality(IntPtr L)
    {
        try
        {
            ToLua.CheckArgsCount(L, 2);
            object left = ToLua.ToObject(L, 1);
            object right = ToLua.ToObject(L, 2);
            LuaDLL.lua_pushboolean(L, (UnityEngine.Object)left == (UnityEngine.Object)right);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A54F0
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_isInitialized(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, NotificationSender.isInitialized);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A564C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_IsFocus(IntPtr L)
    {
        try
        {
            LuaDLL.lua_pushboolean(L, NotificationSender.IsFocus);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A57A8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int get_questionCall(IntPtr L)
    {
        try
        {
            ToLua.Push(L, NotificationSender.questionCall);
            return 1;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A5900
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_isInitialized(IntPtr L)
    {
        try
        {
            NotificationSender.isInitialized = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A5A5C
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_IsFocus(IntPtr L)
    {
        try
        {
            NotificationSender.IsFocus = LuaDLL.luaL_checkboolean(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A5BB8
    [MonoPInvokeCallback(typeof(LuaCSFunction))]
    private static int set_questionCall(IntPtr L)
    {
        try
        {
            NotificationSender.questionCall = ToLua.CheckLuaFunction(L, 2);
            return 0;
        }
        catch (Exception e)
        {
            return LuaDLL.toluaL_exception(L, e);
        }
    }

    // RVA: 0x16A6554
    public NotificationSenderWrap()
    {
    }
}
