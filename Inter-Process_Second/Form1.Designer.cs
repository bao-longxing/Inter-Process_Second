namespace Inter_Process_Second
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_SignalSend = new System.Windows.Forms.Button();
            this.button_MappingWrite = new System.Windows.Forms.Button();
            this.button_PipleWrite = new System.Windows.Forms.Button();
            this.button_WriteMqtt = new System.Windows.Forms.Button();
            this.button_WriteMQ = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_SignalSend
            // 
            this.btn_SignalSend.Location = new System.Drawing.Point(713, 12);
            this.btn_SignalSend.Name = "btn_SignalSend";
            this.btn_SignalSend.Size = new System.Drawing.Size(75, 23);
            this.btn_SignalSend.TabIndex = 0;
            this.btn_SignalSend.Text = "信号量发送";
            this.btn_SignalSend.UseVisualStyleBackColor = true;
            this.btn_SignalSend.Click += new System.EventHandler(this.btn_SignalSend_Click);
            // 
            // button_MappingWrite
            // 
            this.button_MappingWrite.Location = new System.Drawing.Point(662, 41);
            this.button_MappingWrite.Name = "button_MappingWrite";
            this.button_MappingWrite.Size = new System.Drawing.Size(126, 23);
            this.button_MappingWrite.TabIndex = 1;
            this.button_MappingWrite.Text = "写入持久化映射数据";
            this.button_MappingWrite.UseVisualStyleBackColor = true;
            this.button_MappingWrite.Click += new System.EventHandler(this.button_MappingWrite_Click);
            // 
            // button_PipleWrite
            // 
            this.button_PipleWrite.Location = new System.Drawing.Point(703, 70);
            this.button_PipleWrite.Name = "button_PipleWrite";
            this.button_PipleWrite.Size = new System.Drawing.Size(85, 23);
            this.button_PipleWrite.TabIndex = 2;
            this.button_PipleWrite.Text = "写入管道数据";
            this.button_PipleWrite.UseVisualStyleBackColor = true;
            this.button_PipleWrite.Click += new System.EventHandler(this.button_PipleWrite_Click);
            // 
            // button_WriteMqtt
            // 
            this.button_WriteMqtt.Location = new System.Drawing.Point(703, 99);
            this.button_WriteMqtt.Name = "button_WriteMqtt";
            this.button_WriteMqtt.Size = new System.Drawing.Size(85, 23);
            this.button_WriteMqtt.TabIndex = 3;
            this.button_WriteMqtt.Text = "写入MQTT消息";
            this.button_WriteMqtt.UseVisualStyleBackColor = true;
            this.button_WriteMqtt.Click += new System.EventHandler(this.button_WriteMqtt_Click);
            // 
            // button_WriteMQ
            // 
            this.button_WriteMQ.Location = new System.Drawing.Point(677, 128);
            this.button_WriteMQ.Name = "button_WriteMQ";
            this.button_WriteMQ.Size = new System.Drawing.Size(111, 23);
            this.button_WriteMQ.TabIndex = 4;
            this.button_WriteMQ.Text = "写入RabbitMQ消息";
            this.button_WriteMQ.UseVisualStyleBackColor = true;
            this.button_WriteMQ.Click += new System.EventHandler(this.button_WriteMQ_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_WriteMQ);
            this.Controls.Add(this.button_WriteMqtt);
            this.Controls.Add(this.button_PipleWrite);
            this.Controls.Add(this.button_MappingWrite);
            this.Controls.Add(this.btn_SignalSend);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_SignalSend;
        private System.Windows.Forms.Button button_MappingWrite;
        private System.Windows.Forms.Button button_PipleWrite;
        private System.Windows.Forms.Button button_WriteMqtt;
        private System.Windows.Forms.Button button_WriteMQ;
    }
}

