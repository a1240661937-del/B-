
namespace B站委托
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
            this.lable1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.listBox_ReciveMessage = new System.Windows.Forms.ListBox();
            this.listBox_SendMessage = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lable1
            // 
            this.lable1.AutoSize = true;
            this.lable1.Location = new System.Drawing.Point(24, 13);
            this.lable1.Name = "lable1";
            this.lable1.Size = new System.Drawing.Size(98, 18);
            this.lable1.TabIndex = 0;
            this.lable1.Text = "收到的消息";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 315);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 18);
            this.label2.TabIndex = 0;
            this.label2.Text = "广播消息";
            // 
            // listBox_ReciveMessage
            // 
            this.listBox_ReciveMessage.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.listBox_ReciveMessage.FormattingEnabled = true;
            this.listBox_ReciveMessage.ItemHeight = 18;
            this.listBox_ReciveMessage.Location = new System.Drawing.Point(27, 45);
            this.listBox_ReciveMessage.Name = "listBox_ReciveMessage";
            this.listBox_ReciveMessage.Size = new System.Drawing.Size(436, 148);
            this.listBox_ReciveMessage.TabIndex = 2;
            // 
            // listBox_SendMessage
            // 
            this.listBox_SendMessage.BackColor = System.Drawing.SystemColors.Window;
            this.listBox_SendMessage.FormattingEnabled = true;
            this.listBox_SendMessage.ItemHeight = 18;
            this.listBox_SendMessage.Location = new System.Drawing.Point(198, 303);
            this.listBox_SendMessage.Name = "listBox_SendMessage";
            this.listBox_SendMessage.Size = new System.Drawing.Size(436, 76);
            this.listBox_SendMessage.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.listBox_SendMessage);
            this.Controls.Add(this.listBox_ReciveMessage);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lable1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lable1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBox_ReciveMessage;
        private System.Windows.Forms.ListBox listBox_SendMessage;
    }
}

