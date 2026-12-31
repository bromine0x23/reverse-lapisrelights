// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerSDK.AppsFlyerAndroid
//  来源：dump_model.json + IDA ARM64（appsflyer.json）
//  全部方法经 Java 静态包装类 com.appsflyer.unity.AppsFlyerAndroidWrapper 转发。
// =============================================================================

using System.Collections.Generic;
using UnityEngine;

namespace AppsFlyerSDK
{
    public class AppsFlyerAndroid
    {
        private static AndroidJavaClass appsFlyerAndroid;   // 静态字段 0xB8

        // RVA: 0x1CC76A4
        static AppsFlyerAndroid()
        {
            appsFlyerAndroid = new AndroidJavaClass("com.appsflyer.unity.AppsFlyerAndroidWrapper");
        }

        // RVA: 0x1CC20E0
        public static void initSDK(string devkey, MonoBehaviour gameObject)
        {
            var args = new object[2];
            args[0] = devkey;
            if (gameObject != null) args[1] = gameObject.name;
            appsFlyerAndroid.CallStatic("initSDK", args);
        }

        // RVA: 0x1CC58F0
        public static void startSDK()
        {
            startSDK(false, AppsFlyer.CallBackObjectName);
        }

        // RVA: 0x1CC22E4
        public static void startSDK(bool shouldCallback, string callBackObjectName)
        {
            var args = new object[2];
            args[0] = shouldCallback;
            args[1] = callBackObjectName;
            appsFlyerAndroid.CallStatic("startTracking", args);
        }

        // RVA: 0x1CC24D4
        public static void sendEvent(string eventName, Dictionary<string, string> eventValues,
            bool shouldCallback, string callBackObjectName)
        {
            var args = new object[4];
            args[0] = eventName;
            args[1] = convertDictionaryToJavaMap(eventValues);
            args[2] = shouldCallback;
            args[3] = callBackObjectName;
            appsFlyerAndroid.CallStatic("trackEvent", args);
        }

        // RVA: 0x1CC6840
        public static void sendEvent(string eventName, Dictionary<string, string> eventValues)
        {
            sendEvent(eventName, eventValues, false, AppsFlyer.CallBackObjectName);
        }

        // RVA: 0x1CC26E8
        public static void stopSDK(bool isSDKStopped)
        {
            var args = new object[1];
            args[0] = isSDKStopped;
            appsFlyerAndroid.CallStatic("stopTracking", args);
        }

        // RVA: 0x1CC2850
        public static bool isSDKStopped()
        {
            return appsFlyerAndroid.CallStatic<bool>("isTrackingStopped", new object[0]);
        }

        // RVA: 0x1CC29CC
        public static string getSdkVersion()
        {
            return appsFlyerAndroid.CallStatic<string>("getSdkVersion", new object[0]);
        }

        // RVA: 0x1CC5984
        public static void updateServerUninstallToken(string token)
        {
            appsFlyerAndroid.CallStatic("updateServerUninstallToken", new object[1] { token });
        }

        // RVA: 0x1CC2B50
        public static void setIsDebug(bool shouldEnable)
        {
            appsFlyerAndroid.CallStatic("setIsDebug", new object[1] { shouldEnable });
        }

        // RVA: 0x1CC5A70
        public static void setImeiData(string aImei)
        {
            appsFlyerAndroid.CallStatic("setImeiData", new object[1] { aImei });
        }

        // RVA: 0x1CC5B5C
        public static void setAndroidIdData(string aAndroidId)
        {
            appsFlyerAndroid.CallStatic("setAndroidIdData", new object[1] { aAndroidId });
        }

        // RVA: 0x1CC2CC0
        public static void setCustomerUserId(string id)
        {
            appsFlyerAndroid.CallStatic("setCustomerUserId", new object[1] { id });
        }

        // RVA: 0x1CC5C48
        public static void waitForCustomerUserId(bool wait)
        {
            appsFlyerAndroid.CallStatic("waitForCustomerUserId", new object[1] { wait });
        }

        // RVA: 0x1CC5D54
        public static void setCustomerIdAndStartSDK(string id)
        {
            appsFlyerAndroid.CallStatic("setCustomerIdAndTrack", new object[1] { id });
        }

        // RVA: 0x1CC5E40
        public static string getOutOfStore()
        {
            return appsFlyerAndroid.CallStatic<string>("getOutOfStore", new object[0]);
        }

        // RVA: 0x1CC5F60
        public static void setOutOfStore(string sourceName)
        {
            appsFlyerAndroid.CallStatic("setOutOfStore", new object[1] { sourceName });
        }

        // RVA: 0x1CC2E10
        public static void setAppInviteOneLinkID(string oneLinkId)
        {
            appsFlyerAndroid.CallStatic("setAppInviteOneLinkID", new object[1] { oneLinkId });
        }

