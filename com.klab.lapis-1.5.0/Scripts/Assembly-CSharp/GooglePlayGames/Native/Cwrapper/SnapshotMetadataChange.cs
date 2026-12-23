// <copyright file="SnapshotMetadataChange.cs" company="Google Inc.">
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

namespace GooglePlayGames.Native.Cwrapper
{
    using System;
    using System.Runtime.InteropServices;
    using System.Text;

    internal static class SnapshotMetadataChange
    {
        // RVA: 0x2DEDD24
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(size_t) */ UIntPtr SnapshotMetadataChange_Description(HandleRef self, [In, Out] /* from(char *) */ char[] out_arg, /* from(size_t) */
        UIntPtr out_size);
        // RVA: 0x2DEDE78
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(SnapshotMetadataChange_CoverImage_t) */ IntPtr SnapshotMetadataChange_Image(HandleRef self);
        // RVA: 0x2DEDEF8
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool SnapshotMetadataChange_PlayedTimeIsChanged(HandleRef self);
        // RVA: 0x2DEDF80
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool SnapshotMetadataChange_Valid(HandleRef self);
        // RVA: 0x2DEE008
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern /* from(uint64_t) */ ulong SnapshotMetadataChange_PlayedTime(HandleRef self);
        // RVA: 0x2DEE088
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        internal static extern void SnapshotMetadataChange_Dispose(HandleRef self);
        // RVA: 0x2DEE108
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool SnapshotMetadataChange_ImageIsChanged(HandleRef self);
        // RVA: 0x2DEE190
        [DllImport(SymbolLocation.NativeSymbolLocation)]
        [return: MarshalAs(UnmanagedType.I1)]
        internal static extern /* from(bool) */ bool SnapshotMetadataChange_DescriptionIsChanged(HandleRef self);
    }
}
