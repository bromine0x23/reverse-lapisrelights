// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Game.MaintenanceRequest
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
    public sealed class MaintenanceRequest : IMessage<MaintenanceRequest>, IMessage, IEquatable<MaintenanceRequest>, IDeepCloneable<MaintenanceRequest>
    {
        private static readonly MessageParser<MaintenanceRequest> _parser;
        private UnknownFieldSet _unknownFields;
        public const int PlayerIdFieldNumber = 1;
        private long playerId_;
        public static MessageParser<MaintenanceRequest> Parser
        {
            // RVA: 0x1A41CD8
            get
            {
                return _parser;
            }
        }
        public static MessageDescriptor Descriptor
        {
            // RVA: 0x1A41D40
            get
            {
                return CommonReflection.Descriptor.MessageTypes[8];
            }
        }
        public long PlayerId
        {
            // RVA: 0x1A41F68
            get
            {
                return playerId_;
            }
            // RVA: 0x1A41F70
            set
            {
                playerId_ = value;
            }
        }

        MessageDescriptor IMessage.Descriptor
        {
            // RVA: 0x1A41E5C
            get { return Descriptor; }
        }

        // RVA: 0x1A41EB8
        [DebuggerNonUserCode]
        public MaintenanceRequest()
        {

        }

        // RVA: 0x1A41EC0
        [DebuggerNonUserCode]
        public MaintenanceRequest(MaintenanceRequest other)
        {
            playerId_ = other.playerId_;
            _unknownFields = UnknownFieldSet.Clone(other._unknownFields);
        }

        // RVA: 0x1A41F08
        [DebuggerNonUserCode]
        public MaintenanceRequest Clone()
        {
            return new MaintenanceRequest(this);
        }

        // RVA: 0x1A41F78
        [DebuggerNonUserCode]
        public override bool Equals(object other)
        {
            return Equals(other as MaintenanceRequest);
        }

        // RVA: 0x1A41FEC
        [DebuggerNonUserCode]
        public bool Equals(MaintenanceRequest other)
        {
            if (ReferenceEquals(other, null)) {
                return false;
            }
            if (ReferenceEquals(other, this)) {
                return true;
            }
            if (PlayerId != other.PlayerId) return false;
            return Equals(_unknownFields, other._unknownFields);
        }

        // RVA: 0x1A42028
        [DebuggerNonUserCode]
        public override int GetHashCode()
        {
            int hash = 1;
            if (PlayerId != 0) hash ^= PlayerId.GetHashCode();
            if (_unknownFields != null) {
                hash ^= _unknownFields.GetHashCode();
            }
            return hash;
        }

        // RVA: 0x1A42090
        [DebuggerNonUserCode]
        public override string ToString()
        {
            return JsonFormatter.ToDiagnosticString(this);
        }

        // RVA: 0x1A420F8
        [DebuggerNonUserCode]
        public void WriteTo(CodedOutputStream output)
        {
            if (PlayerId != 0) {
                output.WriteRawTag(8);
                output.WriteInt64(PlayerId);
            }
            if (_unknownFields != null) {
                _unknownFields.WriteTo(output);
            }
        }

        // RVA: 0x1A42164
        [DebuggerNonUserCode]
        public int CalculateSize()
        {
            int size = 0;
            if (PlayerId != 0) {
                size += 1 + CodedOutputStream.ComputeInt64Size(PlayerId);
            }
            if (_unknownFields != null) {
                size += _unknownFields.CalculateSize();
            }
            return size;
        }

        // RVA: 0x1A421F4
        [DebuggerNonUserCode]
        public void MergeFrom(MaintenanceRequest other)
        {
            if (other == null) {
                return;
            }
            if (other.PlayerId != 0) {
                PlayerId = other.PlayerId;
            }
            _unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
        }

        // RVA: 0x1A42234
        [DebuggerNonUserCode]
        public void MergeFrom(CodedInputStream input)
        {
            uint tag;
            while ((tag = input.ReadTag()) != 0) {
                switch (tag) {
                    default:
                        _unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
                        break;
                    case 8: {
                        PlayerId = input.ReadInt64();
                        break;
                    }
                }
            }
        }

        // RVA: 0x1A422A0
        static MaintenanceRequest()
        {
            _parser = new MessageParser<MaintenanceRequest>(() => new MaintenanceRequest());
        }
    }
}
