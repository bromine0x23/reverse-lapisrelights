// <copyright file="VideoManager.cs" company="Google Inc.">
// Copyright (C) 2016 Google Inc. All Rights Reserved.
//
//  Licensed under the Apache License, Version 2.0 (the "License");
//  you may not use this file except in compliance with the License.
//  You may obtain a copy of the License at
//
//  http://www.apache.org/licenses/LICENSE-2.0
//
//  Unless required by applicable law or agreed to in writing, software
//  distributed under the License is distributed on an "AS IS" BASIS,
//  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//  See the License for the specific language governing permissions and
//    limitations under the License.
// </copyright>
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using GooglePlayGames.BasicApi;
    using GooglePlayGames.OurUtils;
    using C = GooglePlayGames.Native.Cwrapper.VideoManager;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using UnityEngine.SocialPlatforms;

    internal class VideoManager
    {
        private readonly GameServices mServices;
        // RVA: 0x17FB6B0
        internal VideoManager(GameServices services)
        {
            mServices = Misc.CheckNotNull(services);
        }

        internal int NumCaptureModes
        {
            // RVA: 0x17FB720
            get
            {
                return 2;
            }
        }

        internal int NumQualityLevels
        {
            // RVA: 0x17FB728
            get
            {
                return 4;
            }
        }

        // RVA: 0x17FB730
        internal void GetCaptureCapabilities(Action<GetCaptureCapabilitiesResponse> callback)
        {
            C.VideoManager_GetCaptureCapabilities(mServices.AsHandle(), InternalCaptureCapabilitiesCallback, Callbacks.ToIntPtr<GetCaptureCapabilitiesResponse>(callback, GetCaptureCapabilitiesResponse.FromPointer));
        }

        // RVA: 0x17FB518
        [AOT.MonoPInvokeCallback(typeof(C.CaptureCapabilitiesCallback))]
        internal static void InternalCaptureCapabilitiesCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("VideoManager#CaptureCapabilitiesCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17FB84C
        internal void ShowCaptureOverlay()
        {
            C.VideoManager_ShowCaptureOverlay(mServices.AsHandle());
        }

        // RVA: 0x17FB874
        internal void GetCaptureState(Action<GetCaptureStateResponse> callback)
        {
            C.VideoManager_GetCaptureState(mServices.AsHandle(), InternalCaptureStateCallback, Callbacks.ToIntPtr<GetCaptureStateResponse>(callback, GetCaptureStateResponse.FromPointer));
        }

        // RVA: 0x17FB5A0
        [AOT.MonoPInvokeCallback(typeof(C.CaptureStateCallback))]
        internal static void InternalCaptureStateCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("VideoManager#CaptureStateCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17FB990
        internal void IsCaptureAvailable(Types.VideoCaptureMode captureMode, Action<IsCaptureAvailableResponse> callback)
        {
            C.VideoManager_IsCaptureAvailable(mServices.AsHandle(), captureMode, InternalIsCaptureAvailableCallback, Callbacks.ToIntPtr<IsCaptureAvailableResponse>(callback, IsCaptureAvailableResponse.FromPointer));
        }

        // RVA: 0x17FB628
        [AOT.MonoPInvokeCallback(typeof(C.IsCaptureAvailableCallback))]
        internal static void InternalIsCaptureAvailableCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("VideoManager#IsCaptureAvailableCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17FBAB4
        internal bool IsCaptureSupported()
        {
            return C.VideoManager_IsCaptureSupported(mServices.AsHandle());
        }

        // RVA: 0x17FBADC
        internal void RegisterCaptureOverlayStateChangedListener(CaptureOverlayStateListenerHelper helper)
        {
            C.VideoManager_RegisterCaptureOverlayStateChangedListener(mServices.AsHandle(), helper.AsPointer());
        }

        // RVA: 0x17FBB3C
        internal void UnregisterCaptureOverlayStateChangedListener()
        {
            C.VideoManager_UnregisterCaptureOverlayStateChangedListener(mServices.AsHandle());
        }
    }
}
