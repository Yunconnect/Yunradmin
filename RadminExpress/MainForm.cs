using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Data.SQLite;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using System.Net.Sockets;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using DevComponents.DotNetBar;

public enum RadminMode
{
    RemoteControl = 0,      //远程控制
    DisplayScreen = 1,      //屏幕监视
    FileTransfer = 2,       //文件传输
    RemoteCommand = 3,      //远程命令
    RemoteShutdown = 4      //关机/重启
}

public struct RadminInfo       //计算机实例结构体
{
    public string ip;
    public string port;
    public string user;
    public string pass;
    public RadminMode radmin_mode;
};

namespace RadminExpress
{
    public partial class MainForm : Office2007Form
    {
        private const int OnlineIconOffset = 13;
        private readonly BackgroundWorker onlineCheckWorker = new BackgroundWorker();

        private sealed class OnlineCheckTarget
        {
            public ListViewItem Item;
            public string Ip;
            public int Port;
            public int BaseIconIndex;
            public bool IsValid;
            public bool IsOnline;
        }

        SQLiteConnection conn;
        string dbfile = DatabaseHelper.DatabasePath;

        #region Windows API 调用
        public static int WM_CHAR = 0x102;
        public static int WM_CLICK = 0x00F5;
 
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, string lParam);
 
