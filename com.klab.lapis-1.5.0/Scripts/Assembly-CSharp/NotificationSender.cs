// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  NotificationSender（全局命名空间）
//  来源：dump_model.json / dump.cs + libil2cpp.so ARM64 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using LuaInterface;
using Unity.Notifications.Android;
using UnityEngine;

public class NotificationSender : MonoBehaviour
{
    private static string ICON_NAME; // 0x0
    private static Color ICON_COLOR; // 0x8
    public static bool isInitialized; // 0x18
    private static bool _isPushed; // 0x19
    private static List<NotificationInfo> _notificationInfos; // 0x20
    private static List<NotificationInfo> _tempNotification; // 0x28
    private static int _notificationId; // 0x30
    public static bool IsFocus; // 0x34
    private static LuaFunction callBack; // 0x38
    public static LuaFunction questionCall; // 0x40

    // RVA: 0x16A1BE4
    private void OnApplicationFocus(bool hasFocus)
    {
        if (questionCall != null && questionCall.GetReference() >= 1 && hasFocus)
        {
            questionCall.Call();
            questionCall.Dispose();
            questionCall = null;
        }

        ChangeFocus(hasFocus);
    }

    // RVA: 0x16A21C4
    public static void InitPush()
    {
    }

    // RVA: 0x16A21C8
    public static void SDKVersion()
    {
    }

    // RVA: 0x16A21CC
    public static void TPNSToken()
    {
    }

    // RVA: 0x16A21D0
    public static void ClearCache()
    {
    }

    // RVA: 0x16A21D4
    public static void SetBadge(int num)
    {
    }

    // RVA: 0x16A21D8
    public static void UpsertAccounts(LuaTable table)
    {
    }

    // RVA: 0x16A21DC
    public static void DeleteAccountsByKeys(LuaTable table)
    {
    }

    // RVA: 0x16A21E0
    public static void ClearAccounts()
    {
    }

    // RVA: 0x16A21E4
    public static void AppendTags(LuaTable table)
    {
    }

    // RVA: 0x16A21E8
    public static void DeleteTags(LuaTable table)
    {
    }

    // RVA: 0x16A21EC
    public static void ClearTags()
    {
    }

    // RVA: 0x16A21F0
    public static void ClearAndAppendTags(LuaTable table)
    {
    }

    // RVA: 0x16A21F4
    public static void UpsertAttributes(LuaTable table)
    {
    }

    // RVA: 0x16A21F8
    public static void DeleteAttributesByKeys(LuaTable table)
    {
    }

    // RVA: 0x16A21FC
    public static void ClearAttributes()
    {
    }

    // RVA: 0x16A2200
    public static void ClearAndAppendAttributes(LuaTable table)
    {
    }

    // RVA: 0x16A2204
    public static void Init(LuaFunction luaCallBack)
    {
        if (isInitialized)
        {
            return;
        }

        callBack = luaCallBack;
        _notificationInfos = new List<NotificationInfo>();
        _tempNotification = new List<NotificationInfo>();
        _notificationId = 1;

        GameObject existing = GameObject.Find("NotificationBehaviour");
        if (!existing)
        {
            ResetNotificationChannel();
            GameObject go = new GameObject("NotificationBehaviour");
            DontDestroyOnLoad(go.AddComponent<NotificationSender>());
        }

        isInitialized = true;
    }

