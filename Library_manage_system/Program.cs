using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_manage_system
{
    static class Program
    {
        public static StartForm StartWindow;
        public static ManagerLoginForm LoginWindow;
        public static ManagerForm ManagerWindow;
        public static ReaderForm ReaderWindow;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            StartWindow = new StartForm();
            LoginWindow = new ManagerLoginForm();
            // 创建管理员窗体时，其构造函数也会读取数据库。
            ManagerWindow = new ManagerForm();
            ReaderWindow = new ReaderForm();

            // 启动首页的消息循环，负责接收按钮点击和窗口事件。
            Application.Run(StartWindow);
        }
    }
}
