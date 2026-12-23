// <copyright file="NativeVideoCapabilities.cs" company="Google Inc.">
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

    internal class NativeVideoCapabilities : BaseReferenceHolder
    {
        // RVA: 0x1C81274
        internal NativeVideoCapabilities(IntPtr selfPtr) : base(selfPtr)
        {
        }

        // RVA: 0x1C812E8
        protected override void CallDispose(HandleRef selfPointer)
        {
            VideoCapabilities.VideoCapabilities_Dispose(selfPointer);
        }

        // RVA: 0x1C74344
        internal bool IsCameraSupported()
        {
            return VideoCapabilities.VideoCapabilities_IsCameraSupported(SelfPtr());
        }

        // RVA: 0x1C7435C
        internal bool IsMicSupported()
        {
            return VideoCapabilities.VideoCapabilities_IsMicSupported(SelfPtr());
        }

        // RVA: 0x1C74374
        internal bool IsWriteStorageSupported()
        {
            return VideoCapabilities.VideoCapabilities_IsWriteStorageSupported(SelfPtr());
        }

        // RVA: 0x1C742F4
        internal bool SupportsCaptureMode(Types.VideoCaptureMode captureMode)
        {
            return VideoCapabilities.VideoCapabilities_SupportsCaptureMode(SelfPtr(), captureMode);
        }

        // RVA: 0x1C7431C
        internal bool SupportsQualityLevel(Types.VideoQualityLevel qualityLevel)
        {
            return VideoCapabilities.VideoCapabilities_SupportsQualityLevel(SelfPtr(), qualityLevel);
        }

        // RVA: 0x1C79990
        internal static NativeVideoCapabilities FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeVideoCapabilities(pointer);
        }
    }
}
