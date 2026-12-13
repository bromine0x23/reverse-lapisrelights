// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  BackTraceKcSupport
//  来源：dump_model.json + IDA ARM64（0x198DBA0 / 0x198DC24）
// =============================================================================

using Backtrace.Unity;
using Backtrace.Unity.Model;
using UnityEngine;

public class BackTraceKcSupport
{
    // RVA: 0x198DBA0
    public static BacktraceClient Create()
    {
        BacktraceConfiguration configuration =
            Resources.Load<BacktraceConfiguration>("LapisBacktraceConfiguration");
        configuration.ServerUrl =
            "https://submit.backtrace.io/klab/39b1088ba276f1ceca5d7c69cb6fd78deb327e1fe06cdf8d7934d9ab4aae99ae/json";
        return BacktraceClient.Initialize(configuration, null, "BacktraceClient");
    }

    // RVA: 0x198DC24
    public static void SetUserIdAndVer(string usedId)
    {
        Oz.Framework.Launcher.Instance.BKClient["lapis.userid"] = usedId;
    }

    // RVA: 0x198DCF8
    public BackTraceKcSupport() { }
}
