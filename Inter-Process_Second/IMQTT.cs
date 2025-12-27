using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Server;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Inter_Process_Second
{
    public class IMQTT
    {
        MqttServer mqttServer;
        IManagedMqttClient managedClient;
        public IMQTT()
        {
            Init();
            InitClient();
        }
        //初始化
        public async void Init()
        {
            var mqttFactory = new MqttFactory();

            // 1. 配置服务端选项（如监听端口）
            var mqttServerOptions = new MqttServerOptionsBuilder()
                .WithDefaultEndpoint()
                .WithDefaultEndpointPort(1883)
                .Build();

            // 2. 创建并启动服务端
            mqttServer = mqttFactory.CreateMqttServer(mqttServerOptions);
            await mqttServer.StartAsync();
        }
        /// <summary>
        /// Servers关闭
        /// </summary>
        public async void Close()
        {
            await mqttServer.StopAsync();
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
                .WithClientId("Managed_Client_02")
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
