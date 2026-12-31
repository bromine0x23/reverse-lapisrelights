// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerSDK.AppsFlyer
//  来源：dump_model.json + IDA ARM64（appsflyer.json，119 条 procedure_assembly）
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace AppsFlyerSDK
{
    public class AppsFlyer : MonoBehaviour
    {
        public static readonly string kAppsFlyerPluginVersion;
        public static string CallBackObjectName;
        private static EventHandler onRequestResponse;   // 0x10
        private static EventHandler onInAppResponse;     // 0x18
        private static EventHandler onDeepLinkReceived;  // 0x20

        // RVA: 0x1CC1F88
        public static void initSDK(string devKey, string appID)
        {
            initSDK(devKey, appID, null);
        }

        // RVA: 0x1CC1FF0
        public static void initSDK(string devKey, string appID, MonoBehaviour gameObject)
        {
            if (gameObject != null) CallBackObjectName = gameObject.name;
            AppsFlyerAndroid.initSDK(devKey, gameObject);
        }

        // RVA: 0x1CC224C
        public static void startSDK()
        {
            AppsFlyerAndroid.startSDK(onRequestResponse != null, CallBackObjectName);
        }

        // RVA: 0x1CC2424
        public static void sendEvent(string eventName, Dictionary<string, string> eventValues)
        {
            AppsFlyerAndroid.sendEvent(eventName, eventValues, onInAppResponse != null, CallBackObjectName);
        }

        // RVA: 0x1CC2684
        public static void stopSDK(bool isSDKStopped)
        {
            AppsFlyerAndroid.stopSDK(isSDKStopped);
        }

        // RVA: 0x1CC27F4
        public static bool isSDKStopped()
        {
            return AppsFlyerAndroid.isSDKStopped();
        }

        // RVA: 0x1CC2970
        public static string getSdkVersion()
        {
            return AppsFlyerAndroid.getSdkVersion();
        }

        // RVA: 0x1CC2AEC
        public static void setIsDebug(bool shouldEnable)
        {
            AppsFlyerAndroid.setIsDebug(shouldEnable);
        }

        // RVA: 0x1CC2C5C
        public static void setCustomerUserId(string id)
        {
            AppsFlyerAndroid.setCustomerUserId(id);
        }

        // RVA: 0x1CC2DAC
        public static void setAppInviteOneLinkID(string oneLinkId)
        {
            AppsFlyerAndroid.setAppInviteOneLinkID(oneLinkId);
        }

        // RVA: 0x1CC2EFC
        public static void setAdditionalData(Dictionary<string, string> customData)
        {
            AppsFlyerAndroid.setAdditionalData(customData);
        }

        // RVA: 0x1CC3058
        public static void setResolveDeepLinkURLs(params string[] urls)
        {
            AppsFlyerAndroid.setResolveDeepLinkURLs(urls);
        }

        // RVA: 0x1CC31A8
        public static void setOneLinkCustomDomain(params string[] domains)
        {
            AppsFlyerAndroid.setOneLinkCustomDomain(domains);
        }

        // RVA: 0x1CC32F8
        public static void setCurrencyCode(string currencyCode)
        {
            AppsFlyerAndroid.setCurrencyCode(currencyCode);
        }

        // RVA: 0x1CC3448
        public static void recordLocation(double latitude, double longitude)
        {
            AppsFlyerAndroid.recordLocation(latitude, longitude);
        }

        // RVA: 0x1CC3618
        public static void anonymizeUser(bool shouldAnonymizeUser)
        {
            AppsFlyerAndroid.anonymizeUser(shouldAnonymizeUser);
        }

        // RVA: 0x1CC3788
        public static string getAppsFlyerId()
        {
            return AppsFlyerAndroid.getAppsFlyerId();
        }

        // RVA: 0x1CC3904
        public static void setMinTimeBetweenSessions(int seconds)
        {
            AppsFlyerAndroid.setMinTimeBetweenSessions(seconds);
        }

        // RVA: 0x1CC3A74
        public static void setHost(string hostPrefixName, string hostName)
        {
            AppsFlyerAndroid.setHost(hostPrefixName, hostName);
        }

        // RVA: 0x1CC3C00
        public static void setUserEmails(EmailCryptType cryptMethod, params string[] emails)
        {
            AppsFlyerAndroid.setUserEmails(cryptMethod, emails);
        }

        // RVA: 0x1CC3D98
        public static void setPhoneNumber(string phoneNumber)
        {
            AppsFlyerAndroid.setPhoneNumber(phoneNumber);
        }

        // RVA: 0x1CC3EE8
        public static void setSharingFilterForAllPartners()
        {
            AppsFlyerAndroid.setSharingFilterForAllPartners();
        }

        // RVA: 0x1CC405C
        public static void setSharingFilter(params string[] partners)
        {
            AppsFlyerAndroid.setSharingFilter(partners);
        }

        // RVA: 0x1CC41AC
        public static void getConversionData(string objectName)
        {
            AppsFlyerAndroid.getConversionData(objectName);
        }

        // RVA: 0x1CC42FC
        public static void attributeAndOpenStore(string appID, string campaign,
            Dictionary<string, string> userParams, MonoBehaviour gameObject)
        {
            AppsFlyerAndroid.attributeAndOpenStore(appID, campaign, userParams);
        }

        // RVA: 0x1CC44D0
        public static void recordCrossPromoteImpression(string appID, string campaign,
            Dictionary<string, string> parameters)
        {
            AppsFlyerAndroid.recordCrossPromoteImpression(appID, campaign, parameters);
        }

        // RVA: 0x1CC46A4
        public static void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject)
        {
            AppsFlyerAndroid.generateUserInviteLink(parameters, gameObject);
        }

        // RVA: 0x1CC4890
        public static void addPushNotificationDeepLinkPath(params string[] paths)
        {
            AppsFlyerAndroid.addPushNotificationDeepLinkPath(paths);
        }

        // RVA: 0x1CC49E0
        public static void subscribeForDeepLink()
        {
            AppsFlyerAndroid.subscribeForDeepLink(CallBackObjectName);
        }

        // RVA: 0x1CC4B5C
        public static event EventHandler OnRequestResponse
        {
            add { onRequestResponse = (EventHandler)Delegate.Combine(onRequestResponse, value); }
            // RVA: 0x1CC4C00
            remove { onRequestResponse = (EventHandler)Delegate.Remove(onRequestResponse, value); }
        }

        // RVA: 0x1CC4CA4
        public static event EventHandler OnInAppResponse
        {
            add { onInAppResponse = (EventHandler)Delegate.Combine(onInAppResponse, value); }
            // RVA: 0x1CC4D48
            remove { onInAppResponse = (EventHandler)Delegate.Remove(onInAppResponse, value); }
        }

        // RVA: 0x1CC4DEC
        public static event EventHandler OnDeepLinkReceived
        {
            add { onDeepLinkReceived = (EventHandler)Delegate.Combine(onDeepLinkReceived, value); }
            // RVA: 0x1CC4E90
            remove { onDeepLinkReceived = (EventHandler)Delegate.Remove(onDeepLinkReceived, value); }
        }

        // RVA: 0x1CC4F34
        public void inAppResponseReceived(string response)
        {
            EventHandler handler = onInAppResponse;
            if (handler == null) return;
            handler(this, parseRequestCallback(response));
        }

        // RVA: 0x1CC5260
        public void requestResponseReceived(string response)
        {
            EventHandler handler = onRequestResponse;
            if (handler == null) return;
            handler(this, parseRequestCallback(response));
        }

        // RVA: 0x1CC5330
        public void onDeepLinking(string response)
        {
            var args = new DeepLinkEventsArgs(response);
            EventHandler handler = onDeepLinkReceived;
            if (handler == null) return;
            handler(this, args);
        }

        // RVA: 0x1CC5004
        private static AppsFlyerRequestEventArgs parseRequestCallback(string response)
        {
            try
            {
                Dictionary<string, object> data = CallbackStringToDictionary(response);
                string description = data.ContainsKey("errorDescription")
                    ? (string)data["errorDescription"] : string.Empty;
                int code = (int)(long)data["statusCode"];
                return new AppsFlyerRequestEventArgs(code, description);
            }
            catch (Exception e)
            {
                AFLog("parseRequestCallback", string.Format("{0} Exception caught.", e));
                return null;
            }
        }

        // RVA: 0x1CC1D9C
        public static Dictionary<string, object> CallbackStringToDictionary(string str)
        {
            return AFMiniJSON.Json.Deserialize(str) as Dictionary<string, object>;
        }

        // RVA: 0x1CC1CD8
        public static void AFLog(string methodName, string str)
        {
            Debug.Log(string.Format("AppsFlyer_Unity_v{0} {1} called with {2}",
                kAppsFlyerPluginVersion, methodName, str));
        }

        // RVA: 0x1CC5880
        public AppsFlyer() : base() { }

        // RVA: 0x1CC5888
        static AppsFlyer()
        {
            kAppsFlyerPluginVersion = "6.2.3";
            CallBackObjectName = null;
        }
    }
}
