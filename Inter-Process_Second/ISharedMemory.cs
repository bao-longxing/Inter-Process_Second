using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inter_Process_Second
{
    internal class ISharedMemory
    {
        public const string MEMORY_NAME = "MySharedMemory";
        public const int MEMORY_SIZE = 1024*1024*4;
        public MemoryMappedFile MemoryMappedFile;
        public ISharedMemory()
        {
            MemoryMappedFile = MemoryMappedFile.CreateOrOpen(MEMORY_NAME, MEMORY_SIZE);
        }
        public void SendData() 
        {
            using (var accessor = MemoryMappedFile.CreateViewAccessor(0, MEMORY_SIZE))
            {
                Bitmap bitmap = new Bitmap(1024,1024);
                // 使用 Graphics 对象进行涂色
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.Gray);
                }
                unsafe
                {
                    byte* mmfPtr = null;
                    accessor.SafeMemoryMappedViewHandle.AcquirePointer(ref mmfPtr);
                    BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
                    Buffer.MemoryCopy((void*)bitmapData.Scan0, (void*)mmfPtr, MEMORY_SIZE, bitmapData.Stride * bitmap.Height);
                    bitmap.UnlockBits(bitmapData);
                    accessor.SafeMemoryMappedViewHandle.ReleasePointer();
                }
            }
        }
    }
}
