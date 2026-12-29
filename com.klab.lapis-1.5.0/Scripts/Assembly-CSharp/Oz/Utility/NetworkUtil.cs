// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Oz.Utility.NetworkUtil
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

namespace Oz.Utility
{
    public class NetworkUtil
    {
        public static bool IsCarrier
        {
            // RVA: 0x13E8168
            get
            {
                return Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork;
            }
        }
        public static bool IsWifi
        {
            // RVA: 0x13E8188
            get
            {
                return Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
            }
        }
        public static bool NetAvailable
        {
            // RVA: 0x13E81A8
            get
            {
                return Application.internetReachability != NetworkReachability.NotReachable;
            }
        }

        // RVA: 0x13E81C8
        public static string GetServiceSlugValue(string host)
        {
            if (host.LastIndexOf("/") < 0)
            {
                return string.Empty;
            }

            return host.Substring(host.LastIndexOf("/") + 1);
        }

        // RVA: 0x13E8270
        public NetworkUtil()
        {
        }
    }
}
