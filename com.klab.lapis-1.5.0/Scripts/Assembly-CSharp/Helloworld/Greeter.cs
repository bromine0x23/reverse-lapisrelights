using System;
using System.Threading;
using System.Threading.Tasks;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using Grpc.Core;

namespace Helloworld
{
    public static class Greeter
    {
        private static readonly string __ServiceName;
        private static readonly Marshaller<HelloRequest> __Marshaller_helloworld_HelloRequest;
        private static readonly Marshaller<HelloReply> __Marshaller_helloworld_HelloReply;
        private static readonly Method<HelloRequest, HelloReply> __Method_SayHelloUnary;
        private static readonly Method<HelloRequest, HelloReply> __Method_SayHelloBidirectionalStreaming;

        // RVA: 0x1806DD4
        static Greeter()
        {
            __ServiceName = "helloworld.Greeter";
            // RVA: 0x1807174 / 0x1807180
            __Marshaller_helloworld_HelloRequest = Marshallers.Create<HelloRequest>(
                arg => arg.ToByteArray(), HelloRequest.Parser.ParseFrom);
            __Marshaller_helloworld_HelloReply = Marshallers.Create<HelloReply>(
                arg => arg.ToByteArray(), HelloReply.Parser.ParseFrom);
            __Method_SayHelloUnary = new Method<HelloRequest, HelloReply>(
                MethodType.Unary, __ServiceName, "SayHelloUnary",
                __Marshaller_helloworld_HelloRequest, __Marshaller_helloworld_HelloReply);
            __Method_SayHelloBidirectionalStreaming = new Method<HelloRequest, HelloReply>(
                MethodType.DuplexStreaming, __ServiceName, "SayHelloBidirectionalStreaming",
                __Marshaller_helloworld_HelloRequest, __Marshaller_helloworld_HelloReply);
        }

        // RVA: 0x1806A04
        public static ServiceDescriptor Descriptor => HelloworldReflection.Descriptor.Services[0];

        // RVA: 0x1806B20
        public static ServerServiceDefinition BindService(GreeterBase serviceImpl)
            => ServerServiceDefinition.CreateBuilder()
                .AddMethod(__Method_SayHelloUnary, serviceImpl.SayHelloUnary)
                .AddMethod(__Method_SayHelloBidirectionalStreaming, serviceImpl.SayHelloBidirectionalStreaming)
                .Build();

        // RVA: 0x1806C70
        public static void BindService(ServiceBinderBase serviceBinder, GreeterBase serviceImpl)
        {
            serviceBinder.AddMethod(__Method_SayHelloUnary, serviceImpl.SayHelloUnary);
            serviceBinder.AddMethod(__Method_SayHelloBidirectionalStreaming, serviceImpl.SayHelloBidirectionalStreaming);
        }

        public abstract class GreeterBase
        {
            // RVA: 0x180718C
            public virtual Task<HelloReply> SayHelloUnary(HelloRequest request, ServerCallContext context)
                => throw new RpcException(new Status(StatusCode.Unimplemented, ""));

            // RVA: 0x1807214
            public virtual Task SayHelloBidirectionalStreaming(IAsyncStreamReader<HelloRequest> requestStream,
                IServerStreamWriter<HelloReply> responseStream, ServerCallContext context)
                => throw new RpcException(new Status(StatusCode.Unimplemented, ""));

            // RVA: 0x180729C
            protected GreeterBase() { }
        }

        public class GreeterClient : ClientBase<GreeterClient>
        {
            // RVA: 0x18072A4
            public GreeterClient(Channel channel) : base(channel) { }
            // RVA: 0x1807304
            public GreeterClient(CallInvoker callInvoker) : base(callInvoker) { }
            // RVA: 0x1807364
            protected GreeterClient() : base() { }
            // RVA: 0x18073B4
            protected GreeterClient(ClientBaseConfiguration configuration) : base(configuration) { }

            // RVA: 0x1807414
            public virtual HelloReply SayHelloUnary(HelloRequest request, Metadata headers = null,
                DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
                => SayHelloUnary(request, new CallOptions(headers, deadline, cancellationToken));

            // RVA: 0x18074AC
            public virtual HelloReply SayHelloUnary(HelloRequest request, CallOptions options)
                => CallInvoker.BlockingUnaryCall(__Method_SayHelloUnary, null, options, request);

            // RVA: 0x180759C
            public virtual AsyncUnaryCall<HelloReply> SayHelloUnaryAsync(HelloRequest request, Metadata headers = null,
                DateTime? deadline = null, CancellationToken cancellationToken = default(CancellationToken))
                => SayHelloUnaryAsync(request, new CallOptions(headers, deadline, cancellationToken));

            // RVA: 0x1807634
            public virtual AsyncUnaryCall<HelloReply> SayHelloUnaryAsync(HelloRequest request, CallOptions options)
                => CallInvoker.AsyncUnaryCall(__Method_SayHelloUnary, null, options, request);

            // RVA: 0x1807724
            public virtual AsyncDuplexStreamingCall<HelloRequest, HelloReply> SayHelloBidirectionalStreaming(
                Metadata headers = null, DateTime? deadline = null,
                CancellationToken cancellationToken = default(CancellationToken))
                => SayHelloBidirectionalStreaming(new CallOptions(headers, deadline, cancellationToken));

            // RVA: 0x18077A4
            public virtual AsyncDuplexStreamingCall<HelloRequest, HelloReply> SayHelloBidirectionalStreaming(CallOptions options)
                => CallInvoker.AsyncDuplexStreamingCall(__Method_SayHelloBidirectionalStreaming, null, options);

            // RVA: 0x180788C
            protected override GreeterClient NewInstance(ClientBaseConfiguration configuration)
                => new GreeterClient(configuration);
        }
    }
}
