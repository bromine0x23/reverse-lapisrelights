// Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
// 来源：Il2CppDumper 元数据与 ARM64 调用、闭包字段及 Lua 字符串槽。
using System;
using System.Collections.Generic;
using Jackpot.Billing;
using Kc.Utility;
using LuaInterface;
using Oz.Framework;
using UnityEngine;

public static class OzBillingJackPot
{
    public static bool IsBillingRequested;
    private static bool resumeFlag;
    private static PurchasedResponseKind? purchasedResponseKind;
    private static Dictionary<string, Product> productDict;
    private static Action onResumeFinish;

    // RVA: 0x13EBA1C
    public static void Initialize()
    {
        if (!BillingService.Instance.IsInitialized)
        {
            BillingService.Instance.Initialize(
                (product, finish, failure) => PrePurchaseRequest(product, finish, failure),
                (product, finish, failure) => PurchasedRequestLua(product, finish, failure),
                SuccessPurchase, FailurePurchase, RefreshReceipt, null);
            onResumeFinish = null;
        }
        IsBillingRequested = false;
    }

    // RVA: 0x13EBCB0
    public static string GenerateAssetStateLog(byte[] rand)
    {
        return Jackpot.Platform.GenerateAssetStateLog(CryptographyUtil.GetBase64String(rand));
    }

    // RVA: 0x13EBD20
    public static void GetResemaraDetectionIdentifier(Action<string> callback)
    {
        Jackpot.Platform.LoadResemaraDetectionIdentifier(identifier => callback(identifier));
    }

    // RVA: 0x13EBDC4
    public static bool IsBillingSupported()
    {
        return BillingService.Instance.IsBillingSupported();
    }

    // RVA: 0x13EBDE8
    public static void Resume(Action callback = null)
    {
        if (!IsBillingSupported())
        {
            callback?.Invoke();
            return;
        }

        resumeFlag = true;
        purchasedResponseKind = null;
        onResumeFinish = null;
        Action<bool> onCheckResumeFinish = isResume =>
        {
            if (callback == null) return;
            if (isResume) onResumeFinish = callback;
            else callback();
        };
        BillingService.Instance.Resume((products, resumeExecute) =>
        {
            if (products != null && products.Count > 0)
            {
                onCheckResumeFinish(true);
                resumeExecute(products);
            }
        });
    }

    // RVA: 0x13EBF78
    public static void GetProductList(string[] identifierList, Action<Dictionary<string, string>> onSuccess,
        Action<QueryError> onFailure)
    {
        var idList = new List<string>(identifierList);
        new QueryContext()
            .OnQueryRequest((startQuery, failureQueryRequest) => startQuery(idList))
            .OnSuccess(products =>
            {
                var prices = new Dictionary<string, string>();
                Debug.Log("GetProduct len" + products.Count);
                foreach (Product product in products)
                {
                    Debug.Log("GetProduct id is " + product.Id);
                    productDict[product.Id] = product;
                    Debug.Log("GetProduct price is " + product.Price);
                    Debug.Log("GetProduct f_price is " + product.FormattedPrice);
                    prices.Add(product.Id, product.Price + "|" + product.FormattedPrice);
                }
                onSuccess(prices);
            })
            .OnFailure(error => onFailure(error))
            .Execute();
    }

    // RVA: 0x13EC114
    private static Dictionary<string, string> DecompressString(string str)
    {
        var result = new Dictionary<string, string>();
        string[] parts = str.Split(new[] { ",,," }, StringSplitOptions.None);
        for (int i = 0; i < parts.Length; i += 2)
            result.Add(parts[i], parts[i + 1]);
        return result;
    }

