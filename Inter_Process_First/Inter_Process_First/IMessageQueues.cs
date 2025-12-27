using EasyNetQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inter_Process_First
{
    public class IMessageQueues
    {
        IBus bus;

        public IMessageQueues()
        {
            bus = RabbitHutch.CreateBus("host=localhost:5672;username=guest;password=guest");

            // 监听连接成功
            bus.Advanced.Connected += (sender, args) => {
                Console.WriteLine("成功连接到 RabbitMQ！端口: " + args.Hostname);
            };
            // 订阅消息
            Subscribe();
        }
        public void Subscribe()
        {
            bus.PubSub.SubscribeAsync<string>("my_subscription_id", message =>
            {
                MessageBox.Show("MQ Received message: " + message);
            });
        }
    }
}
