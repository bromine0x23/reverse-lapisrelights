// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AppsFlyerSDK.AppsFlyerRequestEventArgs
//  来源：dump_model.json + IDA ARM64（appsflyer.json）
// =============================================================================

using System;

namespace AppsFlyerSDK
{
    public class AppsFlyerRequestEventArgs : EventArgs
    {
        // RVA: 0x1CC771C
        public int statusCode { get; }

        // RVA: 0x1CC7724
        public string errorDescription { get; }

        // RVA: 0x1CC57FC
        public AppsFlyerRequestEventArgs(int code, string description) : base()
        {
            statusCode = code;
            errorDescription = description;
        }
    }
}
