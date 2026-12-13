using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Helloworld
{
    public sealed class HelloReply : IMessage<HelloReply>, IMessage, IEquatable<HelloReply>, IDeepCloneable<HelloReply>
    {
        private static readonly MessageParser<HelloReply> _parser;
        private UnknownFieldSet _unknownFields;
        public const int MessageFieldNumber = 1;
        private string message_ = "";

        // RVA: 0x18078EC
        public static MessageParser<HelloReply> Parser => _parser;
        // RVA: 0x1807954
        public static MessageDescriptor Descriptor => HelloworldReflection.Descriptor.MessageTypes[1];
        // RVA: 0x1807A70
        MessageDescriptor IMessage.Descriptor => Descriptor;

        // RVA: 0x1807ACC
        public HelloReply() { }

        // RVA: 0x1807B24
        public HelloReply(HelloReply other) : this()
        {
            message_ = other.message_;
            _unknownFields = UnknownFieldSet.Clone(other._unknownFields);
        }

        // RVA: 0x1807B68
        public HelloReply Clone() => new HelloReply(this);

        public string Message
        {
            // RVA: 0x1807BC8
            get => message_;
            // RVA: 0x1807BD0
            set => message_ = ProtoPreconditions.CheckNotNull(value, "value");
        }

        // RVA: 0x1807C40
        public override bool Equals(object other) => Equals(other as HelloReply);

        // RVA: 0x1807CB4
        public bool Equals(HelloReply other)
        {
            if (other == null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Message == other.Message && object.Equals(_unknownFields, other._unknownFields);
        }

        // RVA: 0x1807D18
        public override int GetHashCode()
        {
            int hash = 1;
            if (Message.Length != 0) hash ^= Message.GetHashCode();
            if (_unknownFields != null) hash ^= _unknownFields.GetHashCode();
            return hash;
        }

        // RVA: 0x1807D7C
        public override string ToString() => JsonFormatter.ToDiagnosticString(this);

        // RVA: 0x1807DE4
        public void WriteTo(CodedOutputStream output)
        {
            if (Message.Length != 0)
            {
                output.WriteRawTag(10);
                output.WriteString(Message);
            }
            _unknownFields?.WriteTo(output);
        }

        // RVA: 0x1807E58
        public int CalculateSize()
        {
            int size = Message.Length == 0 ? 0 : 1 + CodedOutputStream.ComputeStringSize(Message);
            return size + (_unknownFields?.CalculateSize() ?? 0);
        }

        // RVA: 0x1807EFC
        public void MergeFrom(HelloReply other)
        {
            if (other == null) return;
            if (other.Message.Length != 0) Message = other.Message;
            _unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
        }

        // RVA: 0x1807F50
        public void MergeFrom(CodedInputStream input)
        {
            uint tag;
            while ((tag = input.ReadTag()) != 0)
            {
                if (tag == 10) Message = input.ReadString();
                else _unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
            }
        }

        // RVA: 0x1807FC4
        static HelloReply() => _parser = new MessageParser<HelloReply>(() => new HelloReply());
    }
}
