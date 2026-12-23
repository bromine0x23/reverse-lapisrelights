// <copyright file="NativeSnapshotMetadata.cs" company="Google Inc.">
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
    using GooglePlayGames.BasicApi.SavedGame;
    using Types = GooglePlayGames.Native.Cwrapper.Types;
    using C = GooglePlayGames.Native.Cwrapper.SnapshotMetadata;

    internal class NativeSnapshotMetadata : BaseReferenceHolder, ISavedGameMetadata
    {
        // RVA: 0x1C7FCC0
        internal NativeSnapshotMetadata(IntPtr selfPointer) : base(selfPointer)
        {
        }

        public bool IsOpen
        {
            // RVA: 0x1C7FD34
            get
            {
                return C.SnapshotMetadata_IsOpen(SelfPtr());
            }
        }

        public string Filename
        {
            // RVA: 0x1C7FD4C
            get
            {
                return PInvokeUtilities.OutParamsToString((out_string, out_size) => C.SnapshotMetadata_FileName(SelfPtr(), out_string, out_size));
            }
        }

        public string Description
        {
            // RVA: 0x1C7FDDC
            get
            {
                return PInvokeUtilities.OutParamsToString((out_string, out_size) => C.SnapshotMetadata_Description(SelfPtr(), out_string, out_size));
            }
        }

        public string CoverImageURL
        {
            // RVA: 0x1C7FE6C
            get
            {
                return PInvokeUtilities.OutParamsToString((out_string, out_size) => C.SnapshotMetadata_CoverImageURL(SelfPtr(), out_string, out_size));
            }
        }

        public TimeSpan TotalTimePlayed
        {
            // RVA: 0x1C7FEFC
            get
            {
                var playedTime = C.SnapshotMetadata_PlayedTime(SelfPtr());
                // In the case of an unknown play time, we received -1 here. Use 0 instead.
                if (playedTime < 0)
                {
                    return TimeSpan.FromMilliseconds(0);
                }

                return TimeSpan.FromMilliseconds(playedTime);
            }
        }

        public DateTime LastModifiedTimestamp
        {
            // RVA: 0x1C7FFA8
            get
            {
                return PInvokeUtilities.FromMillisSinceUnixEpoch(C.SnapshotMetadata_LastModifiedTime(SelfPtr()));
            }
        }

        // RVA: 0x1C800DC
        public override string ToString()
        {
            if (IsDisposed())
            {
                return "[NativeSnapshotMetadata: DELETED]";
            }

            return string.Format("[NativeSnapshotMetadata: IsOpen={0}, Filename={1}, " + "Description={2}, CoverImageUrl={3}, TotalTimePlayed={4}, LastModifiedTimestamp={5}]", IsOpen, Filename, Description, CoverImageURL, TotalTimePlayed, LastModifiedTimestamp);
        }

        // RVA: 0x1C8032C
        protected override void CallDispose(HandleRef selfPointer)
        {
            C.SnapshotMetadata_Dispose(SelfPtr());
        }
    }
}