    // RVA: 0x13EC278
    public static void Purchase(string productId,
        Action<string, string, string, string, Action, Action<string, int>> onPurchased,
        Action<PurchaseSuccessTypes> onSuccess, Action<PurchaseError> onFailure)
    {
        if (IsBillingRequested)
        {
            onFailure(PurchaseError.FailedOnPurchasedRequest(productId, "Failed purchase. purchase duplicate items."));
            return;
        }

        IsBillingRequested = true;
        resumeFlag = false;
        purchasedResponseKind = null;
        onResumeFinish = null;
        try
        {
            new PurchaseContext(productDict[productId])
                .OnPurchasedRequest((product, finish, failure) => PurchasedRequestLua(product, onPurchased, finish, failure))
                .OnSuccessPurchase((product, purchased, kind) =>
                {
                    onSuccess(kind);
                    SuccessPurchase(product, purchased, kind);
                })
                .OnRefreshReceipt(RefreshReceipt)
                .OnFailurePurchase(error =>
                {
                    onFailure(error);
                    FailurePurchase(error);
                })
                .Execute();
        }
        catch (Exception ex)
        {
            Debug.LogFormat("ex msg is : {0} ,ex stack: {1}", ex.Message, ex.StackTrace);
        }
    }

    // RVA: 0x13EC6E4
    private static void PrePurchaseRequest(PrePurchaseProduct product, Action<PrePurchaseProduct> startPurchase,
        Action<PurchaseError> failurePrePurchase)
    {
        using (LuaFunction func = Launcher.Instance.LuaMgr.luaState.GetFunction("BillingManager.DefaultPrePurchaseRequest", true))
        {
            if (func != null)
                func.Call(product, startPurchase, failurePrePurchase);
        }
    }

    // RVA: 0x13EC8BC
    private static bool IsLoggedIn()
    {
        if (Launcher.Instance.LuaMgr != null && Launcher.Instance.LuaMgr.luaState != null)
        {
            LuaTable player = Launcher.Instance.LuaMgr.luaState["PlayerInst"] as LuaTable;
            if (player != null)
            {
                LuaTable info = player["InfoPlayer"] as LuaTable;
                return int.Parse(info["pid"].ToString()) != 1;
            }
        }
        return false;
    }

    // RVA: 0x13ECBA8
    public static void OnGamePrePaysucceedLua(Action<PrePurchaseProduct> onPrePurchasedComplete,
        PrePurchaseProduct product, string playerId)
    {
        product.AccountId = playerId;
        onPrePurchasedComplete?.Invoke(product);
    }

    // RVA: 0x13ECC2C
    public static void OnGamePrePayFailedLua(Action<PurchaseError> failurePrePurchase, string id, string msg)
    {
        failurePrePurchase?.Invoke(PurchaseError.FailedOnPrePurchase(id, msg));
    }

    // RVA: 0x13ECCB4
    public static void OnGamePaysucceedLua(Action act)
    {
        act?.Invoke();
    }

    // RVA: 0x13ECCC4
    public static void OnGamePayFailedLua(Action<string, int> act, string msg, int code)
    {
        act?.Invoke(msg, code);
    }

    // RVA: 0x13ECD40
    public static void OnGamePayFailedDebugLua(Action<string> act, string msg)
    {
        act?.Invoke(msg);
    }

    // RVA: 0x13ECDB4
    private static void PurchasedRequestLua(PurchasedProduct purchasedProduct,
        Action<PurchasedProduct> finishPurchase, Action<PurchaseError> failurePurchasedRequest)
    {
        if (!IsLoggedIn())
        {
            failurePurchasedRequest(PurchaseError.FailedOnPurchasedRequest(purchasedProduct.Id,
                "Failed purchase product. not logged in still."));
            Debug.Log("On Apple Pay Error No Login");
            return;
        }

        string price = string.Empty, formattedPrice = string.Empty;
        if (productDict.TryGetValue(purchasedProduct.Id, out Product product))
        {
            price = product.Price;
            formattedPrice = product.FormattedPrice;
        }
        using (LuaFunction func = Launcher.Instance.LuaMgr.luaState.GetFunction("BillingManager.DefaultPurchasedRequest", true))
        {
            if (func != null)
            {
                func.Call(purchasedProduct.Id, purchasedProduct.SignedData, purchasedProduct.Signature, price, formattedPrice,
                    new Action(() =>
                    {
                        SendPurchaseInfToAppsFlyer(purchasedProduct);
                        finishPurchase(purchasedProduct);
                    }),
                    new Action<string, int>((msg, code) =>
                        failurePurchasedRequest(PurchaseError.FailedOnPurchasedRequest(purchasedProduct.Id, msg))));
            }
        }
    }

