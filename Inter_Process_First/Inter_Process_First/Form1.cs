using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inter_Process_First
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Function.Initialize();
        }

        private void btn_SignalWait_Click(object sender, EventArgs e)
        {
            WaitSignal();
        }
        public async void WaitSignal()
        {
            Bitmap bit =  await Task.Run(() =>
            {
                Function.signal.semaphore.WaitOne();

                return  Function.sharedMemory.ReadData();
            });
            new Form() { BackgroundImage = bit }.Show();
        }

        private void button_MappingRead_Click(object sender, EventArgs e)
        {
            Function.memoryMapping.ReadData();
        }

        private void button_PipesRead_Click(object sender, EventArgs e)
        {
             Function.pipe.ReadAsync();
        }
    }
}
