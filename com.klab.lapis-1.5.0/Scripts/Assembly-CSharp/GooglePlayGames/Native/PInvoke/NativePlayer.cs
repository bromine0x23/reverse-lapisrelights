// <copyright file="NativePlayer.cs" company="Google Inc.">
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
// Lapis 1.5.0: Android, GameInfo and RVA annotations adapted from GPGS cddb95f.

namespace GooglePlayGames.Native.PInvoke
{
    using System;
    using System.Runtime.InteropServices;
    using GooglePlayGames.BasicApi.Multiplayer;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using C = GooglePlayGames.Native.Cwrapper.Player;

    internal class NativePlayer : BaseReferenceHolder
    {
        // RVA: 0x1C7BEB4
        internal NativePlayer(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C7ECBC
        internal string Id()
        {
            return PInvokeUtilities.OutParamsToString((out_string, out_size) => C.Player_Id(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7ED4C
        internal string Name()
        {
            return PInvokeUtilities.OutParamsToString((out_string, out_size) => C.Player_Name(SelfPtr(), out_string, out_size));
        }

        // RVA: 0x1C7EDDC
        internal string AvatarURL()
        {
            return PInvokeUtilities.OutParamsToString((out_string, out_size) => C.Player_AvatarUrl(SelfPtr(), Types.ImageResolution.ICON, out_string, out_size));
        }

        // RVA: 0x1C7EE6C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.Player_Dispose(selfPointer);
        }

        // RVA: 0x1C7BFC8
        internal Player AsPlayer()
        {
            return new Player(Name(), Id(), AvatarURL());
        }
    }
}
