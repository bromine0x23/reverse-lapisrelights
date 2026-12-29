// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Game.VerManifestResponse
//  来源：Il2CppDumper 元数据（签名精确）+ libil2cpp.so 反汇编（方法体）
// =============================================================================

using System.Diagnostics;
using System;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System.Collections;
using System.Collections.Generic;

namespace Game
{
    public sealed class VerManifestResponse : IMessage<VerManifestResponse>, IMessage, IEquatable<VerManifestResponse>, IDeepCloneable<VerManifestResponse>
    {
        private static readonly MessageParser<VerManifestResponse> _parser;
        private UnknownFieldSet _unknownFields;
        public const int ResVerFieldNumber = 1;
        private string resVer_;
        public const int MainResVerFieldNumber = 2;
        private string mainResVer_;
        public static MessageParser<VerManifestResponse> Parser
        {
            // RVA: 0x192A188
            get
            {
                return _parser;
            }
        }
        public static MessageDescriptor Descriptor
        {
            // RVA: 0x192A1F0
            get
            {
                return CommonReflection.Descriptor.MessageTypes[7];
            }
        }
        public string ResVer
        {
            // RVA: 0x192A46C
            get
            {
                return resVer_;
            }
            // RVA: 0x192A474
            set
            {
                resVer_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public string MainResVer
        {
            // RVA: 0x192A4E4
            get
            {
                return mainResVer_;
            }
            // RVA: 0x192A4EC
            set
            {
                mainResVer_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }

        MessageDescriptor IMessage.Descriptor
        {
            // RVA: 0x192A30C
            get { return Descriptor; }
        }

        // RVA: 0x192A368
        [DebuggerNonUserCode]
        public VerManifestResponse()
        {
            resVer_ = "";
            mainResVer_ = "";
        }

        // RVA: 0x192A3C0
        [DebuggerNonUserCode]
        public VerManifestResponse(VerManifestResponse other)
        {
            resVer_ = other.resVer_;
            mainResVer_ = other.mainResVer_;
            _unknownFields = UnknownFieldSet.Clone(other._unknownFields);
        }

        // RVA: 0x192A40C
        [DebuggerNonUserCode]
        public VerManifestResponse Clone()
        {
            return new VerManifestResponse(this);
        }

        // RVA: 0x192A55C
        [DebuggerNonUserCode]
        public override bool Equals(object other)
        {
            return Equals(other as VerManifestResponse);
        }

        // RVA: 0x192A5D0
        [DebuggerNonUserCode]
        public bool Equals(VerManifestResponse other)
        {
            if (ReferenceEquals(other, null)) {
                return false;
            }
            if (ReferenceEquals(other, this)) {
                return true;
            }
            if (ResVer != other.ResVer) return false;
            if (MainResVer != other.MainResVer) return false;
            return Equals(_unknownFields, other._unknownFields);
        }

        // RVA: 0x192A648
        [DebuggerNonUserCode]
        public override int GetHashCode()
        {
            int hash = 1;
            if (ResVer.Length != 0) hash ^= ResVer.GetHashCode();
            if (MainResVer.Length != 0) hash ^= MainResVer.GetHashCode();
            if (_unknownFields != null) {
                hash ^= _unknownFields.GetHashCode();
            }
            return hash;
        }

        // RVA: 0x192A6CC
        [DebuggerNonUserCode]
        public override string ToString()
        {
            return JsonFormatter.ToDiagnosticString(this);
        }

        // RVA: 0x192A734
        [DebuggerNonUserCode]
        public void WriteTo(CodedOutputStream output)
        {
            if (ResVer.Length != 0) {
                output.WriteRawTag(10);
                output.WriteString(ResVer);
            }
            if (MainResVer.Length != 0) {
                output.WriteRawTag(18);
                output.WriteString(MainResVer);
            }
            if (_unknownFields != null) {
                _unknownFields.WriteTo(output);
            }
        }

        // RVA: 0x192A7DC
        [DebuggerNonUserCode]
        public int CalculateSize()
        {
            int size = 0;
            if (ResVer.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(ResVer);
            }
            if (MainResVer.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(MainResVer);
            }
            if (_unknownFields != null) {
                size += _unknownFields.CalculateSize();
            }
            return size;
        }

        // RVA: 0x192A8CC
        [DebuggerNonUserCode]
        public void MergeFrom(VerManifestResponse other)
        {
            if (other == null) {
                return;
            }
            if (other.ResVer.Length != 0) {
                ResVer = other.ResVer;
            }
            if (other.MainResVer.Length != 0) {
                MainResVer = other.MainResVer;
            }
            _unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
        }

        // RVA: 0x192A938
        [DebuggerNonUserCode]
        public void MergeFrom(CodedInputStream input)
        {
            uint tag;
            while ((tag = input.ReadTag()) != 0) {
                switch (tag) {
                    default:
                        _unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
                        break;
                    case 10: {
                        ResVer = input.ReadString();
                        break;
                    }
                    case 18: {
                        MainResVer = input.ReadString();
                        break;
                    }
                }
            }
        }

        // RVA: 0x192A9D0
        static VerManifestResponse()
        {
            _parser = new MessageParser<VerManifestResponse>(() => new VerManifestResponse());
        }
    }
}
