using EasyNetQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inter_Process_Second
{
    public class IMessageQueues
    {
        IBus bus;
        public IMessageQueues()
        {
            bus = RabbitHutch.CreateBus("host=localhost:5672");

            // 监听连接成功
            bus.Advanced.Connected += (sender, args) => {
                Console.WriteLine("成功连接到 RabbitMQ！端口: " + args.Hostname);
            };

            // 监听连接成功
            bus.Advanced.Disconnected += (sender, args) => {
                Console.WriteLine("成功连接到 RabbitMQ！端口: " + args.Hostname);
            };

        }
        public void SendMessage<T>(T message)
        {
            bus.PubSub.Publish<T>(message);
        }
    }
}
