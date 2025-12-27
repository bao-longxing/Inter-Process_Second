using System;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace Inter_Process_Second
{
    public class IPipes
    {
        NamedPipeServerStream pipeServer;
        StreamWriter streamWriter;
        public IPipes()
        {
            pipeServer = new NamedPipeServerStream("MyPipe", PipeDirection.Out);
            streamWriter = new StreamWriter(pipeServer);
            Listen();
        }
        // 监听管道消息的逻辑
        public void Listen()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        if (!pipeServer.IsConnected)
                        {
                            pipeServer.WaitForConnection(); // 阻塞，直到有消费者进来
                        }

                        //心跳
                        streamWriter.WriteLine(DateTime.Now.ToString());
                        streamWriter.Flush();

                        await Task.Delay(1000); // 避免忙等待
                    }
                    catch (Exception)
                    {
                        pipeServer.Disconnect();
                        Console.WriteLine("管道通信出现异常，重新等待连接...");
                        await Task.Delay(1000); // 避免忙等待
                    }
                }
            });
        }
        public void SendMessage()
        {
            try
            {
                if (pipeServer.IsConnected)
                {
                    streamWriter.WriteLine("你好，这是来自管道的消息！");
                    streamWriter.Flush();
                }
                else
                {
                    throw new IOException("管道未连接，无法发送消息。");
                }
            }
            catch (IOException)
            {
                Console.WriteLine("管道通信出现异常。");
            }
        }
    }
}
