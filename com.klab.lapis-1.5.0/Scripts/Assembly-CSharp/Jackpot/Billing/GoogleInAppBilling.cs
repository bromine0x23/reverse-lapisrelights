// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jackpot.Billing.GoogleInAppBilling
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Jackpot.Billing
{
    public class GoogleInAppBilling
    {
        // RVA: 0x177B5F0 add
        // RVA: 0x177B6DC remove
        public static event Action<GoogleIabResult> SetupFailed;
        // RVA: 0x177B7C8 add
        // RVA: 0x177B8B8 remove
        public static event Action SetupSucceeded;
        // RVA: 0x177B9A8 add
        // RVA: 0x177BA98 remove
        public static event Action<GoogleIabResult> QueryInventoryFailed;
        // RVA: 0x177BB88 add
        // RVA: 0x177BC78 remove
        public static event Action<List<GoogleIabSkuDetail>> QueryInventorySucceeded;
        // RVA: 0x177BD68 add
        // RVA: 0x177BE58 remove
        public static event Action<GoogleIabResult> PurchaseFailed;
        // RVA: 0x177BF48 add
        // RVA: 0x177C038 remove
        public static event Action<GoogleIabPurchase> PurchaseSucceeded;
        // RVA: 0x177C128 add
        // RVA: 0x177C218 remove
        public static event Action<GoogleIabResult> ConsumeFailed;
        // RVA: 0x177C308 add
        // RVA: 0x177C3F8 remove
        public static event Action<GoogleIabPurchase> ConsumeSucceeded;
        // RVA: 0x177C4E8 add
        // RVA: 0x177C5D8 remove
        public static event Action<GoogleIabResult> AcknowledgeFailed;
        // RVA: 0x177C6C8 add
        // RVA: 0x177C7B8 remove
        public static event Action<GoogleIabPurchase> AcknowledgeSucceeded;
        // RVA: 0x177C8A8 add
        // RVA: 0x177C998 remove
        public static event Action<GoogleIabResult> RestoreFailed;
        // RVA: 0x177CA88 add
        // RVA: 0x177CB78 remove
        public static event Action<List<GoogleIabPurchase>> RestoreSucceeded;
        // RVA: 0x177CC68 add
        // RVA: 0x177CD58 remove
        public static event Action<GoogleIabResult> QueryPurchasesFailed;
        // RVA: 0x177CE48 add
        // RVA: 0x177CF38 remove
        public static event Action<List<GoogleIabPurchase>, List<GoogleIabSkuDetail>> QueryPurchasesSucceeded;
        private static AndroidJavaObject plugin;

        private class GoogleInAppBillingListener : AndroidJavaProxy
        {
            // RVA: 0x177D2C0
            public GoogleInAppBillingListener() : base("com.klab.jackpot.billing.BillingListener") { }

            // RVA: 0x177E310
            public void setupFailed(int response, string message)
            {
                var result = new GoogleIabResult(response, message);
                MainThreadDispatcher.Post(() => SetupFailed?.Invoke(result));
            }

            // RVA: 0x177E400
            public void setupSucceeded()
            {
                MainThreadDispatcher.Post(() => SetupSucceeded?.Invoke());
            }

            // RVA: 0x177E4F4
            public void queryInventoryFailed(int response, string message)
            {
                var result = new GoogleIabResult(response, message);
                MainThreadDispatcher.Post(() => QueryInventoryFailed?.Invoke(result));
            }

            // RVA: 0x177E5E4
            public void queryInventorySucceeded(string json)
            {
                var skus = new List<GoogleIabSkuDetail>();
                var data = MiniJSON.Json.Deserialize(json) as Dictionary<string, object>;
                if (data.ContainsKey("Skus"))
                    foreach (Dictionary<string, object> sku in (List<object>)data["Skus"])
                        skus.Add(new GoogleIabSkuDetail(sku));
                MainThreadDispatcher.Post(() => QueryInventorySucceeded?.Invoke(skus));
            }

            // RVA: 0x177E8D0
            public void purchaseFailed(int response, string message)
            {
                var result = new GoogleIabResult(response, message);
                MainThreadDispatcher.Post(() => PurchaseFailed?.Invoke(result));
            }

            // RVA: 0x177E9C0
            public void purchaseSucceeded(string json)
            {
                var purchase = new GoogleIabPurchase(MiniJSON.Json.Deserialize(json) as Dictionary<string, object>);
                MainThreadDispatcher.Post(() => PurchaseSucceeded?.Invoke(purchase));
            }

            // RVA: 0x177EAF4
            public void purchaseSucceeded()
            {
                MainThreadDispatcher.Post(() => PurchaseSucceeded?.Invoke(null));
            }

            // RVA: 0x177EBE8
            public void consumeFailed(int response, string message)
            {
                var result = new GoogleIabResult(response, message);
                MainThreadDispatcher.Post(() => ConsumeFailed?.Invoke(result));
            }

            // RVA: 0x177ECD8
            public void consumeSucceeded(string json)
            {
                var purchase = new GoogleIabPurchase(MiniJSON.Json.Deserialize(json) as Dictionary<string, object>);
                MainThreadDispatcher.Post(() => ConsumeSucceeded?.Invoke(purchase));
            }

            // RVA: 0x177EE0C
            public void acknowledgeFailed(int response, string message)
            {
                var result = new GoogleIabResult(response, message);
                MainThreadDispatcher.Post(() => AcknowledgeFailed?.Invoke(result));
            }

            // RVA: 0x177EEFC
            public void acknowledgeSucceeded(string json)
            {
                var purchase = new GoogleIabPurchase(MiniJSON.Json.Deserialize(json) as Dictionary<string, object>);
                MainThreadDispatcher.Post(() => AcknowledgeSucceeded?.Invoke(purchase));
            }

            // RVA: 0x177F030
            public void queryPurchasesFailed(int response, string message)
            {
                var result = new GoogleIabResult(response, message);
                MainThreadDispatcher.Post(() => QueryPurchasesFailed?.Invoke(result));
            }

            // RVA: 0x177F120
            public void queryPurchasesSucceeded(string json)
            {
                var data = MiniJSON.Json.Deserialize(json) as Dictionary<string, object>;
                var purchases = new List<GoogleIabPurchase>();
                if (data.ContainsKey("Purchases"))
                    foreach (Dictionary<string, object> purchase in (List<object>)data["Purchases"])
                        purchases.Add(new GoogleIabPurchase(purchase));
                var skus = new List<GoogleIabSkuDetail>();
                if (data.ContainsKey("Skus"))
                    foreach (Dictionary<string, object> sku in (List<object>)data["Skus"])
                        skus.Add(new GoogleIabSkuDetail(sku));
                MainThreadDispatcher.Post(() => QueryPurchasesSucceeded?.Invoke(purchases, skus));
            }
        }

        // RVA: 0x177D028
        static GoogleInAppBilling()
        {
                        if (Application.platform == RuntimePlatform.Android)
                        {
                            plugin = new AndroidJavaClass("com.klab.jackpot.billing.UnityBridge");
                        }
        }

        // RVA: 0x177D0B0
        public static void EnableLogging(bool enable)
        {
                        plugin.CallStatic("enableLogging", enable);
        }

        // RVA: 0x177D1BC
        public static void StartSetup()
        {
                        plugin.CallStatic("startSetup", new GoogleInAppBilling.GoogleInAppBillingListener());
        }

        // RVA: 0x177D334
        public static void Dispose()
        {
                        plugin.CallStatic("dispose", new object[0]);
        }

        // RVA: 0x177D3D0
        public static void QueryInventory(string[] itemSkus, string[] subsSkus)
        {
                        plugin.CallStatic("queryInventory", itemSkus, subsSkus);
        }

        // RVA: 0x177D4E8
        public static void Purchase(string sku, string accountId, string profileId)
        {
                        plugin.CallStatic("purchase", sku, accountId, profileId);
        }

        // RVA: 0x177D634
        public static void PurchaseWithTimeProration(string sku, string accountId, string profileId, string oldSku)
        {
                        plugin.CallStatic("purchaseWithTimeProration", sku, accountId, profileId, oldSku);
        }

        // RVA: 0x177D7AC
        public static void PurchaseWithChargeProratedPrice(string sku, string accountId, string profileId, string oldSku)
        {
                        plugin.CallStatic("purchaseWithChargeProratedPrice", sku, accountId, profileId, oldSku);
        }

        // RVA: 0x177D924
        public static void PurchaseWithoutProration(string sku, string accountId, string profileId, string oldSku)
        {
                        plugin.CallStatic("purchaseWithoutProration", sku, accountId, profileId, oldSku);
        }

        // RVA: 0x177DA9C
        public static void PurchaseWithDeferred(string sku, string accountId, string profileId, string oldSku)
        {
                        plugin.CallStatic("purchaseWithDeferred", sku, accountId, profileId, oldSku);
        }

        // RVA: 0x177DC14
        public static void Consume(string sku, string purchaseToken)
        {
                        plugin.CallStatic("consume", sku, purchaseToken);
        }

        // RVA: 0x177DD2C
        public static void Consume(string sku, string purchaseToken, string developerPayload)
        {
                        plugin.CallStatic("consume", sku, purchaseToken, developerPayload);
        }

        // RVA: 0x177DE78
        public static void Acknowledge(string sku, string purchaseToken)
        {
                        plugin.CallStatic("acknowledge", sku, purchaseToken);
        }

        // RVA: 0x177DF90
        public static void Acknowledge(string sku, string purchaseToken, string developerPayload)
        {
                        plugin.CallStatic("acknowledge", sku, purchaseToken, developerPayload);
        }

        // RVA: 0x177E0DC
        public static bool EnsureFinishPausedPurchase()
        {
                        return plugin.CallStatic<bool>("ensureFinishPausedPurchase", new object[0]);
        }

        // RVA: 0x177E180
        public static void QueryPurchases()
        {
                        plugin.CallStatic("queryPurchases", new object[0]);
        }

        // RVA: 0x177E21C
        public static void QueryPurchases(string skuType)
        {
                        plugin.CallStatic("queryPurchases", skuType);
        }

        // RVA: 0x177E308
        public GoogleInAppBilling()
        {
        }
    }
}
