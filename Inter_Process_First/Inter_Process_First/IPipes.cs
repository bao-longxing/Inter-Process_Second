using System;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace Inter_Process_First
{
    public class IPipes
    {
        NamedPipeClientStream pipeClient;
        StreamReader streamReader;
        public IPipes()
        {
            pipeClient = new NamedPipeClientStream(".", "MyPipe", PipeDirection.In);
            streamReader = new StreamReader(pipeClient);
        }
        public async Task ReadAsync()
        {
            Task task = Task.Run(() =>
            {
                if (!pipeClient.IsConnected)
                {
                    pipeClient.Connect();
                }
                string temp = streamReader.ReadLine();
                Console.WriteLine("收到消息: " + temp);
            });
            if (!task.Wait(TimeSpan.FromSeconds(5)))
            {
                throw new TimeoutException("读取超时");
            }
        }
    }
}
