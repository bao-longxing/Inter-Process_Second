using Grpc.Core;
using GrpcDemo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inter_Process_Second
{
    public class IgRPC
    {
        // 1. 实现业务逻辑
        class GreeterImpl :  Greeter.GreeterBase
        {
            public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
            {
                Console.WriteLine($"[收到请求]: {request.Name}");
                return Task.FromResult(new HelloReply { Message = "你好, " + request.Name });
            }
        }

        public IgRPC()
        {
        // 启动服务器
        Server server = new Server
        {
            Services = { Greeter.BindService(new GreeterImpl()) },
            Ports = { new ServerPort("localhost", 50051, ServerCredentials.Insecure) }
        };
        server.Start();
        }
    }
}
