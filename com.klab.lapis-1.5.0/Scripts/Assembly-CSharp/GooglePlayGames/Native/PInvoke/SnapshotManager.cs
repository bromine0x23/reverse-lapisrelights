// <copyright file="SnapshotManager.cs" company="Google Inc.">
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

namespace GooglePlayGames.Native.PInvoke
{
    using GooglePlayGames.OurUtils;
    using System;
    using System.Runtime.InteropServices;
    using System.Collections.Generic;
    using C = GooglePlayGames.Native.Cwrapper.SnapshotManager;
    using Status = GooglePlayGames.Native.Cwrapper.CommonErrorStatus;
    using Types = GooglePlayGames.Native.Cwrapper.Types;

    internal class SnapshotManager
    {
        private readonly GameServices mServices;
        // RVA: 0x17F6ED4
        internal SnapshotManager(GameServices services)
        {
            mServices = Misc.CheckNotNull(services);
        }

        // RVA: 0x17F6F44
        internal void FetchAll(Types.DataSource source, Action<FetchAllResponse> callback)
        {
            C.SnapshotManager_FetchAll(mServices.AsHandle(), source, InternalFetchAllCallback, Callbacks.ToIntPtr<FetchAllResponse>(callback, FetchAllResponse.FromPointer));
        }

        // RVA: 0x17F6C2C
        [AOT.MonoPInvokeCallback(typeof(C.FetchAllCallback))]
        internal static void InternalFetchAllCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("SnapshotManager#FetchAllCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F7068
        internal void SnapshotSelectUI(bool allowCreate, bool allowDelete, uint maxSnapshots, string uiTitle, Action<SnapshotSelectUIResponse> callback)
        {
            C.SnapshotManager_ShowSelectUIOperation(mServices.AsHandle(), allowCreate, allowDelete, maxSnapshots, uiTitle, InternalSnapshotSelectUICallback, Callbacks.ToIntPtr<SnapshotSelectUIResponse>(callback, SnapshotSelectUIResponse.FromPointer));
        }

        // RVA: 0x17F6CB4
        [AOT.MonoPInvokeCallback(typeof(C.SnapshotSelectUICallback))]
        internal static void InternalSnapshotSelectUICallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("SnapshotManager#SnapshotSelectUICallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F71C0
        internal void Open(string fileName, Types.DataSource source, Types.SnapshotConflictPolicy conflictPolicy, Action<OpenResponse> callback)
        {
            Misc.CheckNotNull(fileName);
            Misc.CheckNotNull(callback);
            C.SnapshotManager_Open(mServices.AsHandle(), source, fileName, conflictPolicy, InternalOpenCallback, Callbacks.ToIntPtr<OpenResponse>(callback, OpenResponse.FromPointer));
        }

        // RVA: 0x17F6D3C
        [AOT.MonoPInvokeCallback(typeof(C.OpenCallback))]
        internal static void InternalOpenCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("SnapshotManager#OpenCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F7324
        internal void Commit(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, byte[] updatedData, Action<CommitResponse> callback)
        {
            Misc.CheckNotNull(metadata);
            Misc.CheckNotNull(metadataChange);
            C.SnapshotManager_Commit(mServices.AsHandle(), metadata.AsPointer(), metadataChange.AsPointer(), updatedData, new UIntPtr((ulong)updatedData.Length), InternalCommitCallback, Callbacks.ToIntPtr<CommitResponse>(callback, CommitResponse.FromPointer));
        }

        // RVA: 0x17F74D8
        internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, Action<OpenResponse> callback)
        {
            Misc.CheckNotNull(metadata);
            Misc.CheckNotNull(metadataChange);
            Misc.CheckNotNull(conflictId);
            C.SnapshotManager_ResolveConflict(mServices.AsHandle(), conflictId, metadata.AsPointer(), metadataChange.AsPointer(), InternalOpenCallback, Callbacks.ToIntPtr<OpenResponse>(callback, OpenResponse.FromPointer));
        }

        // RVA: 0x17F767C
        internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, byte[] updatedData, Action<OpenResponse> callback)
        {
            Misc.CheckNotNull(metadata);
            Misc.CheckNotNull(metadataChange);
            Misc.CheckNotNull(conflictId);
            Misc.CheckNotNull(updatedData);
            C.SnapshotManager_ResolveConflict(mServices.AsHandle(), conflictId, metadata.AsPointer(), metadataChange.AsPointer(), updatedData, new UIntPtr((ulong)updatedData.Length), InternalOpenCallback, Callbacks.ToIntPtr<OpenResponse>(callback, OpenResponse.FromPointer));
        }

        // RVA: 0x17F6DC4
        [AOT.MonoPInvokeCallback(typeof(C.CommitCallback))]
        internal static void InternalCommitCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("SnapshotManager#CommitCallback", Callbacks.Type.Temporary, response, data);
        }

