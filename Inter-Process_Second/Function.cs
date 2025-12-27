using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inter_Process_Second
{
    internal class Function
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
        /// <summary>
        /// 使用gRPC进行进程间通信
        /// 步骤如下
        /// 1. 定义.proto文件，描述服务和消息：新建项目，安装Nuget包Grpc.Core、Google.Protobuf、Grpc.Tools。在项目中添加.proto文件，定义服务和消息格式。
        /// 右键该文件，选择“属性”，将“生成操作”设置为“Protobuf”。之后在obj目录中会生成相应的C#代码（）。
        /// 该文件分为两个一个是helloworld.cs：包含 HelloRequest 和 HelloReply 这两个类的定义。另一个helloworldGrpc.cs：包含 Greeter 服务接口、服务端基类以及客户端调用类。
        /// 2.在服务端实现服务逻辑：创建一个类继承自 Greeter.GreeterBase，并重写 SayHello 方法以实现具体的业务逻辑。
        /// 3.在服务端启动 gRPC 服务器：创建一个 Server 实例，绑定服务实现，并指定监听的地址和端口，然后调用 Start 方法启动服务器。
        /// 4.在客户端调用服务：创建一个 Channel 连接到服务器，使用 Greeter.GreeterClient 类调用 SayHello 方法，并处理响应。
        /// </summary>
        public static IgRPC IgRPC = new IgRPC();
        public static void Initialize()
        {
            Console.WriteLine("Function Initialize");
        }
    }
}
