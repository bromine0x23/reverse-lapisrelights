// <copyright file="Status.cs" company="Google Inc.">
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

using Google.Developers;
using System;
using UnityEngine;

namespace Com.Google.Android.Gms.Common.Api
{
    public class Status : JavaObjWrapper, Result
    {
        // RVA: 0x21DF93C
        public Status(IntPtr ptr) : base(ptr)
        {
        }

        const string CLASS_NAME = "com/google/android/gms/common/api/Status";
        public static object CREATOR
        {
            // RVA: 0x21DF944
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "CREATOR", "Landroid/os/Parcelable$Creator;");
            }
        }

        public static string NULL
        {
            // RVA: 0x21DF9B0
            get
            {
                return JavaObjWrapper.GetStaticStringField(CLASS_NAME, "NULL");
            }
        }

        public static int CONTENTS_FILE_DESCRIPTOR
        {
            // RVA: 0x21DFA08
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "CONTENTS_FILE_DESCRIPTOR");
            }
        }

        public static int PARCELABLE_WRITE_RETURN_VALUE
        {
            // RVA: 0x21DFA60
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "PARCELABLE_WRITE_RETURN_VALUE");
            }
        }

        // RVA: 0x21DFAB8
        public Status(int arg_int_1, string arg_string_2, object arg_object_3)
        {
            base.CreateInstance(CLASS_NAME, arg_int_1, arg_string_2, arg_object_3);
        }

        // RVA: 0x21DFC04
        public Status(int arg_int_1, string arg_string_2)
        {
            base.CreateInstance(CLASS_NAME, arg_int_1, arg_string_2);
        }

        // RVA: 0x21DFD24
        public Status(int arg_int_1)
        {
            base.CreateInstance(CLASS_NAME, arg_int_1);
        }

        // RVA: 0x21DFE10
        public bool equals(object arg_object_1)
        {
            return base.InvokeCall<bool>("equals", "(Ljava/lang/Object;)Z", arg_object_1);
        }

        // RVA: 0x21DFEE4
        public string toString()
        {
            return base.InvokeCall<string>("toString", "()Ljava/lang/String;");
        }

        // RVA: 0x21DFFE0
        public int hashCode()
        {
            return base.InvokeCall<int>("hashCode", "()I");
        }

        // RVA: 0x21E00DC
        public bool isInterrupted()
        {
            return base.InvokeCall<bool>("isInterrupted", "()Z");
        }

        // RVA: 0x21E01D8
        public Status getStatus()
        {
            return base.InvokeCall<Status>("getStatus", "()Lcom/google/android/gms/common/api/Status;");
        }

        // RVA: 0x21E02D4
        public bool isCanceled()
        {
            return base.InvokeCall<bool>("isCanceled", "()Z");
        }

        // RVA: 0x21E03D0
        public int describeContents()
        {
            return base.InvokeCall<int>("describeContents", "()I");
        }

        // RVA: 0x21E04CC
        public object getResolution()
        {
            return base.InvokeCall<object>("getResolution", "()Landroid/app/PendingIntent;");
        }

        // RVA: 0x21E05C8
        public int getStatusCode()
        {
            return base.InvokeCall<int>("getStatusCode", "()I");
        }

        // RVA: 0x21E06C4
        public string getStatusMessage()
        {
            return base.InvokeCall<string>("getStatusMessage", "()Ljava/lang/String;");
        }

        // RVA: 0x21E07C0
        public bool hasResolution()
        {
            return base.InvokeCall<bool>("hasResolution", "()Z");
        }

        // RVA: 0x21E08BC
        public void startResolutionForResult(object arg_object_1, int arg_int_2)
        {
            base.InvokeCallVoid("startResolutionForResult", "(Landroid/app/Activity;I)V", arg_object_1, arg_int_2);
        }

        // RVA: 0x21E09DC
        public void writeToParcel(object arg_object_1, int arg_int_2)
        {
            base.InvokeCallVoid("writeToParcel", "(Landroid/os/Parcel;I)V", arg_object_1, arg_int_2);
        }

        // RVA: 0x21E0AFC
        public bool isSuccess()
        {
            return base.InvokeCall<bool>("isSuccess", "()Z");
        }
    }
}//
// ****   GENERATED FILE  DO NOT EDIT !!!  ****//
//
