// <copyright file="NativeConnectionRequest.cs" company="Google Inc.">
// Copyright (C) 2014 Google Inc. All Rights Reserved.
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

    internal class NativeConnectionRequest : BaseReferenceHolder
    {
        // RVA: 0x1C7CB0C
        internal NativeConnectionRequest(IntPtr pointer) : base(pointer)
        {
        }

        // RVA: 0x1C7CB80
        internal string RemoteEndpointId()
        {
            return PInvokeUtilities.OutParamsToString((out_arg, out_size) => C.ConnectionRequest_GetRemoteEndpointId(SelfPtr(), out_arg, out_size));
        }

        // RVA: 0x1C7CC10
        internal string RemoteEndpointName()
        {
            return PInvokeUtilities.OutParamsToString((out_arg, out_size) => C.ConnectionRequest_GetRemoteEndpointName(SelfPtr(), out_arg, out_size));
        }

        // RVA: 0x1C7CCA0
        internal byte[] Payload()
        {
            return PInvokeUtilities.OutParamsToArray<byte>((out_arg, out_size) => C.ConnectionRequest_GetPayload(SelfPtr(), out_arg, out_size));
        }

        // RVA: 0x1C7CD44
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.ConnectionRequest_Dispose(selfPointer);
        }

        // RVA: 0x1C7CD54
        internal ConnectionRequest AsRequest()
        {
            ConnectionRequest req = new ConnectionRequest(RemoteEndpointId(), RemoteEndpointName(), NearbyConnectionsManager.ServiceId, Payload());
            return req;
        }

        // RVA: 0x1C7CE54
        internal static NativeConnectionRequest FromPointer(IntPtr pointer)
        {
            if (pointer == IntPtr.Zero)
            {
                return null;
            }

            return new NativeConnectionRequest(pointer);
        }
    }
}
