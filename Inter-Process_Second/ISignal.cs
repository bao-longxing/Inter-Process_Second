using System;
using System.Threading;

namespace Inter_Process_Second
{
    public class ISignal
    {
        //跨进程信号量
        public Semaphore semaphore;
        public ISignal()
        {
            semaphore = new Semaphore(0, 10, "MyDataSemaphore");
            Console.WriteLine("Semaphore created.");
        }
    }
}
