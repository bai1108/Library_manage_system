using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using utils.Service;
using System.Runtime.InteropServices;

namespace Library_manage_system
{
    public partial class StartForm : Form
    {
        // 当前窗体的设备连接状态，决定按钮执行连接还是断开。
        private bool irisConnected = false;

        // 模板索引到读者编号和姓名的对应表，按加载顺序建立。
        public Dictionary<int, Dictionary<string, string>> userInfo =
            new Dictionary<int, Dictionary<string, string>>();
        DBService dbIris = DBService.getInstance(
            "Library_manage_system.Properties.Settings.LibraryManagementConnectionString");

        // 初始化首页控件，设备由用户点击按钮后连接。
        public StartForm()
        {
            InitializeComponent();
        }

        private void Minibutton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }


        private void Closebutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 释放设备，再切换到管理员登录窗体。
        private void ManageSigninbutton_Click(object sender, EventArgs e)
        {
            DisconnectIris();

            Program.LoginWindow.Show();
            this.Hide();
        }

        // 检查连接和模板后，按指导书启动一次虹膜识别。
        private void StartIdentifybutton_Click(object sender, EventArgs e)
        {
            if (!irisConnected)
            {
                MessageBox.Show("请先连接设备");
                return;
            }

            if (userInfo.Count == 0)
            {
                MessageBox.Show("没有已加载的虹膜模板，请先注册虹膜");
                return;
            }

            this.axIrisingFramework1.IdentifyMatch();
        }

