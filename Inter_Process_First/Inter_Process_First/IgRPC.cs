using Grpc.Core;
using GrpcDemo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inter_Process_First
{
    public class IgRPC
    {
        public IgRPC()
        {
            Channel channel = new Channel("127.0.0.1:50051", ChannelCredentials.Insecure);
            var client = new Greeter.GreeterClient(channel);
            HelloReply reply = client.SayHello(new HelloRequest { Name = "Client" });
            Console.WriteLine("gRPC Client received: " + reply.Message);
        }
    }
}
