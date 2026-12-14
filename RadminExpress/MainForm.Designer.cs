namespace RadminExpress
{
    partial class MainForm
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
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menu = new System.Windows.Forms.MenuStrip();
            this.文件FToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.导入计算机列表IToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.导出计算机列表OToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.操作DToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.PC_ADD = new System.Windows.Forms.ToolStripMenuItem();
            this.PC_EDIT = new System.Windows.Forms.ToolStripMenuItem();
            this.PC_DEL = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.Class_ADD = new System.Windows.Forms.ToolStripMenuItem();
            this.Class_EDIT = new System.Windows.Forms.ToolStripMenuItem();
            this.Class_DEL = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.AToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tb_main = new System.Windows.Forms.ToolStrip();
            this.ts_ClassADD = new System.Windows.Forms.ToolStripButton();
            this.ts_ClassEDIT = new System.Windows.Forms.ToolStripButton();
            this.ts_ClassDEL = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ReLoadDB = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.ts_Model = new System.Windows.Forms.ToolStripComboBox();
            this.KillRadmin = new System.Windows.Forms.ToolStripButton();
            this.SplitFenge = new System.Windows.Forms.SplitContainer();
            this.listClass = new System.Windows.Forms.ListView();
            this.class_ctxMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.c_Class_ADD = new System.Windows.Forms.ToolStripMenuItem();
            this.c_Class_EDIT = new System.Windows.Forms.ToolStripMenuItem();
            this.c_Class_DEL = new System.Windows.Forms.ToolStripMenuItem();
            this.listPCList = new System.Windows.Forms.ListView();
            this.pc_ctxMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.pc_ctx_1 = new System.Windows.Forms.ToolStripMenuItem();
            this.pc_ctx_2 = new System.Windows.Forms.ToolStripMenuItem();
            this.pc_ctx_3 = new System.Windows.Forms.ToolStripMenuItem();
            this.pc_ctx_4 = new System.Windows.Forms.ToolStripMenuItem();
            this.pc_ctx_5 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.pc_ctx_ADD = new System.Windows.Forms.ToolStripMenuItem();
            this.pc_ctx_EDIT = new System.Windows.Forms.ToolStripMenuItem();
            this.pc_ctx_DEL = new System.Windows.Forms.ToolStripMenuItem();
            this.statusbar = new System.Windows.Forms.StatusStrip();
            this.INFO = new System.Windows.Forms.ToolStripStatusLabel();
            this.styleManager1 = new DevComponents.DotNetBar.StyleManager(this.components);
            this.menu.SuspendLayout();
            this.tb_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.SplitFenge)).BeginInit();
            this.SplitFenge.Panel1.SuspendLayout();
            this.SplitFenge.Panel2.SuspendLayout();
            this.SplitFenge.SuspendLayout();
            this.class_ctxMenu.SuspendLayout();
            this.pc_ctxMenu.SuspendLayout();
            this.statusbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.文件FToolStripMenuItem,
            this.操作DToolStripMenuItem,
            this.toolStripMenuItem1});
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(669, 25);
            this.menu.TabIndex = 0;
            this.menu.Text = "menuStrip1";
            // 
            // 文件FToolStripMenuItem
            // 
            this.文件FToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.导入计算机列表IToolStripMenuItem,
            this.导出计算机列表OToolStripMenuItem});
            this.文件FToolStripMenuItem.Name = "文件FToolStripMenuItem";
            this.文件FToolStripMenuItem.Size = new System.Drawing.Size(58, 21);
            this.文件FToolStripMenuItem.Text = "文件(&F)";
            // 
            // 导入计算机列表IToolStripMenuItem
            // 
            this.导入计算机列表IToolStripMenuItem.Name = "导入计算机列表IToolStripMenuItem";
            this.导入计算机列表IToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.导入计算机列表IToolStripMenuItem.Text = "导入计算机列表(&I)";
            // 
            // 导出计算机列表OToolStripMenuItem
            // 
            this.导出计算机列表OToolStripMenuItem.Name = "导出计算机列表OToolStripMenuItem";
            this.导出计算机列表OToolStripMenuItem.Size = new System.Drawing.Size(178, 22);
            this.导出计算机列表OToolStripMenuItem.Text = "导出计算机列表(&O)";
            // 
            // 操作DToolStripMenuItem
            // 
            this.操作DToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PC_ADD,
            this.PC_EDIT,
            this.PC_DEL,
            this.toolStripSeparator3,
            this.Class_ADD,
            this.Class_EDIT,
            this.Class_DEL});
            this.操作DToolStripMenuItem.Name = "操作DToolStripMenuItem";
            this.操作DToolStripMenuItem.Size = new System.Drawing.Size(61, 21);
            this.操作DToolStripMenuItem.Text = "操作(&D)";
            // 
            // PC_ADD
            // 
            this.PC_ADD.Name = "PC_ADD";
            this.PC_ADD.Size = new System.Drawing.Size(138, 22);
            this.PC_ADD.Text = "添加(&A)...";
            this.PC_ADD.Click += new System.EventHandler(this.PC_ADD_Click);
            // 
            // PC_EDIT
            // 
            this.PC_EDIT.Name = "PC_EDIT";
            this.PC_EDIT.Size = new System.Drawing.Size(138, 22);
            this.PC_EDIT.Text = "修改(&M)...";
            this.PC_EDIT.Click += new System.EventHandler(this.PC_EDIT_Click);
            // 
            // PC_DEL
            // 
            this.PC_DEL.Name = "PC_DEL";
            this.PC_DEL.Size = new System.Drawing.Size(138, 22);
            this.PC_DEL.Text = "删除(&D)";
            this.PC_DEL.Click += new System.EventHandler(this.PC_DEL_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(135, 6);
            // 
            // Class_ADD
            // 
            this.Class_ADD.Name = "Class_ADD";
            this.Class_ADD.Size = new System.Drawing.Size(138, 22);
            this.Class_ADD.Text = "增加组...(&G)";
            this.Class_ADD.Click += new System.EventHandler(this.Class_ADD_Click);
            // 
            // Class_EDIT
            // 
            this.Class_EDIT.Name = "Class_EDIT";
            this.Class_EDIT.Size = new System.Drawing.Size(138, 22);
            this.Class_EDIT.Text = "修改组...(&F)";
            this.Class_EDIT.Click += new System.EventHandler(this.Class_EDIT_Click);
            // 
            // Class_DEL
            // 
            this.Class_DEL.Name = "Class_DEL";
            this.Class_DEL.Size = new System.Drawing.Size(138, 22);
            this.Class_DEL.Text = "删除组(&L)";
            this.Class_DEL.Click += new System.EventHandler(this.Class_DEL_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(61, 21);
            this.toolStripMenuItem1.Text = "帮助(&H)";
            // 
            // AToolStripMenuItem
            // 
            this.AToolStripMenuItem.Name = "AToolStripMenuItem";
            this.AToolStripMenuItem.Size = new System.Drawing.Size(125, 22);
            this.AToolStripMenuItem.Text = "关于(&A)...";
            this.AToolStripMenuItem.Click += new System.EventHandler(this.关于AToolStripMenuItem_Click);
            // 
            // tb_main
            // 
            this.tb_main.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.tb_main.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_ClassADD,
            this.ts_ClassEDIT,
            this.ts_ClassDEL,
            this.toolStripSeparator4,
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripButton3,
            this.toolStripSeparator2,
            this.ReLoadDB,
            this.toolStripSeparator1,
            this.toolStripLabel1,
            this.ts_Model,
            this.KillRadmin});
            this.tb_main.Location = new System.Drawing.Point(0, 25);
            this.tb_main.Name = "tb_main";
            this.tb_main.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.tb_main.Size = new System.Drawing.Size(669, 31);
            this.tb_main.TabIndex = 1;
            this.tb_main.Text = "tb_main";
            // 
            // ts_ClassADD
            // 
            this.ts_ClassADD.Image = ((System.Drawing.Image)(resources.GetObject("ts_ClassADD.Image")));
            this.ts_ClassADD.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ts_ClassADD.Name = "ts_ClassADD";
            this.ts_ClassADD.Size = new System.Drawing.Size(72, 28);
            this.ts_ClassADD.Text = "添加组";
            this.ts_ClassADD.Click += new System.EventHandler(this.Class_ADD_Click);
            // 
            // ts_ClassEDIT
            // 
            this.ts_ClassEDIT.Image = ((System.Drawing.Image)(resources.GetObject("ts_ClassEDIT.Image")));
            this.ts_ClassEDIT.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ts_ClassEDIT.Name = "ts_ClassEDIT";
            this.ts_ClassEDIT.Size = new System.Drawing.Size(72, 28);
            this.ts_ClassEDIT.Text = "修改组";
            this.ts_ClassEDIT.Click += new System.EventHandler(this.Class_EDIT_Click);
            // 
            // ts_ClassDEL
            // 
            this.ts_ClassDEL.Image = ((System.Drawing.Image)(resources.GetObject("ts_ClassDEL.Image")));
            this.ts_ClassDEL.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ts_ClassDEL.Name = "ts_ClassDEL";
            this.ts_ClassDEL.Size = new System.Drawing.Size(72, 28);
            this.ts_ClassDEL.Text = "删除组";
            this.ts_ClassDEL.Click += new System.EventHandler(this.Class_DEL_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(60, 28);
            this.toolStripButton1.Text = "添加";
            this.toolStripButton1.Click += new System.EventHandler(this.PC_ADD_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(60, 28);
            this.toolStripButton2.Text = "修改";
            this.toolStripButton2.Click += new System.EventHandler(this.PC_EDIT_Click);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.Size = new System.Drawing.Size(60, 28);
            this.toolStripButton3.Text = "删除";
            this.toolStripButton3.Click += new System.EventHandler(this.PC_DEL_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // ReLoadDB
            // 
            this.ReLoadDB.Image = ((System.Drawing.Image)(resources.GetObject("ReLoadDB.Image")));
            this.ReLoadDB.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ReLoadDB.Name = "ReLoadDB";
            this.ReLoadDB.Size = new System.Drawing.Size(60, 28);
            this.ReLoadDB.Text = "刷新";
            this.ReLoadDB.Click += new System.EventHandler(this.ReLoadDB_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.BackColor = System.Drawing.SystemColors.Menu;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(44, 28);
            this.toolStripLabel1.Text = "模式：";
            // 
            // ts_Model
            // 
            this.ts_Model.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ts_Model.DropDownWidth = 80;
            this.ts_Model.Items.AddRange(new object[] {
            "远程控制",
            "屏幕监控",
            "文件传输",
            "远程命令",
            "远程关机"});
            this.ts_Model.Name = "ts_Model";
            this.ts_Model.Size = new System.Drawing.Size(80, 31);
            // 
            // KillRadmin
            // 
            this.KillRadmin.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.KillRadmin.Image = ((System.Drawing.Image)(resources.GetObject("KillRadmin.Image")));
            this.KillRadmin.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.KillRadmin.Name = "KillRadmin";
            this.KillRadmin.Size = new System.Drawing.Size(28, 28);
            this.KillRadmin.Text = "一键结束所有Radmin客户端";
            this.KillRadmin.Click += new System.EventHandler(this.KillRadmin_Click);
            // 
            // SplitFenge
            // 
            this.SplitFenge.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SplitFenge.Location = new System.Drawing.Point(0, 56);
            this.SplitFenge.Name = "SplitFenge";
            // 
            // SplitFenge.Panel1
            // 
            this.SplitFenge.Panel1.BackColor = System.Drawing.Color.White;
            this.SplitFenge.Panel1.Controls.Add(this.listClass);
            this.SplitFenge.Panel1MinSize = 160;
            // 
            // SplitFenge.Panel2
            // 
            this.SplitFenge.Panel2.BackColor = System.Drawing.Color.White;
            this.SplitFenge.Panel2.Controls.Add(this.listPCList);
            this.SplitFenge.Size = new System.Drawing.Size(669, 361);
            this.SplitFenge.SplitterDistance = 160;
            this.SplitFenge.SplitterWidth = 3;
            this.SplitFenge.TabIndex = 3;
            // 
            // listClass
            // 
            this.listClass.ContextMenuStrip = this.class_ctxMenu;
            this.listClass.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listClass.FullRowSelect = true;
            this.listClass.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listClass.HideSelection = false;
            this.listClass.Location = new System.Drawing.Point(0, 0);
            this.listClass.MultiSelect = false;
            this.listClass.Name = "listClass";
            this.listClass.Size = new System.Drawing.Size(160, 361);
            this.listClass.TabIndex = 0;
            this.listClass.UseCompatibleStateImageBehavior = false;
            this.listClass.View = System.Windows.Forms.View.Details;
            this.listClass.SelectedIndexChanged += new System.EventHandler(this.listClass_SelectedIndexChanged);
            // 
            // class_ctxMenu
            // 
            this.class_ctxMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.c_Class_ADD,
            this.c_Class_EDIT,
            this.c_Class_DEL});
            this.class_ctxMenu.Name = "class_ctxMenu";
            this.class_ctxMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.class_ctxMenu.Size = new System.Drawing.Size(142, 70);
            // 
            // c_Class_ADD
            // 
            this.c_Class_ADD.Name = "c_Class_ADD";
            this.c_Class_ADD.Size = new System.Drawing.Size(141, 22);
            this.c_Class_ADD.Text = "增加分类(&A)";
            this.c_Class_ADD.Click += new System.EventHandler(this.Class_ADD_Click);
            // 
            // c_Class_EDIT
            // 
            this.c_Class_EDIT.Name = "c_Class_EDIT";
            this.c_Class_EDIT.Size = new System.Drawing.Size(141, 22);
            this.c_Class_EDIT.Text = "修改名称(&E)";
            this.c_Class_EDIT.Click += new System.EventHandler(this.Class_EDIT_Click);
            // 
            // c_Class_DEL
            // 
            this.c_Class_DEL.Name = "c_Class_DEL";
            this.c_Class_DEL.Size = new System.Drawing.Size(141, 22);
            this.c_Class_DEL.Text = "删除分类(&D)";
            this.c_Class_DEL.Click += new System.EventHandler(this.Class_DEL_Click);
            // 
            // listPCList
            // 
            this.listPCList.ContextMenuStrip = this.pc_ctxMenu;
            this.listPCList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listPCList.FullRowSelect = true;
            this.listPCList.GridLines = true;
            this.listPCList.HideSelection = false;
            this.listPCList.Location = new System.Drawing.Point(0, 0);
            this.listPCList.MultiSelect = false;
            this.listPCList.Name = "listPCList";
            this.listPCList.Size = new System.Drawing.Size(506, 361);
            this.listPCList.TabIndex = 0;
            this.listPCList.UseCompatibleStateImageBehavior = false;
            this.listPCList.View = System.Windows.Forms.View.Details;
            this.listPCList.SelectedIndexChanged += new System.EventHandler(this.listPCList_SelectedIndexChanged);
            this.listPCList.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listPCList_MouseDoubleClick);
            // 
            // pc_ctxMenu
            // 
            this.pc_ctxMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pc_ctx_1,
            this.pc_ctx_2,
            this.pc_ctx_3,
            this.pc_ctx_4,
            this.pc_ctx_5,
            this.toolStripSeparator5,
            this.pc_ctx_ADD,
            this.pc_ctx_EDIT,
            this.pc_ctx_DEL});
            this.pc_ctxMenu.Name = "pc_ctxMenu";
            this.pc_ctxMenu.Size = new System.Drawing.Size(145, 186);
            // 
            // pc_ctx_1
            // 
            this.pc_ctx_1.Name = "pc_ctx_1";
            this.pc_ctx_1.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_1.Text = "远程控制(&R)";
            this.pc_ctx_1.Click += new System.EventHandler(this.pc_ctx_1_Click);
            // 
            // pc_ctx_2
            // 
            this.pc_ctx_2.Name = "pc_ctx_2";
            this.pc_ctx_2.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_2.Text = "屏幕监视(&S)";
            this.pc_ctx_2.Click += new System.EventHandler(this.pc_ctx_2_Click);
            // 
            // pc_ctx_3
            // 
            this.pc_ctx_3.Name = "pc_ctx_3";
            this.pc_ctx_3.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_3.Text = "文件传输(&F)";
            this.pc_ctx_3.Click += new System.EventHandler(this.pc_ctx_3_Click);
            // 
            // pc_ctx_4
            // 
            this.pc_ctx_4.Name = "pc_ctx_4";
            this.pc_ctx_4.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_4.Text = "远程命令(&M)";
            this.pc_ctx_4.Click += new System.EventHandler(this.pc_ctx_4_Click);
            // 
            // pc_ctx_5
            // 
            this.pc_ctx_5.Name = "pc_ctx_5";
            this.pc_ctx_5.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_5.Text = "远程关机(&D)";
            this.pc_ctx_5.Click += new System.EventHandler(this.pc_ctx_5_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(141, 6);
            // 
            // pc_ctx_ADD
            // 
            this.pc_ctx_ADD.Name = "pc_ctx_ADD";
            this.pc_ctx_ADD.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_ADD.Text = "添加(&A)...";
            this.pc_ctx_ADD.Click += new System.EventHandler(this.PC_ADD_Click);
            // 
            // pc_ctx_EDIT
            // 
            this.pc_ctx_EDIT.Name = "pc_ctx_EDIT";
            this.pc_ctx_EDIT.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_EDIT.Text = "修改(&M)...";
            this.pc_ctx_EDIT.Click += new System.EventHandler(this.PC_EDIT_Click);
            // 
            // pc_ctx_DEL
            // 
            this.pc_ctx_DEL.Name = "pc_ctx_DEL";
            this.pc_ctx_DEL.Size = new System.Drawing.Size(144, 22);
            this.pc_ctx_DEL.Text = "删除(&D)";
            this.pc_ctx_DEL.Click += new System.EventHandler(this.PC_DEL_Click);
            // 
            // statusbar
            // 
            this.statusbar.BackColor = System.Drawing.SystemColors.Control;
            this.statusbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.INFO});
            this.statusbar.Location = new System.Drawing.Point(0, 420);
            this.statusbar.Name = "statusbar";
            this.statusbar.Size = new System.Drawing.Size(669, 22);
            this.statusbar.TabIndex = 4;
            this.statusbar.Text = "statusStrip1";
            // 
            // INFO
            // 
            this.INFO.Name = "INFO";
            this.INFO.Size = new System.Drawing.Size(41, 17);
            this.INFO.Text = "准备...";
            // 
            // styleManager1
            // 
            this.styleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Metro;
            this.styleManager1.MetroColorParameters = new DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255))))), System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(115)))), ((int)(((byte)(199))))));
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(669, 442);
            this.Controls.Add(this.statusbar);
            this.Controls.Add(this.SplitFenge);
            this.Controls.Add(this.tb_main);
            this.Controls.Add(this.menu);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menu;
            this.MinimumSize = new System.Drawing.Size(600, 480);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "云联运维管理器";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.tb_main.ResumeLayout(false);
            this.tb_main.PerformLayout();
            this.SplitFenge.Panel1.ResumeLayout(false);
            this.SplitFenge.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SplitFenge)).EndInit();
            this.SplitFenge.ResumeLayout(false);
            this.class_ctxMenu.ResumeLayout(false);
            this.pc_ctxMenu.ResumeLayout(false);
            this.statusbar.ResumeLayout(false);
            this.statusbar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem 文件FToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 导入计算机列表IToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 导出计算机列表OToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 操作DToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem PC_ADD;
        private System.Windows.Forms.ToolStripMenuItem PC_EDIT;
        private System.Windows.Forms.ToolStripMenuItem PC_DEL;
        private System.Windows.Forms.ToolStrip tb_main;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripComboBox ts_Model;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton ReLoadDB;
        private System.Windows.Forms.SplitContainer SplitFenge;
        private System.Windows.Forms.ListView listPCList;
        private System.Windows.Forms.StatusStrip statusbar;
        private System.Windows.Forms.ToolStripStatusLabel INFO;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem AToolStripMenuItem;
        private System.Windows.Forms.ListView listClass;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem Class_ADD;
        private System.Windows.Forms.ToolStripMenuItem Class_EDIT;
        private System.Windows.Forms.ToolStripMenuItem Class_DEL;
        private System.Windows.Forms.ContextMenuStrip class_ctxMenu;
        private System.Windows.Forms.ToolStripMenuItem c_Class_ADD;
        private System.Windows.Forms.ToolStripMenuItem c_Class_EDIT;
        private System.Windows.Forms.ToolStripMenuItem c_Class_DEL;
        private System.Windows.Forms.ToolStripButton ts_ClassADD;
        private System.Windows.Forms.ToolStripButton ts_ClassEDIT;
        private System.Windows.Forms.ToolStripButton ts_ClassDEL;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ContextMenuStrip pc_ctxMenu;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_1;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_2;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_3;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_4;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_ADD;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_EDIT;
        private System.Windows.Forms.ToolStripMenuItem pc_ctx_DEL;
        private System.Windows.Forms.ToolStripButton KillRadmin;
        private DevComponents.DotNetBar.StyleManager styleManager1;
    }
}

