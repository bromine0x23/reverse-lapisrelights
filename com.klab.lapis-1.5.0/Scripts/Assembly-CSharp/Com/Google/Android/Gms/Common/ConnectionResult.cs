// <copyright file="ConnectionResult.cs" company="Google Inc.">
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

namespace Com.Google.Android.Gms.Common
{
    public class ConnectionResult : JavaObjWrapper
    {
        // RVA: 0x21E0BF8
        public ConnectionResult(IntPtr ptr) : base(ptr)
        {
        }

        const string CLASS_NAME = "com/google/android/gms/common/ConnectionResult";
        public static int SUCCESS
        {
            // RVA: 0x21E0C00
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SUCCESS");
            }
        }

        public static int SERVICE_MISSING
        {
            // RVA: 0x21E0C58
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SERVICE_MISSING");
            }
        }

        public static int SERVICE_VERSION_UPDATE_REQUIRED
        {
            // RVA: 0x21E0CB0
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SERVICE_VERSION_UPDATE_REQUIRED");
            }
        }

        public static int SERVICE_DISABLED
        {
            // RVA: 0x21E0D08
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SERVICE_DISABLED");
            }
        }

        public static int SIGN_IN_REQUIRED
        {
            // RVA: 0x21E0D60
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SIGN_IN_REQUIRED");
            }
        }

        public static int INVALID_ACCOUNT
        {
            // RVA: 0x21E0DB8
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "INVALID_ACCOUNT");
            }
        }

        public static int RESOLUTION_REQUIRED
        {
            // RVA: 0x21E0E10
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "RESOLUTION_REQUIRED");
            }
        }

        public static int NETWORK_ERROR
        {
            // RVA: 0x21E0E68
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "NETWORK_ERROR");
            }
        }

        public static int INTERNAL_ERROR
        {
            // RVA: 0x21E0EC0
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "INTERNAL_ERROR");
            }
        }

        public static int SERVICE_INVALID
        {
            // RVA: 0x21E0F18
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SERVICE_INVALID");
            }
        }

        public static int DEVELOPER_ERROR
        {
            // RVA: 0x21E0F70
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "DEVELOPER_ERROR");
            }
        }

        public static int LICENSE_CHECK_FAILED
        {
            // RVA: 0x21E0FC8
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "LICENSE_CHECK_FAILED");
            }
        }

        public static int CANCELED
        {
            // RVA: 0x21E1020
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "CANCELED");
            }
        }

        public static int TIMEOUT
        {
            // RVA: 0x21E1078
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "TIMEOUT");
            }
        }

        public static int INTERRUPTED
        {
            // RVA: 0x21E10D0
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "INTERRUPTED");
            }
        }

        public static int API_UNAVAILABLE
        {
            // RVA: 0x21E1128
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "API_UNAVAILABLE");
            }
        }

        public static int SIGN_IN_FAILED
        {
            // RVA: 0x21E1180
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SIGN_IN_FAILED");
            }
        }

        public static int SERVICE_UPDATING
        {
            // RVA: 0x21E11D8
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SERVICE_UPDATING");
            }
        }

        public static int SERVICE_MISSING_PERMISSION
        {
            // RVA: 0x21E1230
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "SERVICE_MISSING_PERMISSION");
            }
        }

        public static int DRIVE_EXTERNAL_STORAGE_REQUIRED
        {
            // RVA: 0x21E1288
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "DRIVE_EXTERNAL_STORAGE_REQUIRED");
            }
        }

        public static object CREATOR
        {
            // RVA: 0x21E12E0
            get
            {
                return JavaObjWrapper.GetStaticObjectField<object>(CLASS_NAME, "CREATOR", "Landroid/os/Parcelable$Creator;");
            }
        }

        public static string NULL
        {
            // RVA: 0x21E134C
            get
            {
                return JavaObjWrapper.GetStaticStringField(CLASS_NAME, "NULL");
            }
        }

        public static int CONTENTS_FILE_DESCRIPTOR
        {
            // RVA: 0x21E13A4
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "CONTENTS_FILE_DESCRIPTOR");
            }
        }

        public static int PARCELABLE_WRITE_RETURN_VALUE
        {
            // RVA: 0x21E13FC
            get
            {
                return JavaObjWrapper.GetStaticIntField(CLASS_NAME, "PARCELABLE_WRITE_RETURN_VALUE");
            }
        }

        // RVA: 0x21E1454
        public ConnectionResult(int arg_int_1, object arg_object_2, string arg_string_3)
        {
            base.CreateInstance(CLASS_NAME, arg_int_1, arg_object_2, arg_string_3);
        }

        // RVA: 0x21E15A0
        public ConnectionResult(int arg_int_1, object arg_object_2)
        {
            base.CreateInstance(CLASS_NAME, arg_int_1, arg_object_2);
        }

        // RVA: 0x21E16C0
        public ConnectionResult(int arg_int_1)
        {
            base.CreateInstance(CLASS_NAME, arg_int_1);
        }

        // RVA: 0x21E17AC
        public bool equals(object arg_object_1)
        {
            return base.InvokeCall<bool>("equals", "(Ljava/lang/Object;)Z", arg_object_1);
        }

        // RVA: 0x21E1880
        public string toString()
        {
            return base.InvokeCall<string>("toString", "()Ljava/lang/String;");
        }

        // RVA: 0x21E197C
        public int hashCode()
        {
            return base.InvokeCall<int>("hashCode", "()I");
        }

        // RVA: 0x21E1A78
        public int describeContents()
        {
            return base.InvokeCall<int>("describeContents", "()I");
        }

        // RVA: 0x21E1B74
        public object getResolution()
        {
            return base.InvokeCall<object>("getResolution", "()Landroid/app/PendingIntent;");
        }

        // RVA: 0x21E1C70
        public bool hasResolution()
        {
            return base.InvokeCall<bool>("hasResolution", "()Z");
        }

        // RVA: 0x21E1D6C
        public void startResolutionForResult(object arg_object_1, int arg_int_2)
        {
            base.InvokeCallVoid("startResolutionForResult", "(Landroid/app/Activity;I)V", arg_object_1, arg_int_2);
        }

        // RVA: 0x21E1E8C
        public void writeToParcel(object arg_object_1, int arg_int_2)
        {
            base.InvokeCallVoid("writeToParcel", "(Landroid/os/Parcel;I)V", arg_object_1, arg_int_2);
        }

        // RVA: 0x21E1FAC
        public int getErrorCode()
        {
            return base.InvokeCall<int>("getErrorCode", "()I");
        }

        // RVA: 0x21E20A8
        public string getErrorMessage()
        {
            return base.InvokeCall<string>("getErrorMessage", "()Ljava/lang/String;");
        }

        // RVA: 0x21E21A4
        public bool isSuccess()
        {
            return base.InvokeCall<bool>("isSuccess", "()Z");
        }
    }
}//
// ****   GENERATED FILE  DO NOT EDIT !!!  ****//
//
