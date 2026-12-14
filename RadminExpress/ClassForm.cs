using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;


namespace RadminExpress
{
    public partial class ClassForm : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        private int LVM_SETICONSPACING = 0x1035;
        
        #region 无边框拖动效果
        [DllImport("user32.dll")] //拖动无窗体的控件
        public static extern bool ReleaseCapture();
        public const int WM_SYSCOMMAND = 0x0112;
        public const int SC_MOVE = 0xF010;
        public const int HTCAPTION = 0x0002;

        private void Start_MouseDown(object sender, MouseEventArgs e)
        {
            //拖动窗体
            ReleaseCapture();
            SendMessage(this.Handle, WM_SYSCOMMAND, SC_MOVE + HTCAPTION, 0);
        }
        #endregion

        public int id = 0;
        public int imgid = 0;
        public bool EditMode = false;
        string dbfile = System.Environment.CurrentDirectory + "\\Data.db";      //数据库文件地址
        SQLiteConnection conn;

        public ClassForm()
        {
            InitializeComponent();
            this.Icon = IconExtension.GetIcon16(Z.IconLibrary.Icon.EditButton);
            SendMessage(this.ICONView.Handle, LVM_SETICONSPACING, 0, 0x10000 * 60 + 45); //70是行距，60是列距，一般比你的图片的宽高大一点点即可。大出来的部分便是间隙。
        }

        private Image ClassIconID(int id)             //根据ID取图标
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
                default:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.User);
            }
        }

        private void ClassForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    Name = LabelName.Text;
                    if (ICONView.Items.IndexOf(ICONView.FocusedItem)>0)
                        imgid = ICONView.Items.IndexOf(ICONView.FocusedItem);  
                    this.DialogResult = DialogResult.OK;
                    break;
                case Keys.Escape:
                    this.DialogResult = DialogResult.Cancel;
                    break;
                default:
                    break;
            }

        }

        private void ClassForm_Load(object sender, EventArgs e)
        {
            //圆角窗体实现
            //if (this.WindowState == FormWindowState.Normal)
            //    SetWindowRegion();
            //else
            //    this.Region = null;

            //处理界面
            ImageList il = new ImageList();
            il.ImageSize = new Size(32, 32);
            for (int i = 0; i < 12; i++)
            {
                il.Images.Add(ClassIconID(i));
            }
            ICONView.LargeImageList = il;
            for (int i = 0; i < 12; i++)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.ImageIndex = i;     //通过与imageList绑定，显示imageList中第i项图标
                lvi.Text = i > 0 ? "图标" + i : "默认";
                ICONView.Items.Add(lvi);
            }

            //-----------处理数据-------------
            //尝试打开数据库
            if (EditMode)
            {
                try
                {
                    conn = new SQLiteConnection("Data Source=" + dbfile + ";Pooling=true;FailIfMissing=True");
                    conn.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    System.Environment.Exit(0);
                }
                string sql = "Select * From PcLabel where id = " + id;
                Trace.WriteLine(sql);
                SQLiteCommand cmd = new SQLiteCommand(sql, conn);
                SQLiteDataReader dr = cmd.ExecuteReader();
                dr.Read();
                Trace.WriteLine(dr["img"]);
                imgid = Convert.ToInt32(dr["img"]);
                ICONView.Items[Convert.ToInt32(dr["img"])].Selected = true;
                LabelName.Text = dr["LabelName"].ToString();
                dr.Close();
            }
            
        }

        private void SetWindowRegion()
        {
            System.Drawing.Drawing2D.GraphicsPath FormPath;
            FormPath = new System.Drawing.Drawing2D.GraphicsPath();
            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            FormPath = GetRoundedRectPath(rect, 10);
            
            this.Region = new Region(FormPath);
        }

        private System.Drawing.Drawing2D.GraphicsPath GetRoundedRectPath(Rectangle rect, int p)
        {
            int diameter = 10;
            Rectangle arcRect = new Rectangle(rect.Location, new Size(diameter, diameter));
            GraphicsPath path = new GraphicsPath();

            path.AddArc(arcRect, 180, 90);//左上角

            arcRect.X = rect.Right - diameter;//右上角
            path.AddArc(arcRect, 270, 90);

            arcRect.Y = rect.Bottom - diameter;// 右下角
            path.AddArc(arcRect, 0, 90);

            arcRect.X = rect.Left;// 左下角
            path.AddArc(arcRect, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Name = LabelName.Text;
            if (ICONView.Items.IndexOf(ICONView.FocusedItem) > 0)
                imgid = ICONView.Items.IndexOf(ICONView.FocusedItem);
            this.DialogResult = DialogResult.OK;
        }

    }
}