        // RVA: 0x1CC2F60
        public static void setAdditionalData(Dictionary<string, string> customData)
        {
            appsFlyerAndroid.CallStatic("setAdditionalData", new object[1] { convertDictionaryToJavaMap(customData) });
        }

        // RVA: 0x1CC6394
        public static void setUserEmails(params string[] emails)
        {
            appsFlyerAndroid.CallStatic("setUserEmails", new object[1] { emails });
        }

        // RVA: 0x1CC3DFC
        public static void setPhoneNumber(string phoneNumber)
        {
            appsFlyerAndroid.CallStatic("setPhoneNumber", new object[1] { phoneNumber });
        }

        // RVA: 0x1CC3C74
        public static void setUserEmails(EmailCryptType cryptMethod, params string[] emails)
        {
            var args = new object[2];
            args[0] = getEmailType(cryptMethod);
            args[1] = emails;
            appsFlyerAndroid.CallStatic("setUserEmails", args);
        }

        // RVA: 0x1CC651C
        public static void setCollectAndroidID(bool isCollect)
        {
            appsFlyerAndroid.CallStatic("setCollectAndroidID", new object[1] { isCollect });
        }

        // RVA: 0x1CC6628
        public static void setCollectIMEI(bool isCollect)
        {
            appsFlyerAndroid.CallStatic("setCollectIMEI", new object[1] { isCollect });
        }

        // RVA: 0x1CC30BC
        public static void setResolveDeepLinkURLs(params string[] urls)
        {
            appsFlyerAndroid.CallStatic("setResolveDeepLinkURLs", new object[1] { urls });
        }

        // RVA: 0x1CC320C
        public static void setOneLinkCustomDomain(params string[] domains)
        {
            appsFlyerAndroid.CallStatic("setOneLinkCustomDomain", new object[1] { domains });
        }

        // RVA: 0x1CC6734
        public static void setIsUpdate(bool isUpdate)
        {
            appsFlyerAndroid.CallStatic("setIsUpdate", new object[1] { isUpdate });
        }

        // RVA: 0x1CC335C
        public static void setCurrencyCode(string currencyCode)
        {
            appsFlyerAndroid.CallStatic("setCurrencyCode", new object[1] { currencyCode });
        }

        // RVA: 0x1CC34BC
        public static void recordLocation(double latitude, double longitude)
        {
            var args = new object[2];
            args[0] = latitude;
            args[1] = longitude;
            appsFlyerAndroid.CallStatic("trackLocation", args);
        }

        // RVA: 0x1CC367C
        public static void anonymizeUser(bool isDisabled)
        {
            appsFlyerAndroid.CallStatic("setDeviceTrackingDisabled", new object[1] { isDisabled });
        }

        // RVA: 0x1CC68EC
        public static void enableFacebookDeferredApplinks(bool isEnabled)
        {
            appsFlyerAndroid.CallStatic("enableFacebookDeferredApplinks", new object[1] { isEnabled });
        }

        // RVA: 0x1CC69F8
        public static void setConsumeAFDeepLinks(bool doConsume)
        {
            appsFlyerAndroid.CallStatic("setConsumeAFDeepLinks", new object[1] { doConsume });
        }

        // RVA: 0x1CC6B04
        public static void setPreinstallAttribution(string mediaSource, string campaign, string siteId)
        {
            var args = new object[3];
            args[0] = mediaSource;
            args[1] = campaign;
            args[2] = siteId;
            appsFlyerAndroid.CallStatic("setPreinstallAttribution", args);
        }

        // RVA: 0x1CC6C50
        public static bool isPreInstalledApp()
        {
            return appsFlyerAndroid.CallStatic<bool>("isPreInstalledApp", new object[0]);
        }

        // RVA: 0x1CC6D70
        public static string getAttributionId()
        {
            return appsFlyerAndroid.CallStatic<string>("getAttributionId", new object[0]);
        }

        // RVA: 0x1CC37E4
        public static string getAppsFlyerId()
        {
            return appsFlyerAndroid.CallStatic<string>("getAppsFlyerId", new object[0]);
        }

        // RVA: 0x1CC6E90
        public static void validateAndSendInAppPurchase(string publicKey, string signature, string purchaseData,
            string price, string currency, Dictionary<string, string> additionalParameters, MonoBehaviour gameObject)
        {
            var args = new object[7];
            args[0] = publicKey;
            args[1] = signature;
            args[2] = purchaseData;
            args[3] = price;
            args[4] = currency;
            args[5] = convertDictionaryToJavaMap(additionalParameters);
            if (gameObject != null) args[6] = gameObject.name;
            appsFlyerAndroid.CallStatic("validateAndTrackInAppPurchase", args);
        }

        // RVA: 0x1CC3968
        public static void setMinTimeBetweenSessions(int seconds)
        {
            appsFlyerAndroid.CallStatic("setMinTimeBetweenSessions", new object[1] { seconds });
        }

