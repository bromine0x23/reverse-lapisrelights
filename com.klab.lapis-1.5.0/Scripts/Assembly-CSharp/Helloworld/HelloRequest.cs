using System;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Helloworld
{
    public sealed class HelloRequest : IMessage<HelloRequest>, IMessage, IEquatable<HelloRequest>, IDeepCloneable<HelloRequest>
    {
        private static readonly MessageParser<HelloRequest> _parser;
        private UnknownFieldSet _unknownFields;
        public const int NameFieldNumber = 1;
        private string name_ = "";

        // RVA: 0x1808160
        public static MessageParser<HelloRequest> Parser => _parser;
        // RVA: 0x18081C8
        public static MessageDescriptor Descriptor => HelloworldReflection.Descriptor.MessageTypes[0];
        // RVA: 0x18082E4
        MessageDescriptor IMessage.Descriptor => Descriptor;

        // RVA: 0x1808340
        public HelloRequest() { }

        // RVA: 0x1808398
        public HelloRequest(HelloRequest other) : this()
        {
            name_ = other.name_;
            _unknownFields = UnknownFieldSet.Clone(other._unknownFields);
        }

        // RVA: 0x18083DC
        public HelloRequest Clone() => new HelloRequest(this);

        public string Name
        {
            // RVA: 0x180843C
            get => name_;
            // RVA: 0x1808444
            set => name_ = ProtoPreconditions.CheckNotNull(value, "value");
        }

        // RVA: 0x18084B4
        public override bool Equals(object other) => Equals(other as HelloRequest);

        // RVA: 0x1808528
        public bool Equals(HelloRequest other)
        {
            if (other == null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Name == other.Name && object.Equals(_unknownFields, other._unknownFields);
        }

        // RVA: 0x180858C
        public override int GetHashCode()
        {
            int hash = 1;
            if (Name.Length != 0) hash ^= Name.GetHashCode();
            if (_unknownFields != null) hash ^= _unknownFields.GetHashCode();
            return hash;
        }

        // RVA: 0x18085F0
        public override string ToString() => JsonFormatter.ToDiagnosticString(this);

        // RVA: 0x1808658
        public void WriteTo(CodedOutputStream output)
        {
            if (Name.Length != 0)
            {
                output.WriteRawTag(10);
                output.WriteString(Name);
            }
            _unknownFields?.WriteTo(output);
        }

        // RVA: 0x18086CC
        public int CalculateSize()
        {
            int size = Name.Length == 0 ? 0 : 1 + CodedOutputStream.ComputeStringSize(Name);
            return size + (_unknownFields?.CalculateSize() ?? 0);
        }

        // RVA: 0x1808770
        public void MergeFrom(HelloRequest other)
        {
            if (other == null) return;
            if (other.Name.Length != 0) Name = other.Name;
            _unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
        }

        // RVA: 0x18087C4
        public void MergeFrom(CodedInputStream input)
        {
            uint tag;
            while ((tag = input.ReadTag()) != 0)
            {
                if (tag == 10) Name = input.ReadString();
                else _unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
            }
        }

        // RVA: 0x1808838
        static HelloRequest() => _parser = new MessageParser<HelloRequest>(() => new HelloRequest());
    }
}
