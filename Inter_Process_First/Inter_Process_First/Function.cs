using System;

namespace Inter_Process_First
{
    public static class Function
    {
        /// <summary>
        /// 信号量
        /// 使用Release方法发送信号
        /// 使用WaitOne方法等待信号
        /// 仅需在两个程序中创建同名的信号量对象即可实现跨进程信号量通信
        /// </summary>
        public static ISignal signal = new ISignal();
        /// <summary>
        /// 非持久化内存映射
        /// 需要配合信号量使用
        /// 使用MemoryMappedFile.CreateOrOpen打开\创建同名的内存映射
        /// </summary>
        public static ISharedMemory sharedMemory = new ISharedMemory();
        /// <summary>
        /// 持久化内存映射
        /// 直接通过文件名创建内存映射文件
        /// 消费者直接通过映射名访问即可读取数据
        /// </summary>
        public static IMemoryMapping memoryMapping = new IMemoryMapping();
        /// <summary>
        /// 管道通信,一般为一对一，多对多需要自行管理管道名称
        /// </summary>
        public static IPipes pipe = new IPipes();
        /// <summary>
        /// MQTT,订阅、发布消息 Server仅做为中转站
        /// </summary>
        public static IMQTT Mqtt = new IMQTT();
        /// <summary>
        /// 使用EasyNetQ封装的RabbitMQ消息队列
        /// 代码仅作为服务端，客户端需要自行安装Erlang和RabbitMQ Server
        /// 使用管理员cmd先cd到RabbitMQ Server的sbin目录下
        /// 使用rabbitmq-plugins enable rabbitmq_management启动浏览器管理插件，默认地址为http://127.0.0.1:15672/
        /// 启动服务rabbitmq-service.bat start
        /// 停止服务rabbitmq-service.bat stop
        /// 查看状态rabbitmq-plugins.bat list       正常状态应当显示为： [E*] rabbitmq_management。那个 * 代表该插件当前正在运行并监听。
        /// </summary>
        public static IMessageQueues MessageQueues = new IMessageQueues();
        public static IgRPC IgRPC = new IgRPC();
        public static void Initialize()
        {
            Console.WriteLine("Function Initialize");
        }
    }
}
