// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkLogger（Wwise 日志桥，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
//  已还原：全部 9 个成员 + 嵌套 ErrorLoggerInteropDelegate。
//  说明：dump 中的 [MonoPInvokeCallback] 未还原（仅 AOT 需要）。
// =============================================================================

using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkLogger
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void ErrorLoggerInteropDelegate(string message);

    private static AkLogger ms_Instance;                    // 0x0
    private ErrorLoggerInteropDelegate errorLoggerDelegate;  // 0x10

    // RVA: 0x1FDD37C
    private AkLogger()
    {
        errorLoggerDelegate = new ErrorLoggerInteropDelegate(WwiseInternalLogError);   // 0x1FDD3DC

        if (ms_Instance == null)          // 0x1FDD418
        {
            ms_Instance = this;           // 0x1FDD444
            AkSoundEngine.SetErrorLogger(errorLoggerDelegate);   // 0x1FDD47C
        }
    }

    // RVA: 0x1FDD480
    public static AkLogger Instance
    {
        get { return ms_Instance; }
    }

    // RVA: 0x1FDD4E8（析构函数 → Finalize）
    ~AkLogger()
    {
        if (ms_Instance == this)          // 0x1FDD548
        {
            ms_Instance = null;           // 0x1FDD56C
            errorLoggerDelegate = null;   // 0x1FDD570
            AkSoundEngine.SetErrorLogger();   // 0x1FDD598
        }
    }

    // RVA: 0x1FDD5F0（空方法）
    public void Init()
    {
    }

    // RVA: 0x1FDD2AC
    public static void WwiseInternalLogError(string message)
    {
        Debug.LogErrorFormat("Wwise: {0}", message);   // 0x1FDD35C
    }

    // RVA: 0x1FDD5F4
    public static void Message(string message)
    {
        Debug.LogFormat("WwiseUnity: {0}", message);   // 0x1FDD6A4
    }

    // RVA: 0x1FDD6C4
    public static void Warning(string message)
    {
        Debug.LogWarningFormat("WwiseUnity: {0}", message);   // 0x1FDD774
    }

    // RVA: 0x1FDD794
    public static void Error(string message)
    {
        Debug.LogErrorFormat("WwiseUnity: {0}", message);     // 0x1FDD844
    }

    // RVA: 0x1FDD864
    static AkLogger()
    {
        ms_Instance = new AkLogger();   // 0x1FDD8B4
    }
}
