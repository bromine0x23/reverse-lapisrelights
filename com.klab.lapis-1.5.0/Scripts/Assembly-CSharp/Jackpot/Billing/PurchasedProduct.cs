// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jackpot.Billing.PurchasedProduct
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
    public partial class PurchasedProduct
    {
        public PurchasedProduct.Isset __isset;
        private string id;
        private string type;
        private string receipt;
        private string signedData;
        private string signature;
        private string orderId;
        private string packageName;
        private long purchaseTime;
        private string purchaseToken;
        private bool autoRenewing;
        private bool acknowledged;
        private bool isIos;
        private bool isAndroid;
        private bool isUnityEditor;
        public string Id
        {
            // RVA: 0x1781668
            get { return id; }
            // RVA: 0x1781670
            set { __isset.Id = true; id = value; }
        }
        // RVA: 0x1781680 / 0x1781688
        public string OriginalTransactionId { get; private set; }
        // RVA: 0x1781690 / 0x1781698
        public string TransactionId { get; private set; }
        // RVA: 0x17816A0 / 0x17816A8
        public DateTime TransactionDate { get; private set; }
        public string Receipt
        {
            // RVA: 0x17816B0
            get { return receipt; }
            // RVA: 0x17816B8
            set { __isset.Receipt = true; receipt = value; }
        }
        public string Type
        {
            // RVA: 0x17816C8
            get { return type; }
            // RVA: 0x17816D0
            set { __isset.Type = true; type = value; }
        }
        public string SignedData
        {
            // RVA: 0x17816E0
            get { return signedData; }
            // RVA: 0x17816E8
            set { __isset.SignedData = true; signedData = value; }
        }
        public string Signature
        {
            // RVA: 0x17816F8
            get { return signature; }
            // RVA: 0x1781700
            set { __isset.Signature = true; signature = value; }
        }
        public string OrderId
        {
            // RVA: 0x1781710
            get { return orderId; }
            // RVA: 0x1781718
            set { __isset.OrderId = true; orderId = value; }
        }
        public string PackageName
        {
            // RVA: 0x1781728
            get { return packageName; }
            // RVA: 0x1781730
            set { __isset.PackageName = true; packageName = value; }
        }
        public long PurchaseTime
        {
            // RVA: 0x1781740
            get { return purchaseTime; }
            // RVA: 0x1781748
            set { __isset.PurchaseTime = true; purchaseTime = value; }
        }
        public string PurchaseToken
        {
            // RVA: 0x1781758
            get { return purchaseToken; }
            // RVA: 0x1781760
            set { __isset.PurchaseToken = true; purchaseToken = value; }
        }
        public bool AutoRenewing
        {
            // RVA: 0x1781770
            get { return autoRenewing; }
            // RVA: 0x1781778
            set { __isset.AutoRenewing = true; autoRenewing = value; }
        }
        public bool Acknowledged
        {
            // RVA: 0x178178C
            get { return acknowledged; }
            // RVA: 0x1781794
            set { __isset.Acknowledged = true; acknowledged = value; }
        }
        // RVA: 0x17817A8 / 0x17817B0
        public int RetryRefreshReceiptCount { get; set; }

        // RVA: 0x17817B8
        public PurchasedProduct(string id, string transactionId, string receipt, long transactionDate, string originalTransactionId)
        {
            this.id = id;
            TransactionId = transactionId;
            this.receipt = receipt;
            TransactionDate = UnixEpoch.ToDateTime(transactionDate);
            OriginalTransactionId = originalTransactionId;
            __isset.Id = true;
            __isset.Receipt = true;
            isIos = true;
        }

        // RVA: 0x1781880
        public PurchasedProduct(string id, string type, string signedData, string signature, string orderId, string packageName, long purchaseTime, string purchaseToken, bool autoRenewing, bool acknowledged)
        {
            this.id = id;
            this.type = type;
            this.signedData = signedData;
            this.signature = signature;
            this.orderId = orderId;
            this.packageName = packageName;
            this.purchaseTime = purchaseTime;
            this.purchaseToken = purchaseToken;
            this.autoRenewing = autoRenewing;
            this.acknowledged = acknowledged;
            __isset.Id = true;
            __isset.Type = true;
            __isset.SignedData = true;
            __isset.Signature = true;
            __isset.OrderId = true;
            __isset.PackageName = true;
            __isset.PurchaseTime = true;
            __isset.PurchaseToken = true;
            __isset.AutoRenewing = true;
            __isset.Acknowledged = true;
            isAndroid = true;
        }

        // RVA: 0x17759DC
        public PurchasedProduct(string id)
        {
            this.id = id;
            __isset.Id = true;
            isUnityEditor = true;
        }

        // RVA: 0x1781930
        public Dictionary<string, string> ToDictionary()
        {
            if (isIos)
            {
                return ToDictionary("product_id", "receipt");
            }

            if (isAndroid)
            {
                return ToDictionary("sku", "type", "signed_data", "base64_signature", "order_id", "package_name", "purchase_time", "purchase_token", "autoRenewing", "acknowledged");
            }

            if (isUnityEditor)
            {
                return ToDictionary("product_id");
            }

            throw new InvalidOperationException("Unsupported platform");
        }

        // RVA: 0x1781AA0
        public Dictionary<string, string> ToDictionary(string idKey, string receiptKey)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (__isset.Id && !string.IsNullOrEmpty(id))
            {
                dictionary[idKey] = id;
            }

            if (__isset.Receipt && !string.IsNullOrEmpty(receipt))
            {
                dictionary[receiptKey] = receipt;
            }

            return dictionary;
        }

        // RVA: 0x1781B8C
        public Dictionary<string, string> ToDictionary(string idKey, string typeKey, string signedDataKey, string signatureKey, string orderIdKey, string packageNameKey, string purchaseTimeKey, string purchaseTokenKey, string autoRenewingKey, string acknowledgedKey)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (__isset.Id && !string.IsNullOrEmpty(id))
            {
                dictionary[idKey] = id;
            }

            if (__isset.Type && !string.IsNullOrEmpty(type))
            {
                dictionary[typeKey] = type;
            }

            if (__isset.SignedData && !string.IsNullOrEmpty(signedData))
            {
                dictionary[signedDataKey] = signedData;
            }

            if (__isset.Signature && !string.IsNullOrEmpty(signature))
            {
                dictionary[signatureKey] = signature;
            }

            if (__isset.OrderId && !string.IsNullOrEmpty(orderId))
            {
                dictionary[orderIdKey] = orderId;
            }

            if (__isset.PackageName && !string.IsNullOrEmpty(packageName))
            {
                dictionary[packageNameKey] = packageName;
            }

            if (__isset.PurchaseTime && purchaseTime >= 0)
            {
                dictionary[purchaseTimeKey] = purchaseTime.ToString();
            }

            if (__isset.PurchaseToken && !string.IsNullOrEmpty(purchaseToken))
            {
                dictionary[purchaseTokenKey] = purchaseToken;
            }

            if (__isset.AutoRenewing)
            {
                dictionary[autoRenewingKey] = autoRenewing.ToString();
            }

            if (__isset.Acknowledged)
            {
                dictionary[acknowledgedKey] = acknowledged.ToString();
            }

            return dictionary;
        }

        // RVA: 0x1781E84
        public Dictionary<string, string> ToDictionary(string idKey)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            if (__isset.Id && !string.IsNullOrEmpty(id))
            {
                dictionary[idKey] = id;
            }

            return dictionary;
        }
    }
}
