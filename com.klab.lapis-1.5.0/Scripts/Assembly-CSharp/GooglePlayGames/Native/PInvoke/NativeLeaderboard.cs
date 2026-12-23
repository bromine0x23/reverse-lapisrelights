// <copyright file="NativeLeaderboard.cs" company="Google Inc.">
// Copyright (C) 2015 Google Inc. All Rights Reserved.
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

    internal class NativeLeaderboard : BaseReferenceHolder
    {
        // RVA: 0x1C7E348
        internal NativeLeaderboard(IntPtr selfPtr) : base(selfPtr)
        {
        }

        // RVA: 0x1C7E3BC
        protected override void CallDispose(HandleRef selfPointer)
        {
            Leaderboard.Leaderboard_Dispose(selfPointer);
        }

        // RVA: 0x1C7A924
        internal string Title()
        {
            return PInvokeUtilities.OutParamsToString((out_string, out_size) => Leaderboard.Leaderboard_Name(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C77C40
        internal static NativeLeaderboard FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeLeaderboard(pointer);
        }
    }
}
