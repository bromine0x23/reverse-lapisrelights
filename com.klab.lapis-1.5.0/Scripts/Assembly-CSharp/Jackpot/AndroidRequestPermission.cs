// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Jackpot.AndroidRequestPermission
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

namespace Jackpot
{
    public class AndroidRequestPermission
    {
        // RVA: 0x176A7EC add
        // RVA: 0x176A8D8 remove
        public static event Action GrantedRequestPermission;
        // RVA: 0x176A9C4 add
        // RVA: 0x176AAB4 remove
        public static event Action DeniedRequestPermission;
        // RVA: 0x176ABA4 add
        // RVA: 0x176AC94 remove
        public static event Action<int, string> NeedExplainRequestPermission;
        private static AndroidJavaObject plugin;

        // RVA: 0x176AD84
        static AndroidRequestPermission()
        {
                        plugin = new AndroidJavaClass("com.klab.jackpot.UnityPermissionBridge");
        }

        // RVA: 0x176ADFC
        public static void Finish()
        {
                        plugin.CallStatic("finish", Array.Empty<object>());
        }

        // RVA: 0x176AF14
        public static void StartRequestPermission(string permission)
        {
                        plugin.CallStatic("startRequestPermission", permission, new AndroidRequestPermission.AndroidRequestPermissionListener());
        }

        // RVA: 0x176B0B4
        public static void RequestPermission(string permission)
        {
                        plugin.CallStatic("requestPermission", permission);
        }

        // RVA: 0x176B1A0
        public static void OpenSettings()
        {
                        plugin.CallStatic("openSettings", Array.Empty<object>());
        }

        // RVA: 0x176B2B8
        public AndroidRequestPermission()
        {
        }

        private class AndroidRequestPermissionListener : AndroidJavaProxy
        {
            // RVA: 0x176B040
            public AndroidRequestPermissionListener() : base("com.klab.jackpot.PermissionListener") { }

            // RVA: 0x176B2C0
            public void requestPermissionGranted()
            {
                MainThreadDispatcher.Post(delegate
                {
                    GrantedRequestPermission?.Invoke();
                });
            }

            // RVA: 0x176B3B4
            public void requestPermissionDenied()
            {
                MainThreadDispatcher.Post(delegate
                {
                    DeniedRequestPermission?.Invoke();
                });
            }

            // RVA: 0x176B4A8
            public void requestPermissionNeedExplain(int kind, string permission)
            {
                MainThreadDispatcher.Post(delegate
                {
                    NeedExplainRequestPermission?.Invoke(kind, permission);
                });
            }
        }
    }
}