    // RVA: 0x16A23F0
    private static void ResetNotificationChannel()
    {
        AndroidNotificationCenter.CancelAllNotifications();
        AndroidNotificationChannel channel = new AndroidNotificationChannel
        {
            Id = "channel_id",
            Name = "通知の表示",
            Description = "Generic notifications",
            Importance = Importance.High,
            CanBypassDnd = true,
            CanShowBadge = false,
            EnableLights = true,
            EnableVibration = false,
            LockScreenVisibility = LockScreenVisibility.Public
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }

    // RVA: 0x16A24BC
    public static void SendNotification(int index, int type, string title, string text, int time, bool focusShow = false, string icon = null)
    {
        NotificationInfo notificationInfo = new NotificationInfo();
        notificationInfo.title = title;
        notificationInfo.text = text;
        notificationInfo.index = index;
        notificationInfo.icon = icon;
        notificationInfo.time = time;
        notificationInfo.type = type;
        notificationInfo.focusShow = focusShow;

        if (focusShow)
        {
            SendNotification(notificationInfo);
            return;
        }

        Debug.Log("[Push]===============存入临时列表中");
        _tempNotification.Add(notificationInfo);
    }

    // RVA: 0x16A2988
    public static void RemoveNotification(int index)
    {
        for (int i = 0; i < _tempNotification.Count; i++)
        {
            if (_tempNotification[i].index == index)
            {
                _tempNotification.RemoveAt(i);
                Debug.Log("[Push]===============临时列表移除推送");
                return;
            }
        }

        for (int i = 0; i < _notificationInfos.Count; i++)
        {
            if (_notificationInfos[i].index == index)
            {
                AndroidNotificationCenter.CancelNotification(_notificationInfos[i].id);
                _notificationInfos.RemoveAt(i);
                Debug.Log("[Push]===============移除推送");
                return;
            }
        }
    }

    // RVA: 0x16A2C18
    public static void RemoveAll()
    {
        _notificationInfos.Clear();
        _tempNotification.Clear();
        AndroidNotificationCenter.CancelAllScheduledNotifications();
    }

    // RVA: 0x16A261C
    private static void SendNotification(NotificationInfo notificationInfo)
    {
        double nowSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds;
        if (nowSeconds > notificationInfo.time)
        {
            Debug.Log(string.Concat("[Push]===============时间设置小于当前时间：", notificationInfo.time));
            return;
        }

        for (int i = 0; i < _notificationInfos.Count; i++)
        {
            if (_notificationInfos[i].index == notificationInfo.index)
            {
                Debug.Log("[Push]===============同类型消息只能弹一次");
                return;
            }
        }

        DateTime fireTime = GetNotificationTime(notificationInfo);
        _notificationId++;

        AndroidNotification notification = new AndroidNotification
        {
            Title = notificationInfo.title,
            Text = notificationInfo.text,
            SmallIcon = ICON_NAME,
            FireTime = fireTime,
            LargeIcon = ICON_NAME,
            Color = ICON_COLOR,
            ShouldAutoCancel = true,
            ShowTimestamp = true
        };

        notificationInfo.id = AndroidNotificationCenter.SendNotification(notification, "channel_id");
        _notificationInfos.Add(notificationInfo);
    }

    // RVA: 0x16A1CE0
    public static void ChangeFocus(bool IsFocus)
    {
        if (IsFocus)
        {
            for (int i = 0; i < _notificationInfos.Count; i++)
            {
                NotificationInfo info = _notificationInfos[i];
                if (info.focusShow)
                {
                    continue;
                }

                double nowSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds;
                if (nowSeconds <= (double)info.time)
                {
                    Debug.Log("[Push]===============前台不可见存入临时列表");
                    AndroidNotificationCenter.CancelNotification(info.id);
                    _tempNotification.Add(info);
                }
                else
                {
                    Debug.Log(string.Concat("[Push]===============完成推送:", info.title, "  :时间", info.time));
                    callBack.Call<int, int, int>(info.index, info.type, info.time);
                }

                _notificationInfos.RemoveAt(i);
            }
        }
        else
        {
            for (int i = 0; i < _tempNotification.Count; i++)
            {
                Debug.Log("[Push]===============退入后台 临时列表转存");
                SendNotification(_tempNotification[i]);
            }

            _tempNotification.Clear();
        }
    }

    // RVA: 0x16A2DE4
    public static bool GetPermission()
    {
        AndroidNotificationChannel channel = AndroidNotificationCenter.GetNotificationChannel("channel_id");
        if (!channel.Enabled)
        {
            return false;
        }

        return OzSDKManager.Instance.CheckNotifySetting();
    }

    // RVA: 0x16A2CD4
    public static DateTime GetNotificationTime(NotificationInfo notificationInfo)
    {
        DateTime result = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            .AddSeconds(notificationInfo.time)
            .ToLocalTime();
        Debug.Log(string.Concat("[Push]===============时间为:", result.ToLongTimeString()));
        return result;
    }

    // RVA: 0x16A2F10
    public NotificationSender()
    {
    }

    // RVA: 0x16A2F18
    static NotificationSender()
    {
        ICON_NAME = "notification_icon";
        ICON_COLOR = Color.red;
        _notificationId = 1;
        IsFocus = true;
    }
}
