namespace Mail
{
    partial class Mail
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtFrom = new TextBox();
            txtPassword = new TextBox();
            txtTo = new TextBox();
            txtSubject = new TextBox();
            txtFile = new TextBox();
            rtbContent = new RichTextBox();
            btnSend = new Button();
            btnFile = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 9);
            label1.Name = "label1";
            label1.Size = new Size(79, 20);
            label1.TabIndex = 0;
            label1.Text = "Email gửi: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 60);
            label2.Name = "label2";
            label2.Size = new Size(145, 20);
            label2.TabIndex = 1;
            label2.Text = "Mật khẩu ứng dụng: ";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 117);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 2;
            label3.Text = "Email nhận: ";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(29, 171);
            label4.Name = "label4";
            label4.Size = new Size(65, 20);
            label4.TabIndex = 3;
            label4.Text = "Tiêu đề: ";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 231);
            label5.Name = "label5";
            label5.Size = new Size(115, 20);
            label5.TabIndex = 4;
            label5.Text = "Nội dung email:";
            label5.Click += label5_Click;
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(189, 6);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(363, 27);
            txtFrom.TabIndex = 6;
            txtFrom.TextChanged += textBox1_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(189, 53);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(363, 27);
            txtPassword.TabIndex = 7;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(189, 110);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(363, 27);
            txtTo.TabIndex = 8;
            txtTo.TextChanged += textBox3_TextChanged;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(189, 168);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(363, 27);
            txtSubject.TabIndex = 9;
            // 
            // txtFile
            // 
            txtFile.Location = new Point(189, 475);
            txtFile.Name = "txtFile";
            txtFile.Size = new Size(363, 27);
            txtFile.TabIndex = 10;
            txtFile.TextChanged += textBox5_TextChanged;
            // 
            // rtbContent
            // 
            rtbContent.Location = new Point(29, 254);
            rtbContent.Name = "rtbContent";
            rtbContent.Size = new Size(819, 199);
            rtbContent.TabIndex = 11;
            rtbContent.Text = "";
            // 
            // btnSend
            // 
            btnSend.BackColor = SystemColors.ActiveCaption;
            btnSend.Location = new Point(754, 520);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 12;
            btnSend.Text = "Gửi";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // btnFile
            // 
            btnFile.BackColor = SystemColors.ActiveCaption;
            btnFile.Location = new Point(29, 473);
            btnFile.Name = "btnFile";
            btnFile.Size = new Size(145, 29);
            btnFile.TabIndex = 13;
            btnFile.Text = "Chọn tệp đính kèm:";
            btnFile.UseVisualStyleBackColor = false;
            btnFile.Click += btnFile_Click;
            // 
            // Mail
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(887, 570);
            Controls.Add(btnFile);
            Controls.Add(btnSend);
            Controls.Add(rtbContent);
            Controls.Add(txtFile);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Controls.Add(txtPassword);
            Controls.Add(txtFrom);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Mail";
            Text = "Mail";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtFrom;
        private TextBox txtPassword;
        private TextBox txtTo;
        private TextBox txtSubject;
        private TextBox txtFile;
        private RichTextBox rtbContent;
        private Button btnSend;
        private Button btnFile;
    }
}
