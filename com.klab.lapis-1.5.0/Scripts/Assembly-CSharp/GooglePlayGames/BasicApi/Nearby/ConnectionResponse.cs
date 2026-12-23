// <copyright file="ConnectionResponse.cs" company="Google Inc.">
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
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

namespace GooglePlayGames.BasicApi.Nearby
{
    using GooglePlayGames.OurUtils;

    public struct ConnectionResponse
    {
        private static readonly byte[] EmptyPayload = new byte[0];
        public enum Status
        {
            Accepted,
            Rejected,
            ErrorInternal,
            ErrorNetworkNotConnected,
            ErrorEndpointNotConnected,
            ErrorAlreadyConnected
        }

        private readonly long mLocalClientId;
        private readonly string mRemoteEndpointId;
        private readonly Status mResponseStatus;
        private readonly byte[] mPayload;
        // RVA: 0x1937C58
        private ConnectionResponse(long localClientId, string remoteEndpointId, Status code, byte[] payload)
        {
            this.mLocalClientId = localClientId;
            this.mRemoteEndpointId = Misc.CheckNotNull(remoteEndpointId);
            this.mResponseStatus = code;
            this.mPayload = Misc.CheckNotNull(payload);
        }

        public long LocalClientId
        {
            // RVA: 0x1937CF0
            get
            {
                return mLocalClientId;
            }
        }

        public string RemoteEndpointId
        {
            // RVA: 0x1937CF8
            get
            {
                return mRemoteEndpointId;
            }
        }

        public Status ResponseStatus
        {
            // RVA: 0x1937D00
            get
            {
                return mResponseStatus;
            }
        }

        public byte[] Payload
        {
            // RVA: 0x1937D08
            get
            {
                return mPayload;
            }
        }

        // RVA: 0x1937D10
        public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId)
        {
            return new ConnectionResponse(localClientId, remoteEndpointId, Status.Rejected, EmptyPayload);
        }

        // RVA: 0x1937DA4
        public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId)
        {
            return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorNetworkNotConnected, EmptyPayload);
        }

        // RVA: 0x1937E38
        public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId)
        {
            return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorInternal, EmptyPayload);
        }

        // RVA: 0x1937ECC
        public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId)
        {
            return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorEndpointNotConnected, EmptyPayload);
        }

        // RVA: 0x1937F60
        public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload)
        {
            return new ConnectionResponse(localClientId, remoteEndpointId, Status.Accepted, payload);
        }

        // RVA: 0x1937F80
        public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId)
        {
            return new ConnectionResponse(localClientId, remoteEndpointId, Status.ErrorAlreadyConnected, EmptyPayload);
        }
    }
}
