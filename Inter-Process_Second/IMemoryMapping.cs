using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Text;

namespace Inter_Process_Second
{
    public class IMemoryMapping
    {
        MemoryMappedFile MemoryMappedFile;
        public IMemoryMapping()
        {
            //指定路径和文件大小
            string filePath = @"D:\SelectW\Share.txt";

            //显式控制共享模式，防止“文件被占用”报错
            var fs = new FileStream(filePath, FileMode.OpenOrCreate,
                                        FileAccess.ReadWrite, FileShare.ReadWrite);

            MemoryMappedFile = MemoryMappedFile.CreateFromFile(fs, "MyGlobalMap", 1024 * 1024,
                                                  MemoryMappedFileAccess.ReadWrite,
                                                  HandleInheritability.None, false);
        }
        public void WriteData()
        {
            // 创建存取器（Accessor）
            using (var accessor = MemoryMappedFile.CreateViewAccessor())
            {
                string message = "Hello from Writer! " + DateTime.Now.ToString();
                byte[] buffer = Encoding.UTF8.GetBytes(message);

                // 在内存映射文件的开头写入字节数组
                accessor.WriteArray(0, buffer, 0, buffer.Length);

                Console.WriteLine("数据已写入映射文件。按回车键退出...");
                Console.ReadLine();
            }
        }
    }
}
