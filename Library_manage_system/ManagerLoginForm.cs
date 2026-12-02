using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_manage_system
{
    public partial class ManagerLoginForm : Form
    { 
        public ManagerLoginForm()
        {
            InitializeComponent();
        }


        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void minimizeButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // 查询同时比较账号和密码，匹配后进入管理员界面。
        private void loginButton_Click(object sender, EventArgs e)
        {
            string username = usernameTextBox.Text.Trim();
            string password = passwordTextBox.Text;
            if (username == "" || password == "")
            {
                MessageBox.Show("请输入账号和密码");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();
            try
            {
                var q = context.Administrators.Where(
                    p => p.UserName == username && p.Password == password);
                if (q.Count() > 0)
                {
                    Program.ManagerWindow.RefreshData();
                    Program.ManagerWindow.Show();
                    passwordTextBox.Clear();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("账号或密码错误");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("登录失败：" + ex.Message);
            }
            finally
            {
                context.Dispose();
            }
        }

        // 返回首页。
        private void backButton_Click(object sender, EventArgs e)
        {
            Program.StartWindow.Show();
            this.Hide();
        }
    }
}
