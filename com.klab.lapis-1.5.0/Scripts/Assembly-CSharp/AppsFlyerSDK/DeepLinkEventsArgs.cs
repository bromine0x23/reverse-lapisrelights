// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerSDK.DeepLinkEventsArgs
//  来源：dump_model.json + IDA ARM64（appsflyer.json）
// =============================================================================

using System;
using System.Collections.Generic;

namespace AppsFlyerSDK
{
    public class DeepLinkEventsArgs : EventArgs
    {
        public Dictionary<string, object> deepLink;   // 0x10

        // RVA: 0x1CC772C
        public DeepLinkStatus status { get; }

        // RVA: 0x1CC7734
        public DeepLinkError error { get; }

        // RVA: 0x1CC5400
        public DeepLinkEventsArgs(string str) : base()
        {
            try
            {
                Dictionary<string, object> data = AppsFlyer.CallbackStringToDictionary(str);
                string statusValue = data.ContainsKey("status") && data["status"] != null
                    ? data["status"].ToString() : string.Empty;
                string errorValue = data.ContainsKey("error") && data["error"] != null
                    ? data["error"].ToString() : string.Empty;

                if (data.ContainsKey("deepLink") && data["deepLink"] != null)
                    deepLink = AppsFlyer.CallbackStringToDictionary(data["deepLink"].ToString());
                if (statusValue == "FOUND") status = DeepLinkStatus.FOUND;
                else if (statusValue == "NOT_FOUND") status = DeepLinkStatus.NOT_FOUND;
                else status = DeepLinkStatus.ERROR;

                if (errorValue == "TIMEOUT") error = DeepLinkError.TIMEOUT;
                else if (errorValue == "NETWORK") error = DeepLinkError.NETWORK;
                else if (errorValue == "HTTP_STATUS_CODE") error = DeepLinkError.HTTP_STATUS_CODE;
                else error = DeepLinkError.UNEXPECTED;
            }
            catch (Exception e)
            {
                AppsFlyer.AFLog("DeepLinkEventsArgs.parseDeepLink",
                    string.Format("{0} Exception caught.", e));
            }
        }

        // RVA: 0x1CC773C
        public string getMatchType() { return getDeepLinkParameter("match_type"); }

        // RVA: 0x1CC7850
        public string getDeepLinkValue() { return getDeepLinkParameter("deep_link_value"); }

        // RVA: 0x1CC78A0
        public string getClickHttpReferrer() { return getDeepLinkParameter("click_http_referrer"); }

        // RVA: 0x1CC78F0
        public string getMediaSource() { return getDeepLinkParameter("media_source"); }

        // RVA: 0x1CC7940
        public string getCampaign() { return getDeepLinkParameter("campaign"); }

        // RVA: 0x1CC7990
        public string getCampaignId() { return getDeepLinkParameter("campaign_id"); }

        // RVA: 0x1CC79E0
        public string getAfSub1() { return getDeepLinkParameter("af_sub1"); }

        // RVA: 0x1CC7A30
        public string getAfSub2() { return getDeepLinkParameter("af_sub2"); }

        // RVA: 0x1CC7A80
        public string getAfSub3() { return getDeepLinkParameter("af_sub3"); }

        // RVA: 0x1CC7AD0
        public string getAfSub4() { return getDeepLinkParameter("af_sub4"); }

        // RVA: 0x1CC7B20
        public string getAfSub5() { return getDeepLinkParameter("af_sub5"); }

        // RVA: 0x1CC7B70
        public bool isDeferred()
        {
            try
            {
                return deepLink.ContainsKey("is_deferred") && (bool)deepLink["is_deferred"];
            }
            catch (Exception e)
            {
                AppsFlyer.AFLog("DeepLinkEventsArgs.isDeferred",
                    string.Format("{0} Exception caught.", e));
                return false;
            }
        }

        // RVA: 0x1CC7D00
        public Dictionary<string, object> getDeepLinkDictionary()
        {
            return deepLink;
        }

        // RVA: 0x1CC778C
        private string getDeepLinkParameter(string name)
        {
            if (deepLink != null && deepLink.ContainsKey(name) && deepLink[name] != null)
                return deepLink[name].ToString();
            return null;
        }
    }
}
