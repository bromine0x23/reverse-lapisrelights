// =============================================================================
//  Lapis Re:Lights 1.5.0 — 桩定义
//
//  本文件为“已被还原代码引用、但尚未还原”的类型提供最小声明，使源码可读/可编译。
//  桩仅保留还原代码实际使用的成员，签名来自 Il2CppDumper 元数据。
//  还原到对应类时，请删除此处的桩定义，避免重复声明。
// =============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>桩：Backtrace 集成入口。</summary>
public static class BackTraceKcSupport
{
    public static Backtrace.Unity.BacktraceClient Create() { return null; }
    public static void SetUserIdAndVer(string usedId) { }
}

/// <summary>桩：点击特效组件。</summary>
public class ClickEffect : MonoBehaviour
{
    public void Initialize() { }
}

/// <summary>桩：通知初始化组件。</summary>
public class NofiticationInit : MonoBehaviour { }

/// <summary>桩：计费初始化。</summary>
public static class OzBillingJackPot
{
    public static void Initialize() { }
}

/// <summary>桩：AppsFlyer 初始化。</summary>
public static class AppsFlyerService
{
    public static void InilializeInstance() { }
}

/// <summary>桩：红点管理器。</summary>
public static class RedDotManager
{
    public static void Clear() { }
}

// ------------------------------------------------------------- 原生/音频接口
/// <summary>桩：Wwise 低级 API。</summary>
public static class AkSoundEngine
{
    public static void Term() { }
    public static void StopAll() { }
}

/// <summary>桩：SQLite 懒加载线程管理（Assembly-CSharp，未还原）。</summary>
public class SqlLiteThreadMgr : MonoBehaviour
{
    public static SqlLiteThreadMgr Instance { get; set; }
    public void AddLazyFunc(Func<Action> act, Action<string> failed) { }
}

/// <summary>桩：NativeGallery 相册保存（Assembly-CSharp，未还原）。</summary>
public static class NativeGallery
{
    public enum Permission
    {
        Denied = 0,
        Granted = 1,
        ShouldAsk = 2
    }

    public delegate void MediaSaveCallback(string error);

    public static Permission SaveImageToGallery(Texture2D image, string album, string filename, MediaSaveCallback callback)
    {
        return Permission.Granted;
    }
}

namespace MiniJSON
{
    public static class Json
    {
        public static string Serialize(object obj) { return null; }
        public static object Deserialize(string json) { return null; }
    }
}