        // RVA: 0x17F7864
        internal void Delete(NativeSnapshotMetadata metadata)
        {
            Misc.CheckNotNull(metadata);
            C.SnapshotManager_Delete(mServices.AsHandle(), metadata.AsPointer());
        }

        // RVA: 0x17F7900
        internal void Read(NativeSnapshotMetadata metadata, Action<ReadResponse> callback)
        {
            Misc.CheckNotNull(metadata);
            Misc.CheckNotNull(callback);
            C.SnapshotManager_Read(mServices.AsHandle(), metadata.AsPointer(), InternalReadCallback, Callbacks.ToIntPtr<ReadResponse>(callback, ReadResponse.FromPointer));
        }

        // RVA: 0x17F6E4C
        [AOT.MonoPInvokeCallback(typeof(C.ReadCallback))]
        internal static void InternalReadCallback(IntPtr response, IntPtr data)
        {
            Callbacks.PerformInternalCallback("SnapshotManager#ReadCallback", Callbacks.Type.Temporary, response, data);
        }

        internal class OpenResponse : BaseReferenceHolder
        {
            // RVA: 0x17F7F68
            internal OpenResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F7FE0
            internal bool RequestSucceeded()
            {
                return ResponseStatus() > 0;
            }

            // RVA: 0x17F8008
            internal Status.SnapshotOpenStatus ResponseStatus()
            {
                return C.SnapshotManager_OpenResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F8024
            internal string ConflictId()
            {
                if (ResponseStatus() != Status.SnapshotOpenStatus.VALID_WITH_CONFLICT)
                {
                    throw new InvalidOperationException("OpenResponse did not have a conflict");
                }

                return PInvokeUtilities.OutParamsToString((out_string, out_size) => C.SnapshotManager_OpenResponse_GetConflictId(SelfPtr(), out_string, out_size));
            }

            // RVA: 0x17F8110
            internal NativeSnapshotMetadata Data()
            {
                if (ResponseStatus() != Status.SnapshotOpenStatus.VALID)
                {
                    throw new InvalidOperationException("OpenResponse had a conflict");
                }

                return new NativeSnapshotMetadata(C.SnapshotManager_OpenResponse_GetData(SelfPtr()));
            }

            // RVA: 0x17F81E8
            internal NativeSnapshotMetadata ConflictOriginal()
            {
                if (ResponseStatus() != Status.SnapshotOpenStatus.VALID_WITH_CONFLICT)
                {
                    throw new InvalidOperationException("OpenResponse did not have a conflict");
                }

                return new NativeSnapshotMetadata(C.SnapshotManager_OpenResponse_GetConflictOriginal(SelfPtr()));
            }

            // RVA: 0x17F82C0
            internal NativeSnapshotMetadata ConflictUnmerged()
            {
                if (ResponseStatus() != Status.SnapshotOpenStatus.VALID_WITH_CONFLICT)
                {
                    throw new InvalidOperationException("OpenResponse did not have a conflict");
                }

                return new NativeSnapshotMetadata(C.SnapshotManager_OpenResponse_GetConflictUnmerged(SelfPtr()));
            }

            // RVA: 0x17F8398
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.SnapshotManager_OpenResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F83A8
            internal static OpenResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new OpenResponse(pointer);
            }
        }

