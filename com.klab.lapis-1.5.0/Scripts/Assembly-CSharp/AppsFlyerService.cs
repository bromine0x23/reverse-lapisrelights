// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerService
//  AppsFlyer 初始化与事件埋点封装。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using System.Collections.Generic;
using AppsFlyerSDK;
using UnityEngine;

public class AppsFlyerService
{
    private const string AppsFlyerDevKey = "Z8X73UaN5jntwk2U7oua3L";
    private const string AppID = "";
    private static bool isInitialized;
    private static long userId;
    private static MonoBehaviour instance;

    // RVA: 0x1CC7D08
    public static void InilializeInstance()
    {
        if (instance == null)
        {
            instance = new GameObject("AppsFlyerInstance")
                .AddComponent<AppsFlyerObjectScript>()
                .GetComponent<MonoBehaviour>();
        }
    }

    // RVA: 0x1CC1AE8
    public static void Initialize(MonoBehaviour obj = null)
    {
        AppsFlyer.setIsDebug(false);
        AppsFlyer.initSDK(AppsFlyerDevKey, null, instance);
        AppsFlyer.startSDK();
        isInitialized = true;
    }

    // RVA: 0x1CC7E2C
    public static void TrackPurchaseEvent(string revenue, string content_type,
        string content_id, string currency)
    {
        Debug.LogWarning("AppsFlyer TrackPurchaseEvent= " + content_type);
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_revenue", revenue);
        eventValues.Add("af_content_type", content_type);
        eventValues.Add("af_content_id", content_id);
        eventValues.Add("af_currency", currency);
        eventValues.Add("af_customer_user_id", userId.ToString());
        AppsFlyer.sendEvent("af_purchase", eventValues);
    }

    // RVA: 0x1CC7FF8
    public static void TrackStartUpComplete()
    {
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_param_1", "kpi_install");
        AppsFlyer.sendEvent("af_complete_registration", eventValues);
    }

    // RVA: 0x1CC80BC
    public static void TrackTutorialEvent()
    {
        Debug.LogWarning("AppsFlyer TrackTutorialEvent= " + userId);
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_param_1", "tutorial_finish");
        eventValues.Add("af_customer_user_id", userId.ToString());
        AppsFlyer.sendEvent("af_tutorial_completion", eventValues);
    }

    // RVA: 0x1CC8250
    public static void TrackEvtRegist()
    {
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_regist", "first_regist");
        eventValues.Add("af_customer_user_id", userId.ToString());
        AppsFlyer.sendEvent("af_regist_completion", eventValues);
    }

    // RVA: 0x1CC836C
    public static void SetCustomerUserID(long user_id)
    {
        Debug.LogWarning("AppsFlyer SetCustomerUserID= " + user_id);
        userId = user_id;
        AppsFlyer.setCustomerUserId(userId.ToString());
    }

    // RVA: 0x1CC8488
    public static void TrackEvtlogin(int user_id)
    {
        userId = user_id;
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_login", "login");
        eventValues.Add("af_customer_user_id", user_id.ToString());
        AppsFlyer.sendEvent("af_login_completion", eventValues);
    }

    // RVA: 0x1CC1B9C
    public static void TrackEvtAppOpen()
    {
        Debug.LogWarning("TrackEvt--->> TrackEvtAppOpen");
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        AppsFlyer.sendEvent("af_app_opened", eventValues);
    }

    // RVA: 0x1CC85B8
    public static void SendStoryFirstTimeClear(string chapterId, string number)
    {
        Debug.LogWarning("TrackEvt SendStoryFirstTimeClear--->>" + chapterId +
            " number=" + number);
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_param_1", chapterId);
        eventValues.Add("af_param_2", number);
        AppsFlyer.sendEvent("af_story_first_time_cleared", eventValues);
    }

    // RVA: 0x1CC86FC
    public static void SendGachaFinished(string id)
    {
        Debug.LogWarning("TrackEvt SendGachaFinished--->>" + id);
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_content_id", id);
        AppsFlyer.sendEvent("af_update", eventValues);
    }

    // RVA: 0x1CC8808
    public static void SendJoinClub(string jionedSts, string charactorId)
    {
        Debug.LogWarning("TrackEvt SendJoinClub--->>" + jionedSts +
            " charactorId=" + charactorId);
        Dictionary<string, string> eventValues = new Dictionary<string, string>();
        eventValues.Add("af_content_id", charactorId);
        eventValues.Add("af_param_1", jionedSts);
        AppsFlyer.sendEvent("af_club_jion", eventValues);
    }

    // RVA: 0x1CC894C
    public AppsFlyerService()
    {
    }

    // RVA: 0x1CC8954
    static AppsFlyerService()
    {
        userId = 0;
        instance = null;
    }
}
