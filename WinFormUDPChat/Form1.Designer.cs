namespace WinFormUDPChat
{
    partial class Form1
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
            txtUsername = new TextBox();
            rtbChat = new RichTextBox();
            label1 = new Label();
            rbBlue = new RadioButton();
            txtMsg = new TextBox();
            rbRed = new RadioButton();
            rbYellow = new RadioButton();
            groupBox1 = new GroupBox();
            btnSend = new Button();
            txtIP = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtRemPort = new TextBox();
            label4 = new Label();
            txtLocPort = new TextBox();
            btnConnect = new Button();
            lbChats = new ListBox();
            btnEnterLP = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(465, 253);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(245, 23);
            txtUsername.TabIndex = 0;
            // 
            // rtbChat
            // 
            rtbChat.Location = new Point(103, 12);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new Size(274, 395);
            rtbChat.TabIndex = 1;
            rtbChat.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(396, 256);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 3;
            label1.Text = "Username:";
            // 
            // rbBlue
            // 
            rbBlue.AutoSize = true;
            rbBlue.Checked = true;
            rbBlue.Location = new Point(6, 20);
            rbBlue.Name = "rbBlue";
            rbBlue.Size = new Size(48, 19);
            rbBlue.TabIndex = 4;
            rbBlue.TabStop = true;
            rbBlue.Text = "Blue";
            rbBlue.UseVisualStyleBackColor = true;
            rbBlue.CheckedChanged += rbBlue_CheckedChanged;
            // 
            // txtMsg
            // 
            txtMsg.BackColor = Color.FromArgb(224, 224, 224);
            txtMsg.Location = new Point(103, 413);
            txtMsg.Name = "txtMsg";
            txtMsg.PlaceholderText = "Message";
            txtMsg.Size = new Size(274, 23);
            txtMsg.TabIndex = 5;
            // 
            // rbRed
            // 
            rbRed.AutoSize = true;
            rbRed.Location = new Point(6, 45);
            rbRed.Name = "rbRed";
            rbRed.Size = new Size(45, 19);
            rbRed.TabIndex = 5;
            rbRed.TabStop = true;
            rbRed.Text = "Red";
            rbRed.UseVisualStyleBackColor = true;
            rbRed.CheckedChanged += rbRed_CheckedChanged;
            // 
            // rbYellow
            // 
            rbYellow.AutoSize = true;
            rbYellow.Location = new Point(6, 70);
            rbYellow.Name = "rbYellow";
            rbYellow.Size = new Size(59, 19);
            rbYellow.TabIndex = 6;
            rbYellow.TabStop = true;
            rbYellow.Text = "Yellow";
            rbYellow.UseVisualStyleBackColor = true;
            rbYellow.CheckedChanged += rbYellow_CheckedChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbYellow);
            groupBox1.Controls.Add(rbBlue);
            groupBox1.Controls.Add(rbRed);
            groupBox1.Location = new Point(396, 282);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(116, 100);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Color:";
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(255, 255, 192);
            btnSend.Location = new Point(394, 387);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(313, 49);
            btnSend.TabIndex = 9;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // txtIP
            // 
            txtIP.Location = new Point(433, 107);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(240, 23);
            txtIP.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(434, 89);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 11;
            label2.Text = "Remote IP:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(515, 138);
            label3.Name = "label3";
            label3.Size = new Size(76, 15);
            label3.TabIndex = 13;
            label3.Text = "Remote Port:";
            // 
            // txtRemPort
            // 
            txtRemPort.Location = new Point(597, 135);
            txtRemPort.Name = "txtRemPort";
            txtRemPort.Size = new Size(76, 23);
            txtRemPort.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(565, 6);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 15;
            label4.Text = "Local Port:";
            // 
            // txtLocPort
            // 
            txtLocPort.Location = new Point(634, 3);
            txtLocPort.Name = "txtLocPort";
            txtLocPort.PlaceholderText = "Local port";
            txtLocPort.Size = new Size(76, 23);
            txtLocPort.TabIndex = 16;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.FromArgb(128, 255, 128);
            btnConnect.Location = new Point(422, 164);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(265, 36);
            btnConnect.TabIndex = 17;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // lbChats
            // 
            lbChats.BackColor = Color.Silver;
            lbChats.FormattingEnabled = true;
            lbChats.Location = new Point(12, 12);
            lbChats.Name = "lbChats";
            lbChats.Size = new Size(85, 424);
            lbChats.TabIndex = 18;
            lbChats.SelectedIndexChanged += lbChats_SelectedIndexChanged;
            // 
            // btnEnterLP
            // 
            btnEnterLP.BackColor = Color.FromArgb(192, 255, 192);
            btnEnterLP.Location = new Point(634, 28);
            btnEnterLP.Name = "btnEnterLP";
            btnEnterLP.Size = new Size(75, 23);
            btnEnterLP.TabIndex = 19;
            btnEnterLP.Text = "Enter";
            btnEnterLP.UseVisualStyleBackColor = false;
            btnEnterLP.Click += btnEnterLP_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(719, 450);
            Controls.Add(btnEnterLP);
            Controls.Add(lbChats);
            Controls.Add(btnConnect);
            Controls.Add(txtLocPort);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtRemPort);
            Controls.Add(label2);
            Controls.Add(txtIP);
            Controls.Add(btnSend);
            Controls.Add(groupBox1);
            Controls.Add(txtMsg);
            Controls.Add(label1);
            Controls.Add(rtbChat);
            Controls.Add(txtUsername);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private RichTextBox rtbChat;
        private Label label1;
        private RadioButton rbBlue;
        private TextBox txtMsg;
        private RadioButton rbYellow;
        private RadioButton rbRed;
        private GroupBox groupBox1;
        private Button btnSend;
        private TextBox txtIP;
        private Label label2;
        private Label label3;
        private TextBox txtRemPort;
        private Label label4;
        private TextBox txtLocPort;
        private Button btnConnect;
        private ListBox lbChats;
        private Button btnEnterLP;
    }
}