        // RVA: 0x1CC3AE8
        public static void setHost(string hostPrefixName, string hostName)
        {
            var args = new object[2];
            args[0] = hostPrefixName;
            args[1] = hostName;
            appsFlyerAndroid.CallStatic("setHost", args);
        }

        // RVA: 0x1CC70F4
        public static string getHostName()
        {
            return appsFlyerAndroid.CallStatic<string>("getHostName", new object[0]);
        }

        // RVA: 0x1CC7214
        public static string getHostPrefix()
        {
            return appsFlyerAndroid.CallStatic<string>("getHostPrefix", new object[0]);
        }

        // RVA: 0x1CC3F44
        public static void setSharingFilterForAllPartners()
        {
            appsFlyerAndroid.CallStatic("setSharingFilterForAllPartners", new object[0]);
        }

        // RVA: 0x1CC40C0
        public static void setSharingFilter(params string[] partners)
        {
            appsFlyerAndroid.CallStatic("setSharingFilter", new object[1] { partners });
        }

        // RVA: 0x1CC4210
        public static void getConversionData(string objectName)
        {
            appsFlyerAndroid.CallStatic("getConversionData", new object[1] { objectName });
        }

        // RVA: 0x1CC7334
        public static void initInAppPurchaseValidatorListener(MonoBehaviour gameObject)
        {
            var args = new object[1];
            if (gameObject != null) args[0] = gameObject.name;
            appsFlyerAndroid.CallStatic("initInAppPurchaseValidatorListener", args);
        }

        // RVA: 0x1CC7478
        public static void setCollectOaid(bool isCollect)
        {
            appsFlyerAndroid.CallStatic("setCollectOaid", new object[1] { isCollect });
        }

        // RVA: 0x1CC4378
        public static void attributeAndOpenStore(string promoted_app_id, string campaign,
            Dictionary<string, string> userParams)
        {
            var args = new object[3];
            args[0] = promoted_app_id;
            args[1] = campaign;
            args[2] = convertDictionaryToJavaMap(userParams);
            appsFlyerAndroid.CallStatic("attributeAndOpenStore", args);
        }

        // RVA: 0x1CC454C
        public static void recordCrossPromoteImpression(string appID, string campaign,
            Dictionary<string, string> parameters)
        {
            var args = new object[3];
            args[0] = appID;
            args[1] = campaign;
            args[2] = convertDictionaryToJavaMap(parameters);
            appsFlyerAndroid.CallStatic("recordCrossPromoteImpression", args);
        }

        // RVA: 0x1CC4718
        public static void generateUserInviteLink(Dictionary<string, string> parameters, MonoBehaviour gameObject)
        {
            var args = new object[2];
            args[0] = convertDictionaryToJavaMap(parameters);
            if (gameObject != null) args[1] = gameObject.name;
            appsFlyerAndroid.CallStatic("createOneLinkInviteListener", args);
        }

        // RVA: 0x1CC7584
        public static void handlePushNotifications()
        {
            appsFlyerAndroid.CallStatic("handlePushNotifications", new object[0]);
        }

        // RVA: 0x1CC48F4
        public static void addPushNotificationDeepLinkPath(params string[] paths)
        {
            appsFlyerAndroid.CallStatic("addPushNotificationDeepLinkPath", new object[1] { paths });
        }

        // RVA: 0x1CC4A70
        public static void subscribeForDeepLink(string objectName)
        {
            appsFlyerAndroid.CallStatic("subscribeForDeepLink", new object[1] { objectName });
        }

        // RVA: 0x1CC6480
        private static AndroidJavaObject getEmailType(EmailCryptType cryptType)
        {
            var emailsCryptType = new AndroidJavaClass("com.appsflyer.AppsFlyerProperties$EmailsCryptType");
            return emailsCryptType.GetStatic<AndroidJavaObject>(
                cryptType == EmailCryptType.EmailCryptTypeSHA256 ? "SHA256" : "NONE");
        }

        // RVA: 0x1CC604C
        private static AndroidJavaObject convertDictionaryToJavaMap(Dictionary<string, string> dictionary)
        {
            var map = new AndroidJavaObject("java.util.HashMap", new object[0]);
            System.IntPtr methodID = AndroidJNIHelper.GetMethodID(map.GetRawClass(), "put",
                "(Ljava/lang/Object;Ljava/lang/Object;)Ljava/lang/Object;");
            if (dictionary == null) return map;
            object[] args = new object[2];
            foreach (var entry in dictionary)
            {
                args[0] = entry.Key;
                args[1] = entry.Value;
                var jniArgs = AndroidJNIHelper.CreateJNIArgArray(args);
                AndroidJNI.CallObjectMethod(map.GetRawObject(), methodID, jniArgs);
                AndroidJNIHelper.DeleteJNIArgArray(args, jniArgs);
            }
            return map;
        }

        // RVA: 0x1CC769C
        public AppsFlyerAndroid() : base() { }
    }
}
