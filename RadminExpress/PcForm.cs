using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Z.IconLibrary;
using System.Data.SQLite;
using System.Diagnostics;

public struct PcLabel
{
    public string Id { get; set; }
    public string Name { get; set; }
}

namespace RadminExpress
{

    public partial class PcForm : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        private int LVM_SETICONSPACING = 0x1035;

        public bool EditModel = false;         //判断是否编辑模式
        public string name, ip, port, user, pass, title;
        public int classid = 0,imgid = 0,id=0;
        SQLiteConnection conn;
        string dbfile = DatabaseHelper.DatabasePath;

        public PcForm()
        {
            this.Icon = IconExtension.GetIcon16(Z.IconLibrary.Icon.EditButton);
            InitializeComponent();
            textBox_user.Text = RadminBuildDefaults.UserName;
            textBox_pass.Text = RadminBuildDefaults.Password;
            textBox_port.Text = RadminBuildDefaults.Port;
            SendMessage(this.ICONView.Handle, LVM_SETICONSPACING, 0, 0x10000 * 53 + 45); //70是行距，60是列距，一般比你的图片的宽高大一点点即可。大出来的部分便是间隙。
            
            conn = new SQLiteConnection("Data Source=" + dbfile + ";Pooling=true;FailIfMissing=True");
            conn.Open();
        }

        private void PCForm_Load(object sender, EventArgs e)
        {
            //加载资源图标
            ImageList ils = new ImageList();
            ils.ImageSize = new Size(32,32);
            for (int i = 0; i < 12; i++)
            {
                ils.Images.Add(IconID(i));
            }
            ICONView.LargeImageList = ils;
            for (int i = 0; i < 12; i++)
            {
                ListViewItem lvi = new ListViewItem();
                lvi.ImageIndex = i;     //通过与imageList绑定，显示imageList中第i项图标
                lvi.Text = i>0?"图标"+i:"默认";
                ICONView.Items.Add(lvi);
            }

            //默认选中第一项
            ICONView.Items[0].Selected = true;

            //查询分类，并加入列表中
            string sql = "select * from PcLabel ORDER BY id";
            SQLiteCommand cmd = new SQLiteCommand(sql, conn);
            SQLiteDataReader dr = cmd.ExecuteReader();
            
            IList<PcLabel> pclist = new List<PcLabel>();
            PcLabel pa = new PcLabel() { Id = "0", Name = "默认" };
            pclist.Add(pa);
            while (dr.Read())
            {
                PcLabel pl = new PcLabel() { Id = dr["id"].ToString(), Name = dr["LabelName"].ToString() };
                pclist.Add(pl);
            }
            comboBox_classid.DataSource = pclist;
            comboBox_classid.DisplayMember = "Name";
            comboBox_classid.ValueMember = "Id";
            dr.Close();

            if (EditModel)      //判断是否编辑模式
            {
                //LoadPC() INSERT INTO PcList ( img, name, ip, port, user, pass, classid, title )
                Trace.WriteLine("选择模式");
                sql = "select * from PcList where id = " + id.ToString();
                cmd = new SQLiteCommand(sql,conn);
                dr = cmd.ExecuteReader();
                dr.Read();
                textBox_name.Text = dr["name"].ToString();
                textBox_ip.Text = dr["ip"].ToString();
                string savedPort = dr["port"].ToString();
                string savedUser = dr["user"].ToString();
                string savedPass = dr["pass"].ToString();
                textBox_port.Text = String.IsNullOrWhiteSpace(savedPort) ? RadminBuildDefaults.Port : savedPort;
                textBox_user.Text = String.IsNullOrWhiteSpace(savedUser) ? RadminBuildDefaults.UserName : savedUser;
                textBox_pass.Text = String.IsNullOrWhiteSpace(savedPass) ? RadminBuildDefaults.Password : savedPass;
                textBox_title.Text = dr["title"].ToString();
                imgid = Convert.ToInt32(dr["img"]);
                ICONView.Items[Convert.ToInt32(dr["img"])].Selected = true;

                for (int i = 0; i < pclist.Count; i++)
                {
                    //MessageBox.Show(pclist[i].Id.ToString());
                    string cm1 = pclist[i].Id.ToString();
                    string cm2 = dr["classid"].ToString();
                    if (string.Compare(cm1, cm2) == 0)
                    {
                        comboBox_classid.SelectedIndex = i;
                        Trace.WriteLine(string.Format("Pclist:{0}  DR:{1} I={2}", cm1, cm2,i));
                        Trace.WriteLine("比对成功");
                    }
                }
                dr.Close();
                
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
                default:
                    return IconExtension.GetImage32(Z.IconLibrary.Icon.User);
            }

            //return IconExtension.GetImage32(Z.IconLibrary.Icon.User);
        }

        private void btn_CANCEL_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ICONView_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (ListViewItem itm in this.ICONView.Items)
            {
                itm.BackColor = SystemColors.Control;
                itm.ForeColor = Color.Black;
            }

            foreach (ListViewItem itm2 in this.ICONView.SelectedItems)
            {
                itm2.BackColor = SystemColors.MenuHighlight;
                itm2.ForeColor = Color.White;
            }
            //textBox_title.Text = ICONView.Items.IndexOf(ICONView.FocusedItem).ToString();
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            name = textBox_name.Text;
            ip = textBox_ip.Text;
            port= textBox_port.Text;
            user = textBox_user.Text;
            pass = textBox_pass.Text;
            title = textBox_title.Text;
            classid =Convert.ToInt32(comboBox_classid.SelectedValue);
            if (ICONView.Items.IndexOf(ICONView.FocusedItem)>0)
                imgid = ICONView.Items.IndexOf(ICONView.FocusedItem);
            this.DialogResult = DialogResult.OK;
        }

        private void AddForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Close();
            conn.Dispose();
        }       

    }
}
