using System.IO;
using System.IO.MemoryMappedFiles;
using System.Text;
using System.Windows.Forms;

namespace Inter_Process_First
{
    public class IMemoryMapping
    {
        public IMemoryMapping()
        {

        }
        MemoryMappedFile memoryMappedFile;
        public void ReadData()
        {
            string filePath = @"D:\SelectW\Share.txt";

            // 1. 显式控制共享模式，防止“文件被占用”报错
            var fs = new FileStream(filePath, FileMode.OpenOrCreate,
                                        FileAccess.ReadWrite, FileShare.ReadWrite);

            memoryMappedFile = MemoryMappedFile.OpenExisting("MyGlobalMap");

            // 2. 创建视图流
            using (var accessor = memoryMappedFile.CreateViewAccessor())
            {
                byte[] buffer = new byte[1024];

                // 3. 读取数据
                accessor.ReadArray(0, buffer, 0, buffer.Length);

                string message = Encoding.UTF8.GetString(buffer).TrimEnd('\0');

                MessageBox.Show(message, "从持久化内存映射文件读取的数据");
            }
        }
    }
}
