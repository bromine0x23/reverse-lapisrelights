using System;
using Google.Protobuf.Reflection;

namespace Helloworld
{
    public static class HelloworldReflection
    {
        private static FileDescriptor descriptor;
        // RVA: 0x18089D4
        public static FileDescriptor Descriptor => descriptor;

        // RVA: 0x1808A3C
        static HelloworldReflection()
        {
            byte[] data = Convert.FromBase64String(string.Concat(
                "ChBoZWxsb3dvcmxkLnByb3RvEgpoZWxsb3dvcmxkIhwKDEhlbGxvUmVxdWVz",
                "dBIMCgRuYW1lGAEgASgJIh0KCkhlbGxvUmVwbHkSDwoHbWVzc2FnZRgBIAEo",
                "CTKoAQoHR3JlZXRlchJDCg1TYXlIZWxsb1VuYXJ5EhguaGVsbG93b3JsZC5I",
                "ZWxsb1JlcXVlc3QaFi5oZWxsb3dvcmxkLkhlbGxvUmVwbHkiABJYCh5TYXlI",
                "ZWxsb0JpZGlyZWN0aW9uYWxTdHJlYW1pbmcSGC5oZWxsb3dvcmxkLkhlbGxv",
                "UmVxdWVzdBoWLmhlbGxvd29ybGQuSGVsbG9SZXBseSIAKAEwAUI1CiBjb20u",
                "a2xhYmNoaW5hLmxhcGlzLmFybWVyaWEuZ3JwY0IPSGVsbG9Xb3JsZFByb3Rv",
                "UAFiBnByb3RvMw=="));
            descriptor = FileDescriptor.FromGeneratedCode(data, new FileDescriptor[0],
                new GeneratedClrTypeInfo(null, new[]
                {
                    new GeneratedClrTypeInfo(typeof(HelloRequest), HelloRequest.Parser, new[] { "Name" }, null, null, null),
                    new GeneratedClrTypeInfo(typeof(HelloReply), HelloReply.Parser, new[] { "Message" }, null, null, null)
                }));
        }
    }
}
