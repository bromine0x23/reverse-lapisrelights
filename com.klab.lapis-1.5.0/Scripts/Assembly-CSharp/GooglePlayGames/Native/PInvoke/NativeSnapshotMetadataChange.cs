// <copyright file="NativeSnapshotMetadataChange.cs" company="Google Inc.">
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
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using C = GooglePlayGames.Native.Cwrapper.SnapshotMetadataChange;
    using B = GooglePlayGames.Native.Cwrapper.SnapshotMetadataChangeBuilder;
    using GooglePlayGames.OurUtils;
    using GooglePlayGames.BasicApi.SavedGame;

    internal class NativeSnapshotMetadataChange : BaseReferenceHolder
    {
        // RVA: 0x1C803D4
        internal NativeSnapshotMetadataChange(IntPtr selfPointer) : base(selfPointer)
        {
        }

        // RVA: 0x1C80448
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.SnapshotMetadataChange_Dispose(selfPointer);
        }

        // RVA: 0x1C80458
        internal static NativeSnapshotMetadataChange FromPointer(IntPtr pointer)
        {
            if (pointer.Equals(IntPtr.Zero))
            {
                return null;
            }

            return new NativeSnapshotMetadataChange(pointer);
        }

        internal class Builder : BaseReferenceHolder
        {
            // RVA: 0x1C804F4
            internal Builder() : base(B.SnapshotMetadataChange_Builder_Construct())
            {
            }

            // RVA: 0x1C8056C
            protected override void CallDispose(HandleRef selfPointer)
            {
                B.SnapshotMetadataChange_Builder_Dispose(selfPointer);
            }

            // RVA: 0x1C8057C
            internal Builder SetDescription(string description)
            {
                B.SnapshotMetadataChange_Builder_SetDescription(SelfPtr(), description);
                return this;
            }

            // RVA: 0x1C805B0
            internal Builder SetPlayedTime(ulong playedTime)
            {
                B.SnapshotMetadataChange_Builder_SetPlayedTime(SelfPtr(), playedTime);
                return this;
            }

            // RVA: 0x1C805E4
            internal Builder SetCoverImageFromPngData(byte[] pngData)
            {
                Misc.CheckNotNull(pngData);
                B.SnapshotMetadataChange_Builder_SetCoverImageFromPngData(SelfPtr(), pngData, new UIntPtr((ulong)pngData.LongLength));
                return this;
            }

            // RVA: 0x1C80694
            internal Builder From(SavedGameMetadataUpdate update)
            {
                Builder retval = this;
                if (update.IsDescriptionUpdated)
                {
                    retval = retval.SetDescription(update.UpdatedDescription);
                }

                if (update.IsCoverImageUpdated)
                {
                    retval = retval.SetCoverImageFromPngData(update.UpdatedPngCoverImage);
                }

                if (update.IsPlayedTimeUpdated)
                {
                    retval = retval.SetPlayedTime((ulong)update.UpdatedPlayedTime.Value.TotalMilliseconds);
                }

                return retval;
            }

            // RVA: 0x1C80798
            internal NativeSnapshotMetadataChange Build()
            {
                return FromPointer(B.SnapshotMetadataChange_Builder_Create(SelfPtr()));
            }
        }
    }
}