        internal class FetchAllResponse : BaseReferenceHolder
        {
            // RVA: 0x17F7CA4
            internal FetchAllResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F7D1C
            internal Status.ResponseStatus ResponseStatus()
            {
                return C.SnapshotManager_FetchAllResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F7D38
            internal bool RequestSucceeded()
            {
                return ResponseStatus() > 0;
            }

            // RVA: 0x17F7D60
            internal IEnumerable<NativeSnapshotMetadata> Data()
            {
                return PInvokeUtilities.ToEnumerable<NativeSnapshotMetadata>(C.SnapshotManager_FetchAllResponse_GetData_Length(SelfPtr()), index => new NativeSnapshotMetadata(C.SnapshotManager_FetchAllResponse_GetData_GetElement(SelfPtr(), index)));
            }

            // RVA: 0x17F7E2C
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.SnapshotManager_FetchAllResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F7E3C
            internal static FetchAllResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new FetchAllResponse(pointer);
            }
        }

        internal class CommitResponse : BaseReferenceHolder
        {
            // RVA: 0x17F7A64
            internal CommitResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F7ADC
            internal Status.ResponseStatus ResponseStatus()
            {
                return C.SnapshotManager_CommitResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F7AF8
            internal bool RequestSucceeded()
            {
                return ResponseStatus() > 0;
            }

            // RVA: 0x17F7B20
            internal NativeSnapshotMetadata Data()
            {
                if (!RequestSucceeded())
                {
                    throw new InvalidOperationException("Request did not succeed");
                }

                return new NativeSnapshotMetadata(C.SnapshotManager_CommitResponse_GetData(SelfPtr()));
            }

            // RVA: 0x17F7BF8
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.SnapshotManager_CommitResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F7C08
            internal static CommitResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new CommitResponse(pointer);
            }
        }

        internal class ReadResponse : BaseReferenceHolder
        {
            // RVA: 0x17F8478
            internal ReadResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F84F0
            internal Status.ResponseStatus ResponseStatus()
            {
                return C.SnapshotManager_CommitResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F850C
            internal bool RequestSucceeded()
            {
                return ResponseStatus() > 0;
            }

            // RVA: 0x17F8534
            internal byte[] Data()
            {
                if (!RequestSucceeded())
                {
                    throw new InvalidOperationException("Request did not succeed");
                }

                return PInvokeUtilities.OutParamsToArray<byte>((out_bytes, out_size) => C.SnapshotManager_ReadResponse_GetData(SelfPtr(), out_bytes, out_size));
            }

            // RVA: 0x17F8630
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.SnapshotManager_ReadResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F8640
            internal static ReadResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new ReadResponse(pointer);
            }
        }

        internal class SnapshotSelectUIResponse : BaseReferenceHolder
        {
            // RVA: 0x17F8710
            internal SnapshotSelectUIResponse(IntPtr selfPointer) : base(selfPointer)
            {
            }

            // RVA: 0x17F8788
            internal Status.UIStatus RequestStatus()
            {
                return C.SnapshotManager_SnapshotSelectUIResponse_GetStatus(SelfPtr());
            }

            // RVA: 0x17F87A4
            internal bool RequestSucceeded()
            {
                return RequestStatus() > 0;
            }

            // RVA: 0x17F87CC
            internal NativeSnapshotMetadata Data()
            {
                if (!RequestSucceeded())
                {
                    throw new InvalidOperationException("Request did not succeed");
                }

                return new NativeSnapshotMetadata(C.SnapshotManager_SnapshotSelectUIResponse_GetData(SelfPtr()));
            }

            // RVA: 0x17F88A4
            protected override void CallDispose(HandleRef selfPointer)
            {
                C.SnapshotManager_SnapshotSelectUIResponse_Dispose(selfPointer);
            }

            // RVA: 0x17F88B4
            internal static SnapshotSelectUIResponse FromPointer(IntPtr pointer)
            {
                if (pointer.Equals(IntPtr.Zero))
                {
                    return null;
                }

                return new SnapshotSelectUIResponse(pointer);
            }
        }
    }
}
