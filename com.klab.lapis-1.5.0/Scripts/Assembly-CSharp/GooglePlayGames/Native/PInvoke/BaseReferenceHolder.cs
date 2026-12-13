// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  GooglePlayGames.Native.PInvoke.BaseReferenceHolder
//  来源：Il2CppDumper 元数据 + Cpp2IL + ICSharpCode.Decompiler + IDA 反汇编
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke
{
    internal abstract class BaseReferenceHolder : IDisposable
    {
        private static Dictionary<HandleRef, BaseReferenceHolder> _refs;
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
                throw new InvalidOperationException(
                    "Attempted to use a reference that has already been disposed.");
            }
            return mSelfPointer;
        }

        protected BaseReferenceHolder() { }

        // RVA: 0x1C75854
        public BaseReferenceHolder(IntPtr pointer)
        {
            mSelfPointer = PInvokeUtilities.CheckNonNull(new HandleRef(this, pointer));
        }

        protected abstract void CallDispose(HandleRef selfPointer);

        // RVA: 0x1C765A0
        ~BaseReferenceHolder()
        {
            Dispose(false);
        }

        // RVA: 0x1C725CC
        public void Dispose()
        {
            Dispose(false);
            GC.SuppressFinalize(this);
        }

        // RVA: 0x1C76734
        internal IntPtr AsPointer()
        {
            return SelfPtr().Handle;
        }

        // RVA: 0x1C7660C
        private void Dispose(bool fromFinalizer)
        {
            if (!fromFinalizer)
            {
                lock (_refs)
                {
                    if (_refs.ContainsKey(mSelfPointer)) _refs.Remove(mSelfPointer);
                }
            }

            if (!PInvokeUtilities.IsNull(mSelfPointer))
            {
                CallDispose(mSelfPointer);
                mSelfPointer = new HandleRef(this, IntPtr.Zero);
            }
        }

        // RVA: 0x1C6F514
        internal void ReferToMe()
        {
            lock (_refs)
            {
                _refs[SelfPtr()] = this;
            }
        }

        // RVA: 0x1C714D8
        internal void ForgetMe()
        {
            lock (_refs)
            {
                if (_refs.ContainsKey(SelfPtr()))
                {
                    _refs.Remove(SelfPtr());
                    Dispose();
                }
            }
        }

        // RVA: 0x1C7674C
        static BaseReferenceHolder()
        {
            _refs = new Dictionary<HandleRef, BaseReferenceHolder>();
        }
    }
}
