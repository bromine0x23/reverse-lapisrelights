// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerObjectScript
//  AppsFlyer 初始化与转换数据/深链回调桥接。
//  来源：dump_model.json + IDA ARM64。
// =============================================================================

using AppsFlyerSDK;
using UnityEngine;

public class AppsFlyerObjectScript : MonoBehaviour, IAppsFlyerConversionData
{
    public string devKey;
    public string appID;
    public bool isDebug;
    public bool getConversionData;

    // RVA: 0x1CC1A0C
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    // RVA: 0x1CC1A88
    private void Start()
    {
        AppsFlyerService.Initialize(null);
        AppsFlyerService.TrackEvtAppOpen();
    }

    // RVA: 0x1CC1C60
    public void onConversionDataSuccess(string conversionData)
    {
        AppsFlyer.AFLog("didReceiveConversionData", conversionData);
        AppsFlyer.CallbackStringToDictionary(conversionData);
    }

    // RVA: 0x1CC1E28
    public void onConversionDataFail(string error)
    {
        AppsFlyer.AFLog("didReceiveConversionDataWithError", error);
    }

    // RVA: 0x1CC1E98
    public void onAppOpenAttribution(string attributionData)
    {
        AppsFlyer.AFLog("onAppOpenAttribution", attributionData);
        AppsFlyer.CallbackStringToDictionary(attributionData);
    }

    // RVA: 0x1CC1F10
    public void onAppOpenAttributionFailure(string error)
    {
        AppsFlyer.AFLog("onAppOpenAttributionFailure", error);
    }

    // RVA: 0x1CC1F80
    public AppsFlyerObjectScript()
    {
    }
}
