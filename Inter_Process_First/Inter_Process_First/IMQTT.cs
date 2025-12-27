using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Server;
using System;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inter_Process_First
{
    public class IMQTT
    {
        MqttServer mqttServer;
        IManagedMqttClient managedClient;
        public IMQTT()
        {
            InitClient();
            Subscribe("TestTopic");
        }

        #region Client
        //初始化客户端
        public async void InitClient()
        {
            var mqttFactory = new MqttFactory();
            managedClient = mqttFactory.CreateManagedMqttClient();

            // 基础连接配置
            var clientOptions = new MqttClientOptionsBuilder()
                .WithTcpServer("127.0.0.1", 1883)
                .WithClientId("Managed_Client_01")
                .Build();

            // 托管配置：包含重连策略
            var managedOptions = new ManagedMqttClientOptionsBuilder()
                .WithAutoReconnectDelay(TimeSpan.FromSeconds(5)) // 断线5秒后自动重连
                .WithClientOptions(clientOptions)
                .Build();


            managedClient.ConnectedAsync += e =>
            {
                Console.WriteLine("接上服务器了！");
                return Task.CompletedTask;
            };


            // 启动客户端
            await managedClient.StartAsync(managedOptions);
        }
        //订阅
        public async void Subscribe(string topic)
        {
            if (managedClient != null)
            {
                await managedClient.SubscribeAsync(topic, MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce);
                managedClient.ApplicationMessageReceivedAsync += e =>
                {
                    MessageBox.Show($"收到消息：Topic={e.ApplicationMessage.Topic}, Payload={System.Text.Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.Array)}");
                    return Task.CompletedTask;
                };
            }
        }
        //发布
        public async void Publish(string topic, string payload)
        {
            if (managedClient != null)
            {
                await managedClient.EnqueueAsync(topic, payload);
            }
        }
        //关闭
        public async void DisconnectClient()
        {
            if (managedClient != null)
            {
                await managedClient.StopAsync();
            }
        }
        #endregion

    }
}
