namespace Inter_Process_First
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
            this.btn_SignalWait = new System.Windows.Forms.Button();
            this.button_MappingRead = new System.Windows.Forms.Button();
            this.button_PipesRead = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_SignalWait
            // 
            this.btn_SignalWait.Location = new System.Drawing.Point(713, 12);
            this.btn_SignalWait.Name = "btn_SignalWait";
            this.btn_SignalWait.Size = new System.Drawing.Size(75, 23);
            this.btn_SignalWait.TabIndex = 0;
            this.btn_SignalWait.Text = "等待信号量";
            this.btn_SignalWait.UseVisualStyleBackColor = true;
            this.btn_SignalWait.Click += new System.EventHandler(this.btn_SignalWait_Click);
            // 
            // button_MappingRead
            // 
            this.button_MappingRead.Location = new System.Drawing.Point(662, 41);
            this.button_MappingRead.Name = "button_MappingRead";
            this.button_MappingRead.Size = new System.Drawing.Size(126, 23);
            this.button_MappingRead.TabIndex = 1;
            this.button_MappingRead.Text = "读取持久化映射数据";
            this.button_MappingRead.UseVisualStyleBackColor = true;
            this.button_MappingRead.Click += new System.EventHandler(this.button_MappingRead_Click);
            // 
            // button_PipesRead
            // 
            this.button_PipesRead.Location = new System.Drawing.Point(700, 70);
            this.button_PipesRead.Name = "button_PipesRead";
            this.button_PipesRead.Size = new System.Drawing.Size(88, 23);
            this.button_PipesRead.TabIndex = 2;
            this.button_PipesRead.Text = "读取管道数据";
            this.button_PipesRead.UseVisualStyleBackColor = true;
            this.button_PipesRead.Click += new System.EventHandler(this.button_PipesRead_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_PipesRead);
            this.Controls.Add(this.button_MappingRead);
            this.Controls.Add(this.btn_SignalWait);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_SignalWait;
        private System.Windows.Forms.Button button_MappingRead;
        private System.Windows.Forms.Button button_PipesRead;
    }
}

