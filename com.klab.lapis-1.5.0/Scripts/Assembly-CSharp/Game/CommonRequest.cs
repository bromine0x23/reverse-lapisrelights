// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  Game.CommonRequest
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
    public sealed class CommonRequest : IMessage<CommonRequest>, IMessage, IEquatable<CommonRequest>, IDeepCloneable<CommonRequest>
    {
        private static readonly MessageParser<CommonRequest> _parser;
        private UnknownFieldSet _unknownFields;
        public const int PayloadFieldNumber = 1;
        private ByteString payload_;
        public const int SignatureFieldNumber = 2;
        private string signature_;
        public const int PlayerIdFieldNumber = 3;
        private long playerId_;
        public const int PlatformFieldNumber = 4;
        private string platform_;
        public const int IdFieldNumber = 5;
        private string id_;
        public const int LangFieldNumber = 6;
        private string lang_;
        public const int TsFieldNumber = 7;
        private long ts_;
        public const int LuaHashFieldNumber = 8;
        private string luaHash_;
        public const int ResVersionFieldNumber = 9;
        private string resVersion_;
        public const int MainResVersionFieldNumber = 10;
        private string mainResVersion_;
        public static MessageParser<CommonRequest> Parser
        {
            // RVA: 0x1A3CE9C
            get
            {
                return _parser;
            }
        }
        public static MessageDescriptor Descriptor
        {
            // RVA: 0x1A3CF04
            get
            {
                return CommonReflection.Descriptor.MessageTypes[0];
            }
        }
        public ByteString Payload
        {
            // RVA: 0x1A3D244
            get
            {
                return payload_;
            }
            // RVA: 0x1A3D24C
            set
            {
                payload_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public string Signature
        {
            // RVA: 0x1A3D2BC
            get
            {
                return signature_;
            }
            // RVA: 0x1A3D2C4
            set
            {
                signature_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public long PlayerId
        {
            // RVA: 0x1A3D334
            get
            {
                return playerId_;
            }
            // RVA: 0x1A3D33C
            set
            {
                playerId_ = value;
            }
        }
        public string Platform
        {
            // RVA: 0x1A3D344
            get
            {
                return platform_;
            }
            // RVA: 0x1A3D34C
            set
            {
                platform_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public string Id
        {
            // RVA: 0x1A3D3BC
            get
            {
                return id_;
            }
            // RVA: 0x1A3D3C4
            set
            {
                id_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public string Lang
        {
            // RVA: 0x1A3D434
            get
            {
                return lang_;
            }
            // RVA: 0x1A3D43C
            set
            {
                lang_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public long Ts
        {
            // RVA: 0x1A3D4AC
            get
            {
                return ts_;
            }
            // RVA: 0x1A3D4B4
            set
            {
                ts_ = value;
            }
        }
        public string LuaHash
        {
            // RVA: 0x1A3D4BC
            get
            {
                return luaHash_;
            }
            // RVA: 0x1A3D4C4
            set
            {
                luaHash_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public string ResVersion
        {
            // RVA: 0x1A3D534
            get
            {
                return resVersion_;
            }
            // RVA: 0x1A3D53C
            set
            {
                resVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }
        public string MainResVersion
        {
            // RVA: 0x1A3D5AC
            get
            {
                return mainResVersion_;
            }
            // RVA: 0x1A3D5B4
            set
            {
                mainResVersion_ = ProtoPreconditions.CheckNotNull(value, "value");
            }
        }

        MessageDescriptor IMessage.Descriptor
        {
            // RVA: 0x1A3D020
            get { return Descriptor; }
        }

        // RVA: 0x1A3D07C
        [DebuggerNonUserCode]
        public CommonRequest()
        {
            payload_ = ByteString.Empty;
            signature_ = "";
            platform_ = "";
            id_ = "";
            lang_ = "";
            luaHash_ = "";
            resVersion_ = "";
            mainResVersion_ = "";
        }

        // RVA: 0x1A3D158
        [DebuggerNonUserCode]
        public CommonRequest(CommonRequest other)
        {
            payload_ = other.payload_;
            signature_ = other.signature_;
            playerId_ = other.playerId_;
            platform_ = other.platform_;
            id_ = other.id_;
            lang_ = other.lang_;
            ts_ = other.ts_;
            luaHash_ = other.luaHash_;
            resVersion_ = other.resVersion_;
            mainResVersion_ = other.mainResVersion_;
            _unknownFields = UnknownFieldSet.Clone(other._unknownFields);
        }

        // RVA: 0x1A3D1E4
        [DebuggerNonUserCode]
        public CommonRequest Clone()
        {
            return new CommonRequest(this);
        }

        // RVA: 0x1A3D624
        [DebuggerNonUserCode]
        public override bool Equals(object other)
        {
            return Equals(other as CommonRequest);
        }

        // RVA: 0x1A3D698
        [DebuggerNonUserCode]
        public bool Equals(CommonRequest other)
        {
            if (ReferenceEquals(other, null)) {
                return false;
            }
            if (ReferenceEquals(other, this)) {
                return true;
            }
            if (Payload != other.Payload) return false;
            if (Signature != other.Signature) return false;
            if (PlayerId != other.PlayerId) return false;
            if (Platform != other.Platform) return false;
            if (Id != other.Id) return false;
            if (Lang != other.Lang) return false;
            if (Ts != other.Ts) return false;
            if (LuaHash != other.LuaHash) return false;
            if (ResVersion != other.ResVersion) return false;
            if (MainResVersion != other.MainResVersion) return false;
            return Equals(_unknownFields, other._unknownFields);
        }

        // RVA: 0x1A3D800
        [DebuggerNonUserCode]
        public override int GetHashCode()
        {
            int hash = 1;
            if (Payload.Length != 0) hash ^= Payload.GetHashCode();
            if (Signature.Length != 0) hash ^= Signature.GetHashCode();
            if (PlayerId != 0) hash ^= PlayerId.GetHashCode();
            if (Platform.Length != 0) hash ^= Platform.GetHashCode();
            if (Id.Length != 0) hash ^= Id.GetHashCode();
            if (Lang.Length != 0) hash ^= Lang.GetHashCode();
            if (Ts != 0) hash ^= Ts.GetHashCode();
            if (LuaHash.Length != 0) hash ^= LuaHash.GetHashCode();
            if (ResVersion.Length != 0) hash ^= ResVersion.GetHashCode();
            if (MainResVersion.Length != 0) hash ^= MainResVersion.GetHashCode();
            if (_unknownFields != null) {
                hash ^= _unknownFields.GetHashCode();
            }
            return hash;
        }

        // RVA: 0x1A3D994
        [DebuggerNonUserCode]
        public override string ToString()
        {
            return JsonFormatter.ToDiagnosticString(this);
        }

        // RVA: 0x1A3D9FC
        [DebuggerNonUserCode]
        public void WriteTo(CodedOutputStream output)
        {
            if (Payload.Length != 0) {
                output.WriteRawTag(10);
                output.WriteBytes(Payload);
            }
            if (Signature.Length != 0) {
                output.WriteRawTag(18);
                output.WriteString(Signature);
            }
            if (PlayerId != 0) {
                output.WriteRawTag(24);
                output.WriteInt64(PlayerId);
            }
            if (Platform.Length != 0) {
                output.WriteRawTag(34);
                output.WriteString(Platform);
            }
            if (Id.Length != 0) {
                output.WriteRawTag(42);
                output.WriteString(Id);
            }
            if (Lang.Length != 0) {
                output.WriteRawTag(50);
                output.WriteString(Lang);
            }
            if (Ts != 0) {
                output.WriteRawTag(56);
                output.WriteInt64(Ts);
            }
            if (LuaHash.Length != 0) {
                output.WriteRawTag(66);
                output.WriteString(LuaHash);
            }
            if (ResVersion.Length != 0) {
                output.WriteRawTag(74);
                output.WriteString(ResVersion);
            }
            if (MainResVersion.Length != 0) {
                output.WriteRawTag(82);
                output.WriteString(MainResVersion);
            }
            if (_unknownFields != null) {
                _unknownFields.WriteTo(output);
            }
        }

        // RVA: 0x1A3DC38
        [DebuggerNonUserCode]
        public int CalculateSize()
        {
            int size = 0;
            if (Payload.Length != 0) {
                size += 1 + CodedOutputStream.ComputeBytesSize(Payload);
            }
            if (Signature.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(Signature);
            }
            if (PlayerId != 0) {
                size += 1 + CodedOutputStream.ComputeInt64Size(PlayerId);
            }
            if (Platform.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(Platform);
            }
            if (Id.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(Id);
            }
            if (Lang.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(Lang);
            }
            if (Ts != 0) {
                size += 1 + CodedOutputStream.ComputeInt64Size(Ts);
            }
            if (LuaHash.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(LuaHash);
            }
            if (ResVersion.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(ResVersion);
            }
            if (MainResVersion.Length != 0) {
                size += 1 + CodedOutputStream.ComputeStringSize(MainResVersion);
            }
            if (_unknownFields != null) {
                size += _unknownFields.CalculateSize();
            }
            return size;
        }

        // RVA: 0x1A3DF40
        [DebuggerNonUserCode]
        public void MergeFrom(CommonRequest other)
        {
            if (other == null) {
                return;
            }
            if (other.Payload.Length != 0) {
                Payload = other.Payload;
            }
            if (other.Signature.Length != 0) {
                Signature = other.Signature;
            }
            if (other.PlayerId != 0) {
                PlayerId = other.PlayerId;
            }
            if (other.Platform.Length != 0) {
                Platform = other.Platform;
            }
            if (other.Id.Length != 0) {
                Id = other.Id;
            }
            if (other.Lang.Length != 0) {
                Lang = other.Lang;
            }
            if (other.Ts != 0) {
                Ts = other.Ts;
            }
            if (other.LuaHash.Length != 0) {
                LuaHash = other.LuaHash;
            }
            if (other.ResVersion.Length != 0) {
                ResVersion = other.ResVersion;
            }
            if (other.MainResVersion.Length != 0) {
                MainResVersion = other.MainResVersion;
            }
            _unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
        }

        // RVA: 0x1A3E05C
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
                        Payload = input.ReadBytes();
                        break;
                    }
                    case 18: {
                        Signature = input.ReadString();
                        break;
                    }
                    case 24: {
                        PlayerId = input.ReadInt64();
                        break;
                    }
                    case 34: {
                        Platform = input.ReadString();
                        break;
                    }
                    case 42: {
                        Id = input.ReadString();
                        break;
                    }
                    case 50: {
                        Lang = input.ReadString();
                        break;
                    }
                    case 56: {
                        Ts = input.ReadInt64();
                        break;
                    }
                    case 66: {
                        LuaHash = input.ReadString();
                        break;
                    }
                    case 74: {
                        ResVersion = input.ReadString();
                        break;
                    }
                    case 82: {
                        MainResVersion = input.ReadString();
                        break;
                    }
                }
            }
        }

        // RVA: 0x1A3E21C
        static CommonRequest()
        {
            _parser = new MessageParser<CommonRequest>(() => new CommonRequest());
        }
    }
}