        // 加载模板：数据库结果表 → 连续字节数组 → SDK内存模板库。
        public void InitUserInfo()
        {
            userInfo.Clear();

            // 1. 从数据库中取出已注册的用户和虹膜模板
            DataTable dt;

            // 左右眼分别形成模板行；SQL别名StuID、StuName、IrisCode用于保留指导书后续读取写法。
            dt = dbIris.GetDataTableBySql(@"
        SELECT
            r.ReaderId AS StuID,
            r.ReaderName AS StuName,
            i.LeftIrisCode AS IrisCode
        FROM dbo.Readers r, dbo.ReaderIris i
        WHERE r.ReaderId = i.ReaderId
          AND i.LeftIrisCode IS NOT NULL

        UNION ALL

        SELECT
            r.ReaderId AS StuID,
            r.ReaderName AS StuName,
            i.RightIrisCode AS IrisCode
        FROM dbo.Readers r, dbo.ReaderIris i
        WHERE r.ReaderId = i.ReaderId
          AND i.RightIrisCode IS NOT NULL

        ORDER BY StuID");

            int count = dt.Rows.Count;
            int codeLength = this.axIrisingFramework1.IRISCODELENGTH;

            if (count <= 0)
            {
                this.axIrisingFramework1.IrisCodeAttach(0, 0);
                return;
            }

            // 2. 将数据库对象转为内存对象
            // 所有模板连续排列，总空间等于模板数量乘以单份模板长度。
            byte[] irisCodeArr = new byte[count * codeLength];

            byte[] irisCodeTempArr;
            irisCodeTempArr = new byte[codeLength];

            for (int i = 0; i < count; i++)
            {
                // 第i份模板与字典第i项对应；SDK返回索引后用这个字典找到读者。
                userInfo[i] = new Dictionary<string, string>()
        {
            { "ID", dt.Rows[i]["StuID"].ToString() },
            { "Name", dt.Rows[i]["StuName"].ToString() }
        };

                byte[] temp = (byte[])dt.Rows[i]["IrisCode"];
                if (codeLength <= 0 || temp.Length != codeLength)
                {
                    throw new InvalidOperationException("虹膜模板长度不正确，请删除该模板后重新注册");
                }

                for (int j = 0; j < codeLength; j++)
                {
                    irisCodeArr[i * codeLength + j] = temp[j];
                }
            }

            // 固定数组的内存地址，防止垃圾回收移动数组；完成后调用Free解除固定。
            GCHandle hin = GCHandle.Alloc(
                irisCodeArr, GCHandleType.Pinned);

            // 指导书的固定内存和加载方式；补充finally，确保释放固定内存。
            try
            {
                int res = this.axIrisingFramework1.IrisCodeAttach(
                    (int)hin.AddrOfPinnedObject(), count);//把准备好的模板加载到SDK，供识别和重复注册检查使用。
                if (res != count)
                    throw new InvalidOperationException("虹膜模板加载失败，返回值：" + res);
            }
            finally
            {
                hin.Free();
            }
        }

        // 连接和断开设备按钮；连接成功后加载已有虹膜模板。
        private void Connectbutton_Click(object sender, EventArgs e)
        {
            if (irisConnected)
            {
                DisconnectIris();
                return;
            }
            try
            {
                int res = this.axIrisingFramework1.ModuleLoad(220);//初始化设备
                if (res != 0 && res != 1)
                {
                    if (res == -1) MessageBox.Show("未连接虹膜设备，请检查USB连接");
                    else if (res == -2) MessageBox.Show("虹膜识别框架未激活");
                    else MessageBox.Show("设备初始化失败，返回值：" + res);
                    return;
                }
                irisConnected = true;
                InitUserInfo();
                Connectbutton.Text = "断开设备";
            }
            catch (Exception ex)
            {
                DisconnectIris();
                MessageBox.Show("连接设备失败：" + ex.Message);
            }
        }

        // 隐藏窗体不会触发FormClosing，所以也在VisibleChanged中释放设备。
        // 清理当前窗体的连接状态，并尝试停止识别、卸载SDK。
        private void DisconnectIris()
        {
            // 保存断开前状态，后面据此决定是否调用SDK停止和卸载函数。
            bool connected = irisConnected;
            irisConnected = false;
            Connectbutton.Text = "连接设备";
            userInfo.Clear();
            state.Text = "设备已断开";

            if (!connected) return;
            try
            {
                try { this.axIrisingFramework1.IdentifyStop(); }
                finally { this.axIrisingFramework1.ModuleUnload(); }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // Hide隐藏窗体不等于关闭；离开首页时也要断开设备。
        private void StartForm_VisibleChanged(object sender, EventArgs e)
        {
            if (!this.Visible) DisconnectIris();
        }

        // 关闭首页时释放虹膜设备。
        private void StartForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DisconnectIris();
        }

        // 打开已载入个人资料的读者窗体，并隐藏首页。
        private void OpenReaderWindow()
        {
            Program.ReaderWindow.Show();
            this.Hide();
        }

        // 指导书的识别回调：SDK返回模板索引，再由userInfo找到读者资料。
        private void OnIdentify(object sender, AxIRISINGFRAMEWORKLib._DIrisingFrameworkEvents_IdentifyStateCallbackEvent e)
        {
            if (!irisConnected) return;
            int userIndex = e.identifyUser;
            int responseState = e.responseState;

            if (userIndex > -1)
            {
                if (!userInfo.ContainsKey(userIndex))
                {
                    MessageBox.Show("模板索引不正确，请重新连接设备");
                    return;
                }

                string readerId = userInfo[userIndex]["ID"];
                string readerName = userInfo[userIndex]["Name"];

                if (Program.ReaderWindow.LoadReader(readerId))
                {
                    state.Text = "识别成功：" + readerName;

                    // 回调返回后再切换界面，避免在SDK回调中卸载设备。
                    // 等待当前SDK识别回调结束，再切换窗口并触发首页断开设备。
                    BeginInvoke(new MethodInvoker(OpenReaderWindow));
                }
                else
                {
                    state.Text = "读者资料不存在";
                }
            }
            else
            {
                state.Text = "识别失败";
                MessageBox.Show("识别未成功，请重新点击开始识别");
            }
        }
    }
}
