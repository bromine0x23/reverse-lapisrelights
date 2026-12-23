// <copyright file="NativeEndpointDetails.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc.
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

// Android only feature
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

namespace GooglePlayGames.Native.PInvoke
{
    using GooglePlayGames.BasicApi.Nearby;
    using System;
    using System.Runtime.InteropServices;
    using C = GooglePlayGames.Native.Cwrapper.NearbyConnectionTypes;
    using Types = GooglePlayGames.Native.Cwrapper.Types;

    internal class NativeEndpointDetails : BaseReferenceHolder
    {
        // RVA: 0x1C7D4FC
        internal NativeEndpointDetails(IntPtr pointer) : base(pointer)
        {
        }

        // RVA: 0x1C7D570
        internal string EndpointId()
        {
            return PInvokeUtilities.OutParamsToString((out_arg, out_size) => C.EndpointDetails_GetEndpointId(SelfPtr(), out_arg, out_size));
        }

        // RVA: 0x1C7D600
        internal string Name()
        {
            return PInvokeUtilities.OutParamsToString((out_arg, out_size) => C.EndpointDetails_GetName(SelfPtr(), out_arg, out_size));
        }

        // RVA: 0x1C7D690
        internal string ServiceId()
        {
            return PInvokeUtilities.OutParamsToString((out_arg, out_size) => C.EndpointDetails_GetServiceId(SelfPtr(), out_arg, out_size));
        }

        // RVA: 0x1C7D720
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.EndpointDetails_Dispose(selfPointer);
        }

        // RVA: 0x1C7D730
        internal EndpointDetails ToDetails()
        {
            return new EndpointDetails(EndpointId(), Name(), ServiceId());
        }

        // RVA: 0x1C7D790
        internal static NativeEndpointDetails FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeEndpointDetails(pointer);
        }
    }
}