    // RVA: 0x13ED174
    private static void PurchasedRequestLua(PurchasedProduct purchasedProduct,
        Action<string, string, string, string, Action, Action<string, int>> fromLuaPurchased,
        Action<PurchasedProduct> finishPurchase, Action<PurchaseError> failurePurchasedRequest)
    {
        if (!IsLoggedIn())
        {
            failurePurchasedRequest(PurchaseError.FailedOnPurchasedRequest(purchasedProduct.Id,
                "Failed purchase product. not logged in still."));
            Debug.Log("On Apple Pay Error No Login");
            return;
        }

        string price = string.Empty, formattedPrice = string.Empty;
        if (productDict.TryGetValue(purchasedProduct.Id, out Product product))
        {
            price = product.Price;
            formattedPrice = product.FormattedPrice;
        }
        fromLuaPurchased(purchasedProduct.SignedData, purchasedProduct.Signature, price, formattedPrice,
            () => finishPurchase(purchasedProduct),
            (msg, code) => failurePurchasedRequest(PurchaseError.FailedOnPurchasedRequest(purchasedProduct.Id, msg)));
    }

    // RVA: 0x13ED3C0
    private static void SuccessPurchase(Product product, PurchasedProduct purchasedProduct, PurchaseSuccessTypes successType)
    {
        IsBillingRequested = false;
        if (resumeFlag)
        {
            if (onResumeFinish != null)
            {
                onResumeFinish();
                onResumeFinish = null;
            }
            resumeFlag = false;
        }
    }

    // RVA: 0x13ED4BC
    private static void FailurePurchase(PurchaseError error)
    {
        IsBillingRequested = false;
        if (resumeFlag)
        {
            if (onResumeFinish != null)
            {
                onResumeFinish();
                onResumeFinish = null;
            }
            resumeFlag = false;
        }
    }

    // RVA: 0x13ED5B8
    private static void RefreshReceipt(PurchasedProduct purchasedProduct, Action refreshReceipt, Action cancelRefreshReceipt)
    {
        if (purchasedProduct.RetryRefreshReceiptCount < Config.MaxRetryRefreshReceiptCount)
            refreshReceipt();
        else
            cancelRefreshReceipt();
    }

    // RVA: 0x13ED6A4
    private static void PurchasedRequestHandler(PurchasedProduct purchasedProduct, Action<PurchaseError> failurePurchasedRequest,
        Action<PurchasedProduct> finishPurchase)
    {
        using (LuaFunction func = Launcher.Instance.LuaMgr.luaState.GetFunction("BillingManager.DebugPurchasedRequest", true))
        {
            if (func != null)
            {
                Debug.Log("Debug Id is " + purchasedProduct.Id);
                func.Call(purchasedProduct.Id, new Action(() => finishPurchase(purchasedProduct)),
                    new Action<string>(msg => failurePurchasedRequest(PurchaseError.FailedOnPurchasedRequest(purchasedProduct.Id, msg))));
            }
        }
    }

    // RVA: 0x13ED978
    [NoToLua]
    public static void FinishPendingTransactions()
    {
        BillingService.Instance.CloseAndroidProudct();
    }

    // RVA: 0x13ED99C
    private static void SendPurchaseInfToAppsFlyer(PurchasedProduct purchasedProduct)
    {
        if (productDict.ContainsKey(purchasedProduct.Id))
        {
            Product product = productDict[purchasedProduct.Id];
            AppsFlyerService.TrackPurchaseEvent(product.Price, product.Title, product.Id, product.CurrencyCode);
        }
    }

    // RVA: 0x13EDAD4
    static OzBillingJackPot()
    {
        IsBillingRequested = false;
        resumeFlag = false;
        productDict = new Dictionary<string, Product>();
    }
}