        [DllImport("user32.dll")]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter,
        string lpszClass, string lpszWindow);
 
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
 
        [DllImport("user32.dll")]
        public static extern int AnyPopup();
 
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
 
        [DllImport("user32.dll")]
        public static extern int EnumThreadWindows(IntPtr dwThreadId, CallBack lpfn, int lParam);
 
        [DllImport("user32.dll")]
        public static extern int EnumChildWindows(IntPtr hWndParent, CallBack lpfn, int lParam);
 
        [DllImport("user32.dll", CharSet = CharSet.Ansi)]
        public static extern IntPtr PostMessage(IntPtr hwnd,int wMsg,int wParam,int lParam);
 
        [DllImport("user32.dll",CharSet=CharSet.Ansi)]
        public static extern IntPtr SendMessage(IntPtr hwnd,int wMsg,IntPtr wParam,IntPtr lParam);
 
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]
        public static extern IntPtr SendMessageA(IntPtr hwnd,int wMsg,int wParam,int lParam);
 
        [DllImport("user32.dll",CharSet=CharSet.Auto)]
        static extern int GetClassName(IntPtr hWnd,StringBuilder lpClassName,int nMaxCount);
 
        [DllImport("user32.dll",SetLastError=true,CharSet=CharSet.Auto)]
        public static extern int GetWindowTextLength(IntPtr hWnd);
 
        [DllImport("user32.dll",CharSet=CharSet.Auto,SetLastError=false)]
        public static extern IntPtr GetParent(IntPtr hWnd);
        public delegate bool CallBack(IntPtr hwnd,int lParam);

        public void SendChar(IntPtr hand, char ch, int SleepTime)
        {
            PostMessage(hand, WM_CHAR, ch, 0);
            System.Threading.Thread.Sleep(SleepTime);
        }
        #endregion

        public MainForm()
        {
            InitializeComponent();
            this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            onlineCheckWorker.DoWork += OnlineCheckWorker_DoWork;
            onlineCheckWorker.RunWorkerCompleted += OnlineCheckWorker_RunWorkerCompleted;
        }


        private void MainForm_Load(object sender, EventArgs e)
        {

            ts_Model.SelectedIndex = 0;     //默认操作模式

            //通过图像，设置ListView高度
            ImageList il = new ImageList();
            il.ImageSize = new Size(24, 24);
            il.ColorDepth = ColorDepth.Depth32Bit;
            for (int i = 0; i < 12; i++)
            {
                il.Images.Add(IconID(i));
            }
            il.Images.Add(IconID(20));      //群组图标单独加
            for (int i = 0; i < 12; i++)
            {
                il.Images.Add(CreateOnlineIcon(IconID(i)));
            }

            listPCList.SmallImageList = il;
            listClass.SmallImageList = il;

            //添加列
            listPCList.Columns.Add("ID", 30);
            listPCList.Columns.Add("名称", 150);
            listPCList.Columns.Add("IP", 105);
            listPCList.Columns.Add("端口", 50);
            listPCList.Columns.Add("备注", 150);

            //ListView测试数据

            //listClass.Columns.Add("ID", 30);
            listClass.Columns.Add("ID", 32);
            listClass.Columns.Add("分类", 80);
            listClass.Columns.Add(" ", 30);

            LoadData();
        }

        private void LoadData()     //加载数据库中内容到界面中
        {

            listClass.SuspendLayout();      //挂起，准备更新数据
            listPCList.SuspendLayout();     //挂起，准备更新数据
            listClass.Items.Clear();        //清除数据
            listPCList.Items.Clear();       //清除数据

            INFO.Text = "重新读取...";

            OpenSQL();                      //打开数据连接
            //读取计算机列表
            string sql = "select * from PcList ORDER BY id";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ListViewItem lvi = new ListViewItem();
                lvi.ImageIndex = Convert.ToInt32(dr["img"]);     //通过与imageList绑定，显示imageList中第i项图标
                lvi.Text = dr["id"].ToString();
                lvi.SubItems.Add(dr["name"].ToString());
                lvi.SubItems.Add(dr["ip"].ToString());
                lvi.SubItems.Add(dr["port"].ToString());
                lvi.SubItems.Add(dr["title"].ToString());
                listPCList.Items.Add(lvi);
            }
            int pc_num = dr.StepCount;
            CloseSQL();

            OpenSQL();
            //重置连接并读取分类
            sql = "select *,(SELECT COUNT(*) FROM PcList where classid = t.id ) as num from PcLabel t";
            cmd = new SQLiteCommand(sql, conn);
            dr = cmd.ExecuteReader();
            ListViewItem lvs = new ListViewItem();
            lvs.ImageIndex = 12;     //全部选项，使用默认图标
            lvs.Text = "";
            lvs.SubItems.Add("全部");
            lvs.SubItems.Add(pc_num.ToString());
            listClass.Items.Add(lvs);

            while (dr.Read())
            {
                ListViewItem lv = new ListViewItem();
                lv.ImageIndex = Convert.ToInt32(dr["img"]); ;     //通过与imageList绑定，显示imageList中第i项图标
                lv.Text = dr["id"].ToString();
                //int classnum = QueryID(Convert.ToInt32(dr["id"]));
                lv.SubItems.Add(dr["LabelName"].ToString());
                lv.SubItems.Add(dr["num"].ToString());
                listClass.Items.Add(lv);
            }
            int class_num = dr.StepCount;
            cmd.Reset();
            INFO.Text = string.Format("载入{1}个分类,{0}台计算机", pc_num, class_num);

            //设置默认选定
            listClass.Items[0].Selected = true;
            if (listPCList.Items.Count > 0)
                listPCList.Items[0].Selected = true;
            listClass.ResumeLayout();      //更新数据完成
            listPCList.ResumeLayout();     //更新数据完成

            dr.Close();
            CloseSQL();                    //关闭连接
        }

        private void OpenSQL()     //打开数据连接
        {
            try
            {
                conn = new SQLiteConnection("Data Source=" + dbfile + ";Pooling=true;FailIfMissing=True");
                conn.Open();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                System.Environment.Exit(0);
            }
            //throw new NotImplementedException();
        }

        public void CloseSQL()      //关闭数据连接
        {
            try
            {
                conn.Close();
                conn.Dispose();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        private Image IconID(int id)             //根据ID取图标
        {
            switch (id)
            {
                case 0:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.User);               //普通用户
                case 1:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.Ceo);                //CEO
                case 2:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.UserFemale);         //女士
                case 3:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.UserBlondy);         //女孩
                case 4:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.UserMedical);        //医疗男性
                case 5:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.UserMedicalFemale);  //医疗女性
                case 6:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.Tubes);              //试管
                case 7:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.MoneyYen);           //人民币
                case 8:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.Toolbox);            //工具箱
                case 9:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.Injection);          //注射器
                case 10:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.Computer);           //计算机
                case 11:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.DatabaseServer);     //服务器
                case 20:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.Group);     //服务器组
                default:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.User);
            }

            //return IconExtension.GetImage32(Z.IconLibrary.Icon.User);
        }

        private static Image CreateOnlineIcon(Image baseIcon)
        {
            Bitmap markedIcon = new Bitmap(24, 24, PixelFormat.Format32bppArgb);
            using (Graphics graphics = Graphics.FromImage(markedIcon))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.DrawImage(baseIcon, new Rectangle(0, 0, 24, 24));
                using (SolidBrush border = new SolidBrush(Color.White))
                    graphics.FillEllipse(border, 12, 12, 12, 12);
                using (SolidBrush badge = new SolidBrush(Color.FromArgb(0, 145, 0)))
                    graphics.FillEllipse(badge, 13, 13, 10, 10);
                using (Pen check = new Pen(Color.White, 2.0f))
                {
                    check.StartCap = LineCap.Round;
                    check.EndCap = LineCap.Round;
                    graphics.DrawLines(check, new Point[] { new Point(15, 18), new Point(17, 20), new Point(21, 16) });
                }
            }
            return markedIcon;
        }

        private void ReLoadDB_Click(object sender, EventArgs e)
        {
            if (onlineCheckWorker.IsBusy)
                return;
            LoadData();
            StartOnlineRefresh();
        }

        private void StartOnlineRefresh()
        {
            List<OnlineCheckTarget> targets = new List<OnlineCheckTarget>();
            foreach (ListViewItem item in listPCList.Items)
            {
                int baseIconIndex = item.ImageIndex;
                if (baseIconIndex >= OnlineIconOffset)
                    baseIconIndex -= OnlineIconOffset;

                int port;
                bool validPort = Int32.TryParse(item.SubItems[3].Text, out port) && port > 0 && port <= 65535;
                item.ImageIndex = baseIconIndex;
                targets.Add(new OnlineCheckTarget
                {
                    Item = item,
                    Ip = item.SubItems[2].Text,
                    Port = validPort ? port : 0,
                    BaseIconIndex = baseIconIndex,
                    IsValid = validPort,
                    IsOnline = false
                });
            }

            if (targets.Count == 0)
            {
                INFO.Text = "没有可检测的终端";
                return;
            }

            ReLoadDB.Enabled = false;
            INFO.Text = "正在刷新在线状态...";
            onlineCheckWorker.RunWorkerAsync(targets);
        }

        private void OnlineCheckWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            List<OnlineCheckTarget> targets = (List<OnlineCheckTarget>)e.Argument;
            Parallel.ForEach(targets.Where(target => target.IsValid),
                new ParallelOptions { MaxDegreeOfParallelism = 16 },
                target => target.IsOnline = IsTcpPortReachable(target.Ip, target.Port, 1200));
            e.Result = targets;
        }

        private static bool IsTcpPortReachable(string host, int port, int timeoutMilliseconds)
        {
            TcpClient client = new TcpClient();
            IAsyncResult result = null;
            try
            {
                result = client.BeginConnect(host, port, null, null);
                if (!result.AsyncWaitHandle.WaitOne(timeoutMilliseconds, false))
                    return false;
                client.EndConnect(result);
                return client.Connected;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (result != null)
                    result.AsyncWaitHandle.Close();
                client.Close();
            }
        }

        private void OnlineCheckWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            ReLoadDB.Enabled = true;
            if (e.Error != null)
            {
                INFO.Text = "在线刷新失败";
                return;
            }

            List<OnlineCheckTarget> targets = (List<OnlineCheckTarget>)e.Result;
            int onlineCount = 0;
            foreach (OnlineCheckTarget target in targets)
            {
                if (target.IsOnline)
                {
                    target.Item.ImageIndex = OnlineIconOffset + target.BaseIconIndex;
                    onlineCount++;
                }
                else
                {
                    target.Item.ImageIndex = target.BaseIconIndex;
                }
            }
            INFO.Text = string.Format("在线刷新完成：在线 {0} 台，离线 {1} 台", onlineCount, targets.Count - onlineCount);
        }

        private void PC_ADD_Click(object sender, EventArgs e)
        {
            PcForm pf = new PcForm();
            pf.ShowDialog();
            if (pf.DialogResult == DialogResult.OK)
            {
                OpenSQL();
                string sql = @"INSERT INTO PcList ( img, name, ip, port, user, pass, classid, title )
                               VALUES( " + pf.imgid + ",'" + pf.name + "','" + pf.ip + "'," + pf.port + ",'" + pf.user + "','" + pf.pass + "'," + pf.classid + ",'" + pf.title + "' )";
                SQLiteCommand command = new SQLiteCommand(sql, conn);
                command.ExecuteNonQuery();
                CloseSQL();
                LoadData();
            }
        }

        private void PC_EDIT_Click(object sender, EventArgs e)
        {
            if (listPCList.SelectedIndices.Count < 1)
                return;
            PcForm pf = new PcForm();
            pf.id = Convert.ToInt32(listPCList.SelectedItems[0].Text);
            pf.EditModel = true;
            pf.ShowDialog();
            if (pf.EditModel && (pf.DialogResult == DialogResult.OK))
            {
                OpenSQL();      //打开数据连接
                string sql = @"UPDATE PcList
                SET img = " + pf.imgid + ",name = '" + pf.name + "',ip = '" + pf.ip + "',port = " + pf.port + ",user = '" + pf.user + "',pass = '" + pf.pass + "',classid = " + pf.classid + ",title = '" + pf.title + "' WHERE id =" + pf.id;
                SQLiteCommand command = new SQLiteCommand(sql, conn);
                Trace.WriteLine(sql);
                Trace.WriteLine(pf.imgid);
                command.ExecuteNonQuery();
                Trace.WriteLine("卡了");
                CloseSQL();
                LoadData();
            }
        }

        private void PC_DEL_Click(object sender, EventArgs e)
        {
            if (listPCList.SelectedIndices.Count < 1)
                return;

            OpenSQL();
            string id = listPCList.SelectedItems[0].Text;
            string sql = string.Format(@"DELETE FROM PcList WHERE id = {0}", id);
            SQLiteCommand command = new SQLiteCommand(sql, conn);
            command.ExecuteNonQuery();
            CloseSQL();
            LoadData();
        }

        private void listPCList_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem itm in this.listPCList.Items)
            {
                itm.BackColor = SystemColors.Window;
                itm.ForeColor = Color.Black;
            }

            foreach (ListViewItem itm2 in this.listPCList.SelectedItems)
            {
                itm2.BackColor = SystemColors.MenuHighlight;
                itm2.ForeColor = Color.White;
            }
        }

        private void listClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem itm in this.listClass.Items)
            {
                itm.BackColor = SystemColors.Window;
                itm.ForeColor = Color.Black;
            }

            foreach (ListViewItem itm2 in this.listClass.SelectedItems)
            {
                itm2.BackColor = SystemColors.MenuHighlight;
                itm2.ForeColor = Color.White;
            }

            int pos = listClass.Items.IndexOf(listClass.FocusedItem);
            if (pos > 0)
            {
                string id = listClass.Items[pos].Text;

                listPCList.Items.Clear();
                OpenSQL();
                string sql = @"select * from PCList where classid = " + id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.ImageIndex = Convert.ToInt32(dr["img"]);     //通过与imageList绑定，显示imageList中第i项图标
                    lvi.Text = dr["id"].ToString();
                    lvi.SubItems.Add(dr["name"].ToString());
                    lvi.SubItems.Add(dr["ip"].ToString());
                    lvi.SubItems.Add(dr["port"].ToString());
                    lvi.SubItems.Add(dr["title"].ToString());
                    listPCList.Items.Add(lvi);
                }
                INFO.Text = string.Format("当前分类{0}台", dr.StepCount);
                dr.Close();
                CloseSQL();
            }
            if (pos == 0)
            {
                listPCList.Items.Clear();
                OpenSQL();
                string sql = @"select * from PCList";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ListViewItem lvi = new ListViewItem();
                    lvi.ImageIndex = Convert.ToInt32(dr["img"]);     //通过与imageList绑定，显示imageList中第i项图标
                    lvi.Text = dr["id"].ToString();
                    lvi.SubItems.Add(dr["name"].ToString());
                    lvi.SubItems.Add(dr["ip"].ToString());
                    lvi.SubItems.Add(dr["port"].ToString());
                    lvi.SubItems.Add(dr["title"].ToString());
                    listPCList.Items.Add(lvi);
                }
                INFO.Text = string.Format("当前分类{0}台", dr.StepCount);
                dr.Close();
                CloseSQL();
            }

        }

        private void Class_ADD_Click(object sender, EventArgs e)
        {
            ClassForm cf = new ClassForm();
            cf.ShowDialog();
            if (cf.DialogResult == DialogResult.OK)
            {
                OpenSQL();
                string sql = @"INSERT INTO PcLabel (img, labelName) VALUES (" + cf.imgid + ",'" + cf.Name + "');";
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();
                CloseSQL();
                LoadData();
            }
        }

        private void Class_EDIT_Click(object sender, EventArgs e)
        {
            if (listClass.SelectedIndices.Count < 1)
                return;

            int pos = listClass.Items.IndexOf(listClass.FocusedItem);
            if (pos < 0)
                return;
            int id = Convert.ToInt32(listClass.Items[pos].Text);
            ClassForm cf = new ClassForm();
            cf.id = id;
            cf.EditMode = true;
            cf.ShowDialog();
            if (cf.DialogResult == DialogResult.OK)
            {
                OpenSQL();
                string sql = @"UPDATE PcLabel SET img = " + cf.imgid + ", labelName = '" + cf.Name + "' WHERE id = " + cf.id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();
                CloseSQL();
                LoadData();
            }
        }

        private void Class_DEL_Click(object sender, EventArgs e)
        {
            if (listClass.SelectedIndices.Count < 1)
                return;

            int pos = listClass.Items.IndexOf(listClass.FocusedItem);
            if (pos > 0)
            {
                OpenSQL();
                string id = listClass.SelectedItems[0].Text;

                //先删除分类
                string sql = "DELETE FROM PcLabel WHERE id = " + id;
                SQLiteCommand command = new SQLiteCommand(sql, conn);
                command.ExecuteNonQuery();

                //再在计算机列表中将此分类改为0
                sql = "UPDATE PcList SET classid = 0 WHERE classid = " + id;
                command = new SQLiteCommand(sql, conn);
                command.ExecuteNonQuery();
                CloseSQL();
                LoadData();
            }
            else
            {
                MessageBox.Show("此项分类不能删除！");
            }
        }


        private void listPCList_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int pos = listPCList.Items.IndexOf(listPCList.FocusedItem);
            if (pos >= 0)
            {
                string id = listPCList.Items[pos].Text;
                OpenSQL();
                string sql = @"select * from PCList where id = " + id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                dr.Read();
                RadminInfo ra = new RadminInfo();

                ra.ip = dr["ip"].ToString();
                ra.port = dr["port"].ToString();
                ra.user = dr["user"].ToString();
                ra.pass = dr["pass"].ToString();
                ra.radmin_mode = (RadminMode)Enum.ToObject(typeof(RadminMode), ts_Model.SelectedIndex);// (int)ts_Model.SelectedIndex;
                Thread thread = new Thread(new ParameterizedThreadStart(RadminConnect));
                thread.Start((object)ra);

            }
        }
        private void RunApp(string Path, string arg)
        {

            Process pro = new Process();
            pro.StartInfo.UseShellExecute = false;
            pro.StartInfo.CreateNoWindow = false;
            pro.StartInfo.FileName = @Path;
            pro.StartInfo.Arguments = arg;
            pro.Start();
            Thread.Sleep(500);
        }

        private void RadminConnect(object ro)
        {
            RadminInfo ra = (RadminInfo)ro;
            //MessageBox.Show(string.Format("IP:{0} Port:{1} user:{2} pass:{3} mode:{4}", ra.ip, ra.port, ra.user, ra.pass, ra.radmin_mode));
            string filepath = AppDomain.CurrentDomain.BaseDirectory + "\\Radmin.dll";
            string arg;
            switch (ra.radmin_mode)
            {
                case RadminMode.RemoteControl:
                    arg = "/connect:" + ra.ip + ":" + ra.port;
                    break;
                case RadminMode.DisplayScreen:
                    arg = "/connect:" + ra.ip + ":" + ra.port + " /noinput";
                    break;
                case RadminMode.FileTransfer:
                    arg = "/connect:" + ra.ip + ":" + ra.port + " /file";
                    break;
                case RadminMode.RemoteCommand:
                    arg = "/connect:" + ra.ip + ":" + ra.port + " /telnet";
                    break;
                case RadminMode.RemoteShutdown:
                    arg = "/connect:" + ra.ip + ":" + ra.port + " /shutdown";
                    break;
                default:
                    arg = "/connect:" + ra.ip + ":" + ra.port;
                    break;
            }
            RunApp(filepath, arg);

            #region 钩子过程
            IntPtr mainWnd = FindWindow("#32770", "Radmin 安全性: "+ra.ip);
            for (int i = 0; i < 30; i++)        //最大查找3秒
            {
                if (mainWnd != IntPtr.Zero)
                {
                    Trace.WriteLine(System.DateTime.UtcNow.ToString() + "找到！");
                    break;
                }
                Thread.Sleep(100);
            }
            if (mainWnd == IntPtr.Zero)         //3秒内找不到就退出。
                return;


            List<IntPtr> listWnd = new List<IntPtr>();
            IntPtr hwnd_edit = IntPtr.Zero;
            int edit_id = 0;        //第几个编辑框
            do
            {
                hwnd_edit = FindWindowEx(mainWnd, hwnd_edit, "Edit", null);
                char[] UserChar = ra.user.ToCharArray();
                char[] passChar = ra.pass.ToCharArray();
                if (edit_id <= 0)
                {
                    foreach (char ch in UserChar)
                    {
                        SendChar(hwnd_edit, ch, 5);
                    }
                }
                else
                {
                    foreach (char ch in passChar)
                    {
                        SendChar(hwnd_edit, ch, 5);
                    }
                }
                
                edit_id++;       //输完后，编辑框序号变1

            } while (!hwnd_edit.Equals(IntPtr.Zero));

            IntPtr hwnd_button = FindWindowEx(mainWnd, new IntPtr(0), null, "确定");
            if (hwnd_button != IntPtr.Zero)
            {
                Trace.WriteLine(System.DateTime.UtcNow.ToString() + "找到按钮！");
                SendMessage(hwnd_button, WM_CLICK, mainWnd, "0");
            }

            #endregion
        }

        private void KillRadmin_Click(object sender, EventArgs e)
        {
            DialogResult d=MessageBox.Show("你要一键结束所有Radmin客户端吗？\n结束后，所有已连接和未连接的客户端都会立即关闭。","提示",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning);
            if (d == DialogResult.OK)
            {
                try
                {
                    Process[] proc = Process.GetProcessesByName("Radmin.dll");
                    foreach (var p in proc)
                    {
                        p.Kill();
                    }
                    return;
                }
                catch
                {
                    return;
                }                
            }
            
        }

        private void 关于AToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox ab = new AboutBox();
            ab.ShowDialog();
        }

        private void pc_ctx_1_Click(object sender, EventArgs e)
        {
            int pos = listPCList.Items.IndexOf(listPCList.FocusedItem);
            if (pos >= 0)
            {
                string id = listPCList.Items[pos].Text;
                OpenSQL();
                string sql = @"select * from PCList where id = " + id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                dr.Read();
                RadminInfo ra = new RadminInfo();

                ra.ip = dr["ip"].ToString();
                ra.port = dr["port"].ToString();
                ra.user = dr["user"].ToString();
                ra.pass = dr["pass"].ToString();
                ra.radmin_mode = (RadminMode)Enum.ToObject(typeof(RadminMode), 0);// (int)ts_Model.SelectedIndex;
                Thread thread = new Thread(new ParameterizedThreadStart(RadminConnect));
                thread.Start((object)ra);

            }
        }

        private void pc_ctx_2_Click(object sender, EventArgs e)
        {
            int pos = listPCList.Items.IndexOf(listPCList.FocusedItem);
            if (pos >= 0)
            {
                string id = listPCList.Items[pos].Text;
                OpenSQL();
                string sql = @"select * from PCList where id = " + id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                dr.Read();
                RadminInfo ra = new RadminInfo();

                ra.ip = dr["ip"].ToString();
                ra.port = dr["port"].ToString();
                ra.user = dr["user"].ToString();
                ra.pass = dr["pass"].ToString();
                ra.radmin_mode = (RadminMode)Enum.ToObject(typeof(RadminMode), 1);// (int)ts_Model.SelectedIndex;
                Thread thread = new Thread(new ParameterizedThreadStart(RadminConnect));
                thread.Start((object)ra);

            }
        }

        private void pc_ctx_3_Click(object sender, EventArgs e)
        {
            int pos = listPCList.Items.IndexOf(listPCList.FocusedItem);
            if (pos >= 0)
            {
                string id = listPCList.Items[pos].Text;
                OpenSQL();
                string sql = @"select * from PCList where id = " + id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                dr.Read();
                RadminInfo ra = new RadminInfo();

                ra.ip = dr["ip"].ToString();
                ra.port = dr["port"].ToString();
                ra.user = dr["user"].ToString();
                ra.pass = dr["pass"].ToString();
                ra.radmin_mode = (RadminMode)Enum.ToObject(typeof(RadminMode), 2);// (int)ts_Model.SelectedIndex;
                Thread thread = new Thread(new ParameterizedThreadStart(RadminConnect));
                thread.Start((object)ra);

            }
        }

        private void pc_ctx_4_Click(object sender, EventArgs e)
        {
            int pos = listPCList.Items.IndexOf(listPCList.FocusedItem);
            if (pos >= 0)
            {
                string id = listPCList.Items[pos].Text;
                OpenSQL();
                string sql = @"select * from PCList where id = " + id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                dr.Read();
                RadminInfo ra = new RadminInfo();

                ra.ip = dr["ip"].ToString();
                ra.port = dr["port"].ToString();
                ra.user = dr["user"].ToString();
                ra.pass = dr["pass"].ToString();
                ra.radmin_mode = (RadminMode)Enum.ToObject(typeof(RadminMode), 3);// (int)ts_Model.SelectedIndex;
                Thread thread = new Thread(new ParameterizedThreadStart(RadminConnect));
                thread.Start((object)ra);

            }
        }

        private void pc_ctx_5_Click(object sender, EventArgs e)
        {
            int pos = listPCList.Items.IndexOf(listPCList.FocusedItem);
            if (pos >= 0)
            {
                string id = listPCList.Items[pos].Text;
                OpenSQL();
                string sql = @"select * from PCList where id = " + id;
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                dr.Read();
                RadminInfo ra = new RadminInfo();

                ra.ip = dr["ip"].ToString();
                ra.port = dr["port"].ToString();
                ra.user = dr["user"].ToString();
                ra.pass = dr["pass"].ToString();
                ra.radmin_mode = (RadminMode)Enum.ToObject(typeof(RadminMode), 4);// (int)ts_Model.SelectedIndex;
                Thread thread = new Thread(new ParameterizedThreadStart(RadminConnect));
                thread.Start((object)ra);

            }
        }

    }
}
