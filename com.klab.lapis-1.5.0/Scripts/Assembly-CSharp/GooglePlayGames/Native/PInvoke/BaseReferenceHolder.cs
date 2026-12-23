// <copyright file="BaseReferenceHolder.cs" company="Google Inc.">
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
    using System;
    using System.Runtime.InteropServices;
    using System.Collections.Generic;
    using GooglePlayGames.OurUtils;

    internal abstract class BaseReferenceHolder : IDisposable
    {
        private static Dictionary<HandleRef, BaseReferenceHolder> _refs = new Dictionary<HandleRef, BaseReferenceHolder>();
        private HandleRef mSelfPointer;
        // RVA: 0x1C7641C
        protected bool IsDisposed()
        {
            return PInvokeUtilities.IsNull(mSelfPointer);
        }

        // RVA: 0x1C75910
        protected HandleRef SelfPtr()
        {
            if (IsDisposed())
            {
                throw new InvalidOperationException("Attempted to use object after it was cleaned up");
            }

            return mSelfPointer;
        }

        // RVA: 0x1C75854
        public BaseReferenceHolder(IntPtr pointer)
        {
            mSelfPointer = PInvokeUtilities.CheckNonNull(new HandleRef(this, pointer));
        }

        protected abstract void CallDispose(HandleRef selfPointer);
        // RVA: 0x1C765A0
        ~BaseReferenceHolder()
        {
            Dispose(true);
        }

        // RVA: 0x1C725CC
        public void Dispose()
        {
            Dispose(false);
            System.GC.SuppressFinalize(this);
        }

        // RVA: 0x1C76734
        internal IntPtr AsPointer()
        {
            return SelfPtr().Handle;
        }

        // RVA: 0x1C7660C
        private void Dispose(bool fromFinalizer)
        {
            if (fromFinalizer || !_refs.ContainsKey(mSelfPointer))
            {
                if (!PInvokeUtilities.IsNull(mSelfPointer))
                {
                    CallDispose(mSelfPointer);
                    mSelfPointer = new HandleRef(this, IntPtr.Zero);
                }
            }
        }

        // RVA: 0x1C6F514
        internal void ReferToMe()
        {
            _refs[SelfPtr()] = this;
        }

        // RVA: 0x1C714D8
        internal void ForgetMe()
        {
            if (_refs.ContainsKey(SelfPtr()))
            {
                _refs.Remove(SelfPtr());
                Dispose(false);
            }
        }
    }
}
