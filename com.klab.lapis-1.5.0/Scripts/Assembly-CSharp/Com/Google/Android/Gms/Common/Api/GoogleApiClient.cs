// <copyright file="GoogleApiClient.cs" company="Google Inc.">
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

//
// ****   GENERATED FILE  DO NOT EDIT !!!  ****//
//
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

using Com.Google.Android.Gms.Common;
using Google.Developers;
using System;
using UnityEngine;

namespace Com.Google.Android.Gms.Common.Api
{
    public class GoogleApiClient : JavaObjWrapper
    {
        // RVA: 0x210D4D8
        public GoogleApiClient(IntPtr ptr) : base(ptr)
        {
        }

        const string CLASS_NAME = "com/google/android/gms/common/api/GoogleApiClient";
        // RVA: 0x210D4E0
        public GoogleApiClient() : base("com.google.android.gms.common.api.GoogleApiClient")
        {
        }

        // RVA: 0x210D534
        public object getContext()
        {
            return base.InvokeCall<object>("getContext", "()Landroid/content/Context;");
        }

        // RVA: 0x210D630
        public void connect()
        {
            base.InvokeCallVoid("connect", "()V");
        }

        // RVA: 0x210D724
        public void disconnect()
        {
            base.InvokeCallVoid("disconnect", "()V");
        }

        // RVA: 0x210D818
        public void dump(string arg_string_1, object arg_object_2, object arg_object_3, string[] arg_string_4)
        {
            base.InvokeCallVoid("dump", "(Ljava/lang/String;Ljava/io/FileDescriptor;Ljava/io/PrintWriter;[Ljava/lang/String;)V", arg_string_1, arg_object_2, arg_object_3, arg_string_4);
        }

        // RVA: 0x210D970
        public ConnectionResult blockingConnect(long arg_long_1, object arg_object_2)
        {
            return base.InvokeCall<ConnectionResult>("blockingConnect", "(JLjava/util/concurrent/TimeUnit;)Lcom/google/android/gms/common/ConnectionResult;", arg_long_1, arg_object_2);
        }

        // RVA: 0x210DA98
        public ConnectionResult blockingConnect()
        {
            return base.InvokeCall<ConnectionResult>("blockingConnect", "()Lcom/google/android/gms/common/ConnectionResult;");
        }

        // RVA: 0x210DB94
        public PendingResult<Status> clearDefaultAccountAndReconnect()
        {
            return base.InvokeCall<PendingResult<Status>>("clearDefaultAccountAndReconnect", "()Lcom/google/android/gms/common/api/PendingResult;");
        }

        // RVA: 0x210DC90
        public ConnectionResult getConnectionResult(object arg_object_1)
        {
            return base.InvokeCall<ConnectionResult>("getConnectionResult", "(Lcom/google/android/gms/common/api/Api;)Lcom/google/android/gms/common/ConnectionResult;", arg_object_1);
        }

        // RVA: 0x210DD64
        public int getSessionId()
        {
            return base.InvokeCall<int>("getSessionId", "()I");
        }

        // RVA: 0x210DE60
        public bool isConnecting()
        {
            return base.InvokeCall<bool>("isConnecting", "()Z");
        }

        // RVA: 0x210DF5C
        public bool isConnectionCallbacksRegistered(object arg_object_1)
        {
            return base.InvokeCall<bool>("isConnectionCallbacksRegistered", "(Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;)Z", arg_object_1);
        }

        // RVA: 0x210E030
        public bool isConnectionFailedListenerRegistered(object arg_object_1)
        {
            return base.InvokeCall<bool>("isConnectionFailedListenerRegistered", "(Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)Z", arg_object_1);
        }

        // RVA: 0x210E104
        public void reconnect()
        {
            base.InvokeCallVoid("reconnect", "()V");
        }

        // RVA: 0x210E1F8
        public void registerConnectionCallbacks(object arg_object_1)
        {
            base.InvokeCallVoid("registerConnectionCallbacks", "(Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;)V", arg_object_1);
        }

        // RVA: 0x210E2C4
        public void registerConnectionFailedListener(object arg_object_1)
        {
            base.InvokeCallVoid("registerConnectionFailedListener", "(Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)V", arg_object_1);
        }

        // RVA: 0x210E390
        public void stopAutoManage(object arg_object_1)
        {
            base.InvokeCallVoid("stopAutoManage", "(Landroid/support/v4/app/FragmentActivity;)V", arg_object_1);
        }

        // RVA: 0x210E45C
        public void unregisterConnectionCallbacks(object arg_object_1)
        {
            base.InvokeCallVoid("unregisterConnectionCallbacks", "(Lcom/google/android/gms/common/api/GoogleApiClient$ConnectionCallbacks;)V", arg_object_1);
        }

        // RVA: 0x210E528
        public void unregisterConnectionFailedListener(object arg_object_1)
        {
            base.InvokeCallVoid("unregisterConnectionFailedListener", "(Lcom/google/android/gms/common/api/GoogleApiClient$OnConnectionFailedListener;)V", arg_object_1);
        }

        // RVA: 0x210E5F4
        public bool hasConnectedApi(object arg_object_1)
        {
            return base.InvokeCall<bool>("hasConnectedApi", "(Lcom/google/android/gms/common/api/Api;)Z", arg_object_1);
        }

        // RVA: 0x210E6C8
        public object getLooper()
        {
            return base.InvokeCall<object>("getLooper", "()Landroid/os/Looper;");
        }

        // RVA: 0x210E7C4
        public bool isConnected()
        {
            return base.InvokeCall<bool>("isConnected", "()Z");
        }
    }
}//
// ****   GENERATED FILE  DO NOT EDIT !!!  ****//
//
