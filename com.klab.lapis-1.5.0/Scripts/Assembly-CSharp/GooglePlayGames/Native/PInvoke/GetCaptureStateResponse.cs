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

    internal class GetCaptureStateResponse : BaseReferenceHolder
    {
        // RVA: 0x1C79AC8
        internal GetCaptureStateResponse(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C79B3C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.VideoManager_GetCaptureStateResponse_Dispose(SelfPtr());
        }

        // RVA: 0x1C74BD8
        internal NativeVideoCaptureState GetData()
        {
            return NativeVideoCaptureState.FromPointer(C.VideoManager_GetCaptureStateResponse_GetVideoCaptureState(SelfPtr()));
        }

        // RVA: 0x1C74B9C
        internal Status.ResponseStatus GetStatus()
        {
            return C.VideoManager_GetCaptureStateResponse_GetStatus(SelfPtr());
        }

        // RVA: 0x1C74BB4
        internal bool RequestSucceeded()
        {
            return GetStatus() > 0;
        }

        // RVA: 0x1C79BF0
        internal static GetCaptureStateResponse FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new GetCaptureStateResponse(pointer);
        }
    }
}
