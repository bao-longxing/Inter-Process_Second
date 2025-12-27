using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inter_Process_Second
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Function.Initialize();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btn_SignalSend_Click(object sender, EventArgs e)
        {
            Function.sharedMemory.SendData();

            Function.signal.semaphore.Release();
        }

        private void button_MappingWrite_Click(object sender, EventArgs e)
        {
            Function.memoryMapping.WriteData();
        }

        private void button_PipleWrite_Click(object sender, EventArgs e)
        {
            Function.pipe.SendMessage();
        }

        private void button_WriteMqtt_Click(object sender, EventArgs e)
        {
            Function.Mqtt.Publish("TestTopic", "Hello from First Process");
        }

        private void button_WriteMQ_Click(object sender, EventArgs e)
        {
            Function.MessageQueues.SendMessage("Hello from First Process");
        }
    }
}
