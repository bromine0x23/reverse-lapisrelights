// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkMIDIEvent（Wwise MIDI 事件 SWIG 包装 + 嵌套联合结构，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（SWIG 生成模式）
// =============================================================================

using System;
using System.Runtime.InteropServices;

    public class AkMIDIEvent : IDisposable
    {
        private IntPtr swigCPtr;        // 0x10
        protected bool swigCMemOwn;     // 0x18

        internal AkMIDIEvent(IntPtr cPtr, bool cMemoryOwn)
        {
            swigCMemOwn = cMemoryOwn;
            swigCPtr = cPtr;
        }

        internal static IntPtr getCPtr(AkMIDIEvent obj)
        {
            return obj != null ? obj.swigCPtr : IntPtr.Zero;
        }

        internal virtual void setCPtr(IntPtr cPtr)
        {
            Dispose();
            swigCPtr = cPtr;
        }

        ~AkMIDIEvent()
        {
            Dispose();
        }

        public virtual void Dispose()
        {
            lock (this)
            {
                if (swigCPtr != IntPtr.Zero)
                {
                    if (swigCMemOwn)
                    {
                        swigCMemOwn = false;
                        AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent(swigCPtr);
                    }

                    swigCPtr = IntPtr.Zero;
                }

                GC.SuppressFinalize(this);
            }
        }

        public AkMIDIEvent()
        {
            swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent();
            swigCMemOwn = true;
        }

        public byte byChan
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byChan_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byChan_set(swigCPtr, value); }
        }

        public tGen Gen
        {
            get
            {
                IntPtr p = AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_Gen_get(swigCPtr);
                return p == IntPtr.Zero ? null : new tGen(p, false);
            }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_Gen_set(swigCPtr, tGen.getCPtr(value)); }
        }

        public tCc Cc
        {
            get
            {
                IntPtr p = AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_Cc_get(swigCPtr);
                return p == IntPtr.Zero ? null : new tCc(p, false);
            }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_Cc_set(swigCPtr, tCc.getCPtr(value)); }
        }

        public tNoteOnOff NoteOnOff
        {
            get
            {
                IntPtr p = AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_NoteOnOff_get(swigCPtr);
                return p == IntPtr.Zero ? null : new tNoteOnOff(p, false);
            }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_NoteOnOff_set(swigCPtr, tNoteOnOff.getCPtr(value)); }
        }

        public tPitchBend PitchBend
        {
            get
            {
                IntPtr p = AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_PitchBend_get(swigCPtr);
                return p == IntPtr.Zero ? null : new tPitchBend(p, false);
            }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_PitchBend_set(swigCPtr, tPitchBend.getCPtr(value)); }
        }

        public tNoteAftertouch NoteAftertouch
        {
            get
            {
                IntPtr p = AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_NoteAftertouch_get(swigCPtr);
                return p == IntPtr.Zero ? null : new tNoteAftertouch(p, false);
            }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_NoteAftertouch_set(swigCPtr, tNoteAftertouch.getCPtr(value)); }
        }

        public tChanAftertouch ChanAftertouch
        {
            get
            {
                IntPtr p = AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_ChanAftertouch_get(swigCPtr);
                return p == IntPtr.Zero ? null : new tChanAftertouch(p, false);
            }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_ChanAftertouch_set(swigCPtr, tChanAftertouch.getCPtr(value)); }
        }

        public tProgramChange ProgramChange
        {
            get
            {
                IntPtr p = AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_ProgramChange_get(swigCPtr);
                return p == IntPtr.Zero ? null : new tProgramChange(p, false);
            }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_ProgramChange_set(swigCPtr, tProgramChange.getCPtr(value)); }
        }

        public AkMIDIEventTypes byType
        {
            get { return (AkMIDIEventTypes)AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byType_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byType_set(swigCPtr, (int)value); }
        }

        public byte byOnOffNote
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byOnOffNote_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byOnOffNote_set(swigCPtr, value); }
        }

        public byte byVelocity
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byVelocity_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byVelocity_set(swigCPtr, value); }
        }

        public AkMIDICcTypes byCc
        {
            get { return (AkMIDICcTypes)AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byCc_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byCc_set(swigCPtr, (int)value); }
        }

        public byte byCcValue
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byCcValue_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byCcValue_set(swigCPtr, value); }
        }

        public byte byValueLsb
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byValueLsb_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byValueLsb_set(swigCPtr, value); }
        }

        public byte byValueMsb
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byValueMsb_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byValueMsb_set(swigCPtr, value); }
        }

        public byte byAftertouchNote
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byAftertouchNote_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byAftertouchNote_set(swigCPtr, value); }
        }

        public byte byNoteAftertouchValue
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byNoteAftertouchValue_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byNoteAftertouchValue_set(swigCPtr, value); }
        }

        public byte byChanAftertouchValue
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byChanAftertouchValue_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byChanAftertouchValue_set(swigCPtr, value); }
        }

        public byte byProgramNum
        {
            get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byProgramNum_get(swigCPtr); }
            set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_byProgramNum_set(swigCPtr, value); }
        }

        public class tGen : IDisposable
        {
            private IntPtr swigCPtr;        // 0x10
            protected bool swigCMemOwn;     // 0x18

            internal tGen(IntPtr cPtr, bool cMemoryOwn)
            {
                swigCMemOwn = cMemoryOwn;
                swigCPtr = cPtr;
            }

            internal static IntPtr getCPtr(tGen obj)
            {
                return obj != null ? obj.swigCPtr : IntPtr.Zero;
            }

            internal virtual void setCPtr(IntPtr cPtr)
            {
                Dispose();
                swigCPtr = cPtr;
            }

            ~tGen()
            {
                Dispose();
            }

            public virtual void Dispose()
            {
                lock (this)
                {
                    if (swigCPtr != IntPtr.Zero)
                    {
                        if (swigCMemOwn)
                        {
                            swigCMemOwn = false;
                            AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent_tGen(swigCPtr);
                        }

                        swigCPtr = IntPtr.Zero;
                    }

                    GC.SuppressFinalize(this);
                }
            }

            public tGen()
            {
                swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent_tGen();
                swigCMemOwn = true;
            }

            public byte byParam1
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tGen_byParam1_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tGen_byParam1_set(swigCPtr, value); }
            }

            public byte byParam2
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tGen_byParam2_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tGen_byParam2_set(swigCPtr, value); }
            }
        }

        public class tCc : IDisposable
        {
            private IntPtr swigCPtr;        // 0x10
            protected bool swigCMemOwn;     // 0x18

            internal tCc(IntPtr cPtr, bool cMemoryOwn)
            {
                swigCMemOwn = cMemoryOwn;
                swigCPtr = cPtr;
            }

            internal static IntPtr getCPtr(tCc obj)
            {
                return obj != null ? obj.swigCPtr : IntPtr.Zero;
            }

            internal virtual void setCPtr(IntPtr cPtr)
            {
                Dispose();
                swigCPtr = cPtr;
            }

            ~tCc()
            {
                Dispose();
            }

            public virtual void Dispose()
            {
                lock (this)
                {
                    if (swigCPtr != IntPtr.Zero)
                    {
                        if (swigCMemOwn)
                        {
                            swigCMemOwn = false;
                            AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent_tCc(swigCPtr);
                        }

                        swigCPtr = IntPtr.Zero;
                    }

                    GC.SuppressFinalize(this);
                }
            }

            public tCc()
            {
                swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent_tCc();
                swigCMemOwn = true;
            }

            public byte byCc
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tCc_byCc_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tCc_byCc_set(swigCPtr, value); }
            }

            public byte byValue
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tCc_byValue_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tCc_byValue_set(swigCPtr, value); }
            }
        }

        public class tNoteOnOff : IDisposable
        {
            private IntPtr swigCPtr;        // 0x10
            protected bool swigCMemOwn;     // 0x18

            internal tNoteOnOff(IntPtr cPtr, bool cMemoryOwn)
            {
                swigCMemOwn = cMemoryOwn;
                swigCPtr = cPtr;
            }

            internal static IntPtr getCPtr(tNoteOnOff obj)
            {
                return obj != null ? obj.swigCPtr : IntPtr.Zero;
            }

            internal virtual void setCPtr(IntPtr cPtr)
            {
                Dispose();
                swigCPtr = cPtr;
            }

            ~tNoteOnOff()
            {
                Dispose();
            }

            public virtual void Dispose()
            {
                lock (this)
                {
                    if (swigCPtr != IntPtr.Zero)
                    {
                        if (swigCMemOwn)
                        {
                            swigCMemOwn = false;
                            AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent_tNoteOnOff(swigCPtr);
                        }

                        swigCPtr = IntPtr.Zero;
                    }

                    GC.SuppressFinalize(this);
                }
            }

            public tNoteOnOff()
            {
                swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent_tNoteOnOff();
                swigCMemOwn = true;
            }

            public byte byNote
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteOnOff_byNote_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteOnOff_byNote_set(swigCPtr, value); }
            }

            public byte byVelocity
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteOnOff_byVelocity_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteOnOff_byVelocity_set(swigCPtr, value); }
            }
        }

        public class tPitchBend : IDisposable
        {
            private IntPtr swigCPtr;        // 0x10
            protected bool swigCMemOwn;     // 0x18

            internal tPitchBend(IntPtr cPtr, bool cMemoryOwn)
            {
                swigCMemOwn = cMemoryOwn;
                swigCPtr = cPtr;
            }

            internal static IntPtr getCPtr(tPitchBend obj)
            {
                return obj != null ? obj.swigCPtr : IntPtr.Zero;
            }

            internal virtual void setCPtr(IntPtr cPtr)
            {
                Dispose();
                swigCPtr = cPtr;
            }

            ~tPitchBend()
            {
                Dispose();
            }

            public virtual void Dispose()
            {
                lock (this)
                {
                    if (swigCPtr != IntPtr.Zero)
                    {
                        if (swigCMemOwn)
                        {
                            swigCMemOwn = false;
                            AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent_tPitchBend(swigCPtr);
                        }

                        swigCPtr = IntPtr.Zero;
                    }

                    GC.SuppressFinalize(this);
                }
            }

            public tPitchBend()
            {
                swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent_tPitchBend();
                swigCMemOwn = true;
            }

            public byte byValueLsb
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tPitchBend_byValueLsb_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tPitchBend_byValueLsb_set(swigCPtr, value); }
            }

            public byte byValueMsb
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tPitchBend_byValueMsb_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tPitchBend_byValueMsb_set(swigCPtr, value); }
            }
        }

        public class tNoteAftertouch : IDisposable
        {
            private IntPtr swigCPtr;        // 0x10
            protected bool swigCMemOwn;     // 0x18

            internal tNoteAftertouch(IntPtr cPtr, bool cMemoryOwn)
            {
                swigCMemOwn = cMemoryOwn;
                swigCPtr = cPtr;
            }

            internal static IntPtr getCPtr(tNoteAftertouch obj)
            {
                return obj != null ? obj.swigCPtr : IntPtr.Zero;
            }

            internal virtual void setCPtr(IntPtr cPtr)
            {
                Dispose();
                swigCPtr = cPtr;
            }

            ~tNoteAftertouch()
            {
                Dispose();
            }

            public virtual void Dispose()
            {
                lock (this)
                {
                    if (swigCPtr != IntPtr.Zero)
                    {
                        if (swigCMemOwn)
                        {
                            swigCMemOwn = false;
                            AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent_tNoteAftertouch(swigCPtr);
                        }

                        swigCPtr = IntPtr.Zero;
                    }

                    GC.SuppressFinalize(this);
                }
            }

            public tNoteAftertouch()
            {
                swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent_tNoteAftertouch();
                swigCMemOwn = true;
            }

            public byte byNote
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteAftertouch_byNote_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteAftertouch_byNote_set(swigCPtr, value); }
            }

            public byte byValue
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteAftertouch_byValue_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tNoteAftertouch_byValue_set(swigCPtr, value); }
            }
        }

        public class tChanAftertouch : IDisposable
        {
            private IntPtr swigCPtr;        // 0x10
            protected bool swigCMemOwn;     // 0x18

            internal tChanAftertouch(IntPtr cPtr, bool cMemoryOwn)
            {
                swigCMemOwn = cMemoryOwn;
                swigCPtr = cPtr;
            }

            internal static IntPtr getCPtr(tChanAftertouch obj)
            {
                return obj != null ? obj.swigCPtr : IntPtr.Zero;
            }

            internal virtual void setCPtr(IntPtr cPtr)
            {
                Dispose();
                swigCPtr = cPtr;
            }

            ~tChanAftertouch()
            {
                Dispose();
            }

            public virtual void Dispose()
            {
                lock (this)
                {
                    if (swigCPtr != IntPtr.Zero)
                    {
                        if (swigCMemOwn)
                        {
                            swigCMemOwn = false;
                            AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent_tChanAftertouch(swigCPtr);
                        }

                        swigCPtr = IntPtr.Zero;
                    }

                    GC.SuppressFinalize(this);
                }
            }

            public tChanAftertouch()
            {
                swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent_tChanAftertouch();
                swigCMemOwn = true;
            }

            public byte byValue
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tChanAftertouch_byValue_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tChanAftertouch_byValue_set(swigCPtr, value); }
            }
        }

        public class tProgramChange : IDisposable
        {
            private IntPtr swigCPtr;        // 0x10
            protected bool swigCMemOwn;     // 0x18

            internal tProgramChange(IntPtr cPtr, bool cMemoryOwn)
            {
                swigCMemOwn = cMemoryOwn;
                swigCPtr = cPtr;
            }

            internal static IntPtr getCPtr(tProgramChange obj)
            {
                return obj != null ? obj.swigCPtr : IntPtr.Zero;
            }

            internal virtual void setCPtr(IntPtr cPtr)
            {
                Dispose();
                swigCPtr = cPtr;
            }

            ~tProgramChange()
            {
                Dispose();
            }

            public virtual void Dispose()
            {
                lock (this)
                {
                    if (swigCPtr != IntPtr.Zero)
                    {
                        if (swigCMemOwn)
                        {
                            swigCMemOwn = false;
                            AkSoundEnginePINVOKE.CSharp_delete_AkMIDIEvent_tProgramChange(swigCPtr);
                        }

                        swigCPtr = IntPtr.Zero;
                    }

                    GC.SuppressFinalize(this);
                }
            }

            public tProgramChange()
            {
                swigCPtr = AkSoundEnginePINVOKE.CSharp_new_AkMIDIEvent_tProgramChange();
                swigCMemOwn = true;
            }

            public byte byProgramNum
            {
                get { return AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tProgramChange_byProgramNum_get(swigCPtr); }
                set { AkSoundEnginePINVOKE.CSharp_AkMIDIEvent_tProgramChange_byProgramNum_set(swigCPtr, value); }
            }
        }
    }
