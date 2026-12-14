namespace RadminExpress
{
    partial class PcForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox_name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ICONView = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_ip = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_classid = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_title = new System.Windows.Forms.TextBox();
            this.btn_OK = new System.Windows.Forms.Button();
            this.btn_CANCEL = new System.Windows.Forms.Button();
            this.textBox_pass = new System.Windows.Forms.TextBox();
            this.textBox_user = new System.Windows.Forms.TextBox();
            this.textBox_port = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBox_name
            // 
            this.textBox_name.Location = new System.Drawing.Point(270, 10);
            this.textBox_name.Name = "textBox_name";
            this.textBox_name.Size = new System.Drawing.Size(99, 21);
            this.textBox_name.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(223, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "名称：";
            // 
            // ICONView
            // 
            this.ICONView.BackColor = System.Drawing.SystemColors.Control;
            this.ICONView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ICONView.FullRowSelect = true;
            this.ICONView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.ICONView.HideSelection = false;
            this.ICONView.Location = new System.Drawing.Point(14, 9);
            this.ICONView.MultiSelect = false;
            this.ICONView.Name = "ICONView";
            this.ICONView.Scrollable = false;
            this.ICONView.ShowGroups = false;
            this.ICONView.Size = new System.Drawing.Size(183, 164);
            this.ICONView.TabIndex = 0;
            this.ICONView.UseCompatibleStateImageBehavior = false;
            this.ICONView.SelectedIndexChanged += new System.EventHandler(this.ICONView_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(392, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "端口：";
            // 
            // textBox_ip
            // 
            this.textBox_ip.Location = new System.Drawing.Point(270, 38);
            this.textBox_ip.Name = "textBox_ip";
            this.textBox_ip.Size = new System.Drawing.Size(111, 21);
            this.textBox_ip.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(235, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 10;
            this.label2.Text = "IP：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(375, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 12;
            this.label4.Text = "分组：";
            // 
            // comboBox_classid
            // 
            this.comboBox_classid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_classid.FormattingEnabled = true;
            this.comboBox_classid.Location = new System.Drawing.Point(412, 10);
            this.comboBox_classid.Name = "comboBox_classid";
            this.comboBox_classid.Size = new System.Drawing.Size(83, 20);
            this.comboBox_classid.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(223, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 14;
            this.label5.Text = "备注：";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(211, 70);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 12);
            this.label6.TabIndex = 15;
            this.label6.Text = "用户名：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(375, 70);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 12);
            this.label7.TabIndex = 17;
            this.label7.Text = "密码：";
            // 
            // textBox_title
            // 
            this.textBox_title.Location = new System.Drawing.Point(270, 98);
            this.textBox_title.Multiline = true;
            this.textBox_title.Name = "textBox_title";
            this.textBox_title.Size = new System.Drawing.Size(225, 42);
            this.textBox_title.TabIndex = 7;
            // 
            // btn_OK
            // 
            this.btn_OK.Location = new System.Drawing.Point(270, 152);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(75, 23);
            this.btn_OK.TabIndex = 8;
            this.btn_OK.Text = "确定(&O)";
            this.btn_OK.UseVisualStyleBackColor = true;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // btn_CANCEL
            // 
            this.btn_CANCEL.Location = new System.Drawing.Point(377, 152);
            this.btn_CANCEL.Name = "btn_CANCEL";
            this.btn_CANCEL.Size = new System.Drawing.Size(75, 23);
            this.btn_CANCEL.TabIndex = 9;
            this.btn_CANCEL.Text = "取消(&C)";
            this.btn_CANCEL.UseVisualStyleBackColor = true;
            this.btn_CANCEL.Click += new System.EventHandler(this.btn_CANCEL_Click);
            // 
            // textBox_pass
            // 
            this.textBox_pass.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::RadminExpress.Properties.Settings.Default, "res_pass", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.textBox_pass.Location = new System.Drawing.Point(422, 66);
            this.textBox_pass.Name = "textBox_pass";
            this.textBox_pass.PasswordChar = '*';
            this.textBox_pass.Size = new System.Drawing.Size(73, 21);
            this.textBox_pass.TabIndex = 6;
            this.textBox_pass.Text = global::RadminExpress.Properties.Settings.Default.res_pass;
            // 
            // textBox_user
            // 
            this.textBox_user.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::RadminExpress.Properties.Settings.Default, "res_user", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.textBox_user.Location = new System.Drawing.Point(270, 66);
            this.textBox_user.Name = "textBox_user";
            this.textBox_user.Size = new System.Drawing.Size(99, 21);
            this.textBox_user.TabIndex = 5;
            this.textBox_user.Text = global::RadminExpress.Properties.Settings.Default.res_user;
            // 
            // textBox_port
            // 
            this.textBox_port.DataBindings.Add(new System.Windows.Forms.Binding("Text", global::RadminExpress.Properties.Settings.Default, "res_port", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.textBox_port.Location = new System.Drawing.Point(439, 38);
            this.textBox_port.Name = "textBox_port";
            this.textBox_port.Size = new System.Drawing.Size(56, 21);
            this.textBox_port.TabIndex = 4;
            this.textBox_port.Text = global::RadminExpress.Properties.Settings.Default.res_port;
            // 
            // PcForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(505, 187);
            this.Controls.Add(this.btn_CANCEL);
            this.Controls.Add(this.btn_OK);
            this.Controls.Add(this.textBox_title);
            this.Controls.Add(this.textBox_pass);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox_user);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBox_classid);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox_ip);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_port);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ICONView);
            this.Controls.Add(this.textBox_name);
            this.Controls.Add(this.label3);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PcForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "添加修改终端";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AddForm_FormClosed);
            this.Load += new System.EventHandler(this.PCForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView ICONView;
        private System.Windows.Forms.TextBox textBox_port;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_ip;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox_classid;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_user;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_pass;
        private System.Windows.Forms.TextBox textBox_title;
        private System.Windows.Forms.Button btn_OK;
        private System.Windows.Forms.Button btn_CANCEL;
    }
}