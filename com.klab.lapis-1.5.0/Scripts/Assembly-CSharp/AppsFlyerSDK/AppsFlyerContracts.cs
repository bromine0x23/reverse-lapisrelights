// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerSDK 的枚举与回调接口
//  来源：dump_model.json（常量值）+ IDA ARM64（appsflyer.json）
// =============================================================================

namespace AppsFlyerSDK
{
    public enum EmailCryptType
    {
        EmailCryptTypeNone = 0,
        EmailCryptTypeSHA256 = 1,
    }

    public enum DeepLinkStatus
    {
        FOUND = 0,
        NOT_FOUND = 1,
        ERROR = 2,
    }

    public enum DeepLinkError
    {
        TIMEOUT = 0,
        NETWORK = 1,
        HTTP_STATUS_CODE = 2,
        UNEXPECTED = 3,
    }

    public interface IAppsFlyerConversionData
    {
        void onConversionDataSuccess(string conversionData);
        void onConversionDataFail(string error);
        void onAppOpenAttribution(string attributionData);
        void onAppOpenAttributionFailure(string error);
    }

    public interface IAppsFlyerUserInvite
    {
        void onInviteLinkGenerated(string link);
        void onInviteLinkGeneratedFailure(string error);
        void onOpenStoreLinkGenerated(string link);
    }

    public interface IAppsFlyerValidateReceipt
    {
        void didFinishValidateReceipt(string result);
        void didFinishValidateReceiptWithError(string error);
    }
}
