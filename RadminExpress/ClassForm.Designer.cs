namespace RadminExpress
{
    partial class ClassForm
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
            this.ICONView = new System.Windows.Forms.ListView();
            this.LabelName = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ICONView
            // 
            this.ICONView.BackColor = System.Drawing.Color.White;
            this.ICONView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ICONView.FullRowSelect = true;
            this.ICONView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.ICONView.HideSelection = false;
            this.ICONView.Location = new System.Drawing.Point(12, 12);
            this.ICONView.MultiSelect = false;
            this.ICONView.Name = "ICONView";
            this.ICONView.Scrollable = false;
            this.ICONView.ShowGroups = false;
            this.ICONView.Size = new System.Drawing.Size(272, 127);
            this.ICONView.TabIndex = 1;
            this.ICONView.UseCompatibleStateImageBehavior = false;
            // 
            // LabelName
            // 
            this.LabelName.Location = new System.Drawing.Point(81, 146);
            this.LabelName.Name = "LabelName";
            this.LabelName.Size = new System.Drawing.Size(107, 21);
            this.LabelName.TabIndex = 2;
            this.LabelName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(209, 145);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "确定";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 6;
            this.label2.Text = "分类名称：";
            // 
            // ClassForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(296, 190);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.LabelName);
            this.Controls.Add(this.ICONView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ClassForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ClassForm";
            this.Load += new System.EventHandler(this.ClassForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ClassForm_KeyDown);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Start_MouseDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView ICONView;
        private System.Windows.Forms.TextBox LabelName;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
    }
}