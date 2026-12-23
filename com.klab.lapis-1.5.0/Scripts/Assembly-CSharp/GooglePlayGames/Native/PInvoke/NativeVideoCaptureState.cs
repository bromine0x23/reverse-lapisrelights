// <copyright file="NativeVideoCaptureState.cs" company="Google Inc.">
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
    using GooglePlayGames.Native.Cwrapper;

    internal class NativeVideoCaptureState : BaseReferenceHolder
    {
        // RVA: 0x1C812F8
        internal NativeVideoCaptureState(IntPtr selfPtr) : base(selfPtr)
        {
        }

        // RVA: 0x1C8136C
        protected override void CallDispose(HandleRef selfPointer)
        {
            VideoCaptureState.VideoCaptureState_Dispose(selfPointer);
        }

        // RVA: 0x1C7459C
        internal bool IsCapturing()
        {
            return VideoCaptureState.VideoCaptureState_IsCapturing(SelfPtr());
        }

        // RVA: 0x1C745B4
        internal Types.VideoCaptureMode CaptureMode()
        {
            return VideoCaptureState.VideoCaptureState_CaptureMode(SelfPtr());
        }

        // RVA: 0x1C745CC
        internal Types.VideoQualityLevel QualityLevel()
        {
            return VideoCaptureState.VideoCaptureState_QualityLevel(SelfPtr());
        }

        // RVA: 0x1C745E4
        internal bool IsOverlayVisible()
        {
            return VideoCaptureState.VideoCaptureState_IsOverlayVisible(SelfPtr());
        }

        // RVA: 0x1C745FC
        internal bool IsPaused()
        {
            return VideoCaptureState.VideoCaptureState_IsPaused(SelfPtr());
        }

        // RVA: 0x1C79B54
        internal static NativeVideoCaptureState FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeVideoCaptureState(pointer);
        }
    }
}
