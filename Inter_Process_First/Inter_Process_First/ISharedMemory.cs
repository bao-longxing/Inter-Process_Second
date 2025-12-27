using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inter_Process_First
{
    public class ISharedMemory
    {
        public const string MEMORY_NAME = "MySharedMemory";
        public const int MEMORY_SIZE = 1024*1024*4;
        public MemoryMappedFile MemoryMappedFile;
        public ISharedMemory()
        {
            MemoryMappedFile = MemoryMappedFile.CreateOrOpen(MEMORY_NAME, MEMORY_SIZE);
        }
        Bitmap Bitmap;
        Form Form;
        public Bitmap ReadData()
        {
            using (var accessor = MemoryMappedFile.CreateViewAccessor(0,0,MemoryMappedFileAccess.Read))
            {
                unsafe
                {
                    byte* ptr = null;
                    accessor.SafeMemoryMappedViewHandle.AcquirePointer(ref ptr);
                    try
                    {
                        // 3. 将这块共享内存直接包装成 Bitmap
                        // 注意：此时没有发生像素拷贝，Bitmap 直接指向共享内存地址
                        using (Bitmap bmp = new Bitmap(1024, 1024, 1024*4,
                                                       PixelFormat.Format32bppPArgb, (IntPtr)ptr))
                        {
                            return Bitmap = new Bitmap(bmp);
                        }
                    }
                    finally
                    {
                        accessor.SafeMemoryMappedViewHandle.ReleasePointer();
                    }
                }
            }
        }
    }
}
