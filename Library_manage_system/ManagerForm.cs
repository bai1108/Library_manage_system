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
using System.Data.SqlClient;

namespace Library_manage_system
{
    public partial class ManagerForm : Form
    {
        // 模板索引到读者编号和姓名的对应表，按加载顺序建立。
        public Dictionary<int, Dictionary<string, string>> userInfo =
    new Dictionary<int, Dictionary<string, string>>();

        DBService dbIris = DBService.getInstance(
            "Library_manage_system.Properties.Settings.LibraryManagementConnectionString");

        // 本次实际开始采集的读者编号，供异步到达的注册回调保存数据。
        private string enrollReaderId = "";
        // 传给SDK的数字编号，与学号分开使用，范围为1到999999。
        private int enrollSdkUserId = 0;
        // 表示正在采集，用于阻止重复启动和处理已取消采集的回调。
        private bool irisRegistering = false;
        // 记录本次左右眼模板是否已成功保存。
        private bool leftSaved = false;
        private bool rightSaved = false;

        // 在虹膜列表中点击选中的读者编号，与查询框输入值分开保存。
        private string selectedIrisReaderId = "";
        // 当前窗体的设备连接状态，决定按钮执行连接还是断开。
        private bool irisConnected = false;

        // 初始化管理员界面，读取列表、借阅设置和统计数据。
        public ManagerForm()
        {
            InitializeComponent();

            readersGrid.AutoGenerateColumns = false;
            readersGrid.ReadOnly = true;

            booksGrid.AutoGenerateColumns = false;
            booksGrid.ReadOnly = true;

            administratorsGrid.AutoGenerateColumns = false;
            administratorsGrid.ReadOnly = true;

            irisReadersGrid.AutoGenerateColumns = false;
            irisReadersGrid.ReadOnly = true;

            LoadReaders();
            LoadBooks();
            LoadBorrowSettings();
            LoadAdministrators();
            LoadIrisReaders();
            LoadBorrowQuery("", DateTime.Today, DateTime.Today, false);
        }

        private void minimizeButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            DisconnectIris();
            Program.StartWindow.Show();
            this.Hide();
        }

    #region 读者管理

        // 查询全部读者，按关联虹膜记录生成状态文字，再直接绑定表格。
        private void LoadReaders()
        {
            LibraryDataContext context = new LibraryDataContext();

            var q = from p in context.Readers
                    select new
                    {
                        p.ReaderId,
                        p.ReaderName,
                        p.ClassName,
                        IrisState = p.ReaderIri == null ? "未注册" : "已注册"
                    };

            readersGrid.DataSource = q;
        }


        // 新增读者，检查编号后保存读者资料。
        private void newReaderButton_Click(object sender, EventArgs e)
        {
            string readerId = newReaderIdTextBox.Text.Trim();
            string readerName = newReaderNameTextBox.Text.Trim();
            string className = newReaderClassTextBox.Text.Trim();

            if (readerId == "" || readerName == "" || className == "")
            {
                MessageBox.Show("请完整填写编号、姓名和班级");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Readers.Where(p => p.ReaderId == readerId);

            if (q.Count() > 0)
            {
                MessageBox.Show("该读者编号已经存在");
            }
            else
            {
                Reader reader = new Reader();

                reader.ReaderId = readerId;
                reader.ReaderName = readerName;
                reader.ClassName = className;


                context.Readers.InsertOnSubmit(reader);
                // 执行InsertOnSubmit登记的新增操作，提交成功后再刷新界面。
                context.SubmitChanges();

                LoadReaders();

                MessageBox.Show("新增读者成功");
            }

            context.Dispose();
        }

        // 将选中行的编号、姓名和班级显示到编辑框。
        private void readersGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = readersGrid.Rows[e.RowIndex];

            readerIdTextBox.Text = row.Cells["Column1"].Value.ToString();
            readerNameTextBox.Text = row.Cells["Column2"].Value.ToString();
            departmentTextBox.Text = row.Cells["Column3"].Value.ToString();
        }

        // 按编号查询读者，修改姓名和班级，再提交数据库。
        private void saveReaderButton_Click(object sender, EventArgs e)
        {

            string readerId = readerIdTextBox.Text.Trim();
            string readerName = readerNameTextBox.Text.Trim();
            string className = departmentTextBox.Text.Trim();

            if (readerId == "")
            {
                MessageBox.Show("请先从列表中选择读者");
                return;
            }

            if (readerName == "" || className == "")
            {
                MessageBox.Show("姓名和班级不能为空");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Readers.Where(p => p.ReaderId == readerId);

            if (q.Count() > 0)
            {
                Reader reader = q.First();

                reader.ReaderName = readerName;
                reader.ClassName = className;

                // 将前面对查询对象属性的修改真正提交到数据库。
                context.SubmitChanges();

                LoadReaders();

                MessageBox.Show("修改成功");
            }
            else
            {
                MessageBox.Show("该读者不存在，请刷新列表");
                LoadReaders();
            }

            context.Dispose();
        }

        // 保护借阅历史：有借阅记录时阻止删除，否则删除虹膜和读者资料。
        private void deleteReaderButton_Click(object sender, EventArgs e)
        {

            string readerId = readerIdTextBox.Text.Trim();

            if (readerId == "")
            {
                MessageBox.Show("请先从列表中选择读者");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Readers.Where(p => p.ReaderId == readerId);

            var records = context.BorrowRecords.Where(
                p => p.ReaderId == readerId);

            if (q.Count() == 0)
            {
                MessageBox.Show("该读者不存在");
            }
            else if (records.Count() > 0)
            {
                MessageBox.Show("该读者有借阅记录，不能删除");
            }
            else
            {
                DialogResult result = MessageBox.Show(
                    "确定删除该读者及其虹膜信息吗？",
                    "删除确认",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    var iris = context.ReaderIris.Where(
                        p => p.ReaderId == readerId);

                    context.ReaderIris.DeleteAllOnSubmit(iris);
                    context.Readers.DeleteAllOnSubmit(q);

                    // 执行DeleteAllOnSubmit登记的删除操作。
                    context.SubmitChanges();

                    readerIdTextBox.Clear();
                    readerNameTextBox.Clear();
                    departmentTextBox.Clear();

                    LoadReaders();

                    MessageBox.Show("删除成功");
                }
            }

            context.Dispose();
        }

        #endregion

    #region 虹膜注册
        // 沿用指导书的DataTable、for循环和GCHandle，将已有模板加载给SDK。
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
                    (int)hin.AddrOfPinnedObject(), count);
                if (res != count)
                    throw new InvalidOperationException("虹膜模板加载失败，返回值：" + res);
            }
            finally
            {
                hin.Free();
            }
        }


        
        // 设备已连接时执行断开，否则初始化设备并加载模板。
        private void connectDeviceButton_Click(object sender, EventArgs e)
        {
            if (irisConnected)
            {
                DisconnectIris();
                return;
            }
            try
            {
                int res = this.axIrisingFramework1.ModuleLoad(220);
                if (res != 0 && res != 1)
                {
                    if (res == -1) MessageBox.Show("未连接虹膜设备，请检查USB连接");
                    else if (res == -2) MessageBox.Show("虹膜识别框架未激活");
                    else MessageBox.Show("设备初始化失败，返回值：" + res);
                    return;
                }
                irisConnected = true;
                InitUserInfo();
                connectDeviceButton.Text = "断开设备";
            }
            catch (Exception ex)
            {
                DisconnectIris();
                MessageBox.Show("连接设备失败：" + ex.Message);
            }
        }

        // 隐藏窗体不会触发FormClosing，所以也在VisibleChanged中释放设备。
        // 取消本次采集状态，清空模板索引，并尝试停止和卸载设备。
        private void DisconnectIris()
        {
            // 保存断开前状态，后面据此决定是否调用SDK停止和卸载函数。
            bool connected = irisConnected;
            irisConnected = false;
            connectDeviceButton.Text = "连接设备";
            userInfo.Clear();
            SetRegistrationBusy(false);
            enrollReaderId = "";
            enrollSdkUserId = 0;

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

        // 管理员窗体被隐藏时也断开设备，供首页重新连接。
        private void ManagerForm_VisibleChanged(object sender, EventArgs e)
        {
            if (!this.Visible) DisconnectIris();
        }


        // 在虹膜注册页显示读者及其注册状态。
        private void LoadIrisReaders()
        {
            LibraryDataContext context = new LibraryDataContext();

            var q = from p in context.Readers
                    select new
                    {
                        p.ReaderId,
                        p.ReaderName,
                        IrisState = p.ReaderIri == null ? "未注册" : "已注册"
                    };

            irisReadersGrid.DataSource = q;
        }

        // 点击查询结果行后，才确定本次要注册的读者。
        private void irisReadersGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = irisReadersGrid.Rows[e.RowIndex];

            selectedIrisReaderId = Convert.ToString(
                row.Cells["ReaderNumber"].Value);

            selectedReaderIdLabel.Text = selectedIrisReaderId;

            selectedReaderNameLabel.Text = Convert.ToString(
                row.Cells["ReaderName"].Value);
        }
        // 按编号筛选列表；查询本身不自动选择注册对象。
        private void searchIrisReaderButton_Click(object sender, EventArgs e)
        {
            string readerId = irisReaderIdTextBox.Text.Trim();

            selectedIrisReaderId = "";
            selectedReaderIdLabel.Text = "—";
            selectedReaderNameLabel.Text = "—";

            if (readerId == "")
            {
                LoadIrisReaders();
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = from p in context.Readers
                    where p.ReaderId == readerId
                    select new
                    {
                        p.ReaderId,
                        p.ReaderName,
                        IrisState = p.ReaderIri == null ? "未注册" : "已注册"
                    };

            irisReadersGrid.DataSource = q;
        }
        // 关闭管理员窗体时释放设备。
        private void ManagerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DisconnectIris();
        }

        // 为选中读者分配SDK编号，再按指导书调用Enroll启动双眼注册。
        private void startRegistrationButton_Click(object sender, EventArgs e)
        {
            if (irisRegistering) return;

            if (!irisConnected)
            {
                MessageBox.Show("请先连接设备");
                return;
            }

            if (selectedIrisReaderId.Length > 0)
            {
                DataTable old = dbIris.GetDataTableBySql(
                    "SELECT ReaderId FROM dbo.ReaderIris WHERE ReaderId=@ReaderId",
                    new SqlParameter[] { new SqlParameter("@ReaderId", selectedIrisReaderId) });
                if (old.Rows.Count > 0)
                {
                    MessageBox.Show("该读者已有虹膜信息，需要重新注册时请先删除虹膜");
                    return;
                }
                // 适配你的数据库：取得下一个SDK注册编号
                string sql = "SELECT ISNULL(MAX(SdkUserId), 0) + 1 AS NextId "
                           + "FROM dbo.ReaderIris";

                DataTable dt = dbIris.GetDataTableBySql(sql);

                int enrollUser = Convert.ToInt32(dt.Rows[0]["NextId"]);
                if (enrollUser < 1 || enrollUser > 999999)
                {
                    MessageBox.Show("SDK注册编号超出范围");
                    return;
                }

                // 记录本次注册对象，供回调函数使用
                enrollReaderId = selectedIrisReaderId;
                enrollSdkUserId = enrollUser;

                // 指导书中的启动注册调用
                try
                {
                    this.axIrisingFramework1.IdentifyStop();
                    InitUserInfo();
                    this.axIrisingFramework1.ModulePropSet(1, 0);
                    leftSaved = false;
                    rightSaved = false;
                    SetRegistrationBusy(true);

                    int res = this.axIrisingFramework1.Enroll(enrollUser);//启动注册

                    if (res != 0)
                    {
                        SetRegistrationBusy(false);
                        MessageBox.Show("启动注册失败，返回值：" + res);
                    }
                }
                catch (Exception ex)
                {
                    SetRegistrationBusy(false);
                    MessageBox.Show("启动注册失败：" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("请先点击列表中的读者");
            }
        }

        // 指导书的注册回调：解析状态、复制模板，并按左右眼保存对应列。
        private void OnEnroll(object sender, AxIRISINGFRAMEWORKLib._DIrisingFrameworkEvents_EnrollStateCallbackEvent e)
        {
            if (!irisRegistering) return;
            long irisLength = this.axIrisingFramework1.IRISCODELENGTH;
            long irisCode = e.irisCode;
            long irisImage = e.irisImage;
            long enrollUser = e.enrollUser;
            long responseState = e.responseState;

            // ResponseState高16位是眼别：0为左眼，1为右眼；65536等于2的16次方。
            long camIndex = responseState / 65536;
            responseState = responseState % 65536;

            // 剩余低16位中的高8位表示是否重复注册，低8位表示质量或失败状态。
            long enrollIndex = responseState / 256;
            responseState = responseState % 256;

            if (enrollUser < 0)
            {
                SetRegistrationBusy(false);
                return;
            }
            else if (enrollIndex > 0)
            {
                SetRegistrationBusy(false);
                MessageBox.Show("该虹膜已经注册过");
                return;
            }

            if (responseState <= 50)
            {
                SetRegistrationBusy(false);
                MessageBox.Show("采集失败或超时，请重新采集");
                return;
            }


            if (irisCode == 0 || irisLength <= 0)
            {
                SetRegistrationBusy(false);
                MessageBox.Show("SDK返回的模板地址或长度无效");
                return;
            }

            unsafe
            {
                // irisCode是SDK内存地址，下面逐字节复制内容；数据库保存的是复制后的数组。
                byte* irisCodePtr = (byte*)irisCode;

                byte[] irisArr = new byte[irisLength];

                for (int i = 0; i < irisLength; i++)
                {
                    irisArr[i] = irisCodePtr[i];
                }

                if (enrollReaderId == "" || enrollUser != enrollSdkUserId)
                {
                    SetRegistrationBusy(false);
                    MessageBox.Show("本次注册编号不一致，不能保存");
                    return;
                }

                // 本项目一名读者一条虹膜记录，按眼别更新LeftIrisCode或RightIrisCode。
                string eyeColumn = "";

                if (camIndex == 0)
                {
                    eyeColumn = "LeftIrisCode";
                }
                else if (camIndex == 1)
                {
                    eyeColumn = "RightIrisCode";
                }
                else
                {
                    SetRegistrationBusy(false);
                    MessageBox.Show("眼别不正确，不能保存");
                    return;
                }

                string sqlString = "SELECT ReaderId FROM dbo.ReaderIris "
                                 + "WHERE ReaderId = @ReaderId";

                SqlParameter[] paras = new SqlParameter[]
                {
                         new SqlParameter("@ReaderId", enrollReaderId)
                };

                DataTable dt = dbIris.GetDataTableBySql(sqlString, paras);

                // 没有记录时新增；另一只眼回调时更新同一行，避免重复插入主键。
                if (dt.Rows.Count == 0)
                {
                    sqlString = "INSERT INTO dbo.ReaderIris "
                              + "(ReaderId, SdkUserId, " + eyeColumn + ", RegisteredAt) "
                              + "VALUES (@ReaderId, @SdkUserId, @IrisCode, @RegisteredAt)";
                }
                else
                {
                    sqlString = "UPDATE dbo.ReaderIris "
                              + "SET " + eyeColumn + " = @IrisCode, "
                              + "RegisteredAt = @RegisteredAt "
                              + "WHERE ReaderId = @ReaderId "
                              + "AND SdkUserId = @SdkUserId";
                }

                paras = new SqlParameter[]
                {
                        new SqlParameter("@ReaderId", enrollReaderId),
                        new SqlParameter("@SdkUserId", enrollSdkUserId),
                        new SqlParameter("@IrisCode", irisArr),
                        new SqlParameter("@RegisteredAt", DateTime.Now)
                };

                int result = dbIris.ExecuteSql(sqlString, paras);//把注册好的模板保存到数据库

                if (result <= 0)
                {
                    SetRegistrationBusy(false);
                    MessageBox.Show("虹膜模板保存失败，请检查读者和注册编号");
                    return;
                }

                if (camIndex == 0) leftSaved = true;
                if (camIndex == 1) rightSaved = true;
                if (leftSaved && rightSaved) SetRegistrationBusy(false);
                InitUserInfo();
                LoadReaders();
                LoadIrisReaders();
            }
        }

        // 采集中锁定注册对象，避免重复启动；断开按钮仍可用于中止采集。
        private void SetRegistrationBusy(bool busy)
        {
            irisRegistering = busy;
            startRegistrationButton.Enabled = !busy;
            // 注册过程中也可点击“断开设备”中止采集。
            connectDeviceButton.Enabled = true;
            deleteIrisButton.Enabled = !busy;
            irisReadersGrid.Enabled = !busy;
            irisReaderIdTextBox.Enabled = !busy;
            searchIrisReaderButton.Enabled = !busy;
            readerManagementPage.Enabled = !busy;
        }

        // 只删除当前读者的虹膜记录，并刷新列表与已连接设备的模板库。
        private void deleteIrisButton_Click(object sender, EventArgs e)
        {

            if (selectedIrisReaderId == "")
            {
                MessageBox.Show("请先点击列表中的读者");
                return;
            }

            DialogResult result = MessageBox.Show(
                "确定删除该读者的虹膜信息吗？",
                "删除确认",
                MessageBoxButtons.YesNo);

            if (result != DialogResult.Yes)
            {
                return;
            }

            string sql = "DELETE FROM dbo.ReaderIris "
                       + "WHERE ReaderId = @ReaderId";

            SqlParameter[] paras = new SqlParameter[]
            {
        new SqlParameter("@ReaderId", selectedIrisReaderId)
            };

            int count = dbIris.ExecuteSql(sql, paras);

            if (count > 0)
            {
                // 清空本次注册对象，防止尚未处理的采集结果重新入库
                enrollReaderId = "";
                enrollSdkUserId = 0;

                LoadReaders();
                LoadIrisReaders();

                if (irisConnected)
                {
                    this.axIrisingFramework1.IdentifyStop();
                    InitUserInfo();
                }

                MessageBox.Show("虹膜信息删除成功");
            }
            else
            {
                MessageBox.Show("未删除数据，请检查虹膜记录或数据库连接");
            }
        }

        #endregion

    #region 图书管理

        // 按指导书直接把图书查询结果绑定到现有表格列。
        private void LoadBooks()
        {
            LibraryDataContext context = new LibraryDataContext();

            var q = context.Books;

            booksGrid.DataSource = q;
        }

        //新增图书
        // 图书编号唯一；一个编号对应一本实体书，填写资料后新增入库。
        private void addBookButton_Click(object sender, EventArgs e)
        {

            string bookId = newBookIdTextBox.Text.Trim();
            string bookTitle = newBookTitleTextBox.Text.Trim();
            string author = newBookAuthorTextBox.Text.Trim();
            string publisher = newBookPublisherTextBox.Text.Trim();
            string location = newBookLocationTextBox.Text.Trim();

            if (bookId == "" || bookTitle == "")
            {
                MessageBox.Show("请填写图书编号和书名");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Books.Where(p => p.BookId == bookId);

            if (q.Count() > 0)
            {
                MessageBox.Show("该图书编号已经存在");
            }
            else
            {
                Book book = new Book();

                book.BookId = bookId;
                book.BookTitle = bookTitle;
                book.Author = author;
                book.Publisher = publisher;
                book.Location = location;

                context.Books.InsertOnSubmit(book);
                // 执行InsertOnSubmit登记的新增操作，提交成功后再刷新界面。
                context.SubmitChanges();

                LoadBooks();

                MessageBox.Show("新增图书成功");
            }

            context.Dispose();
        }

        // 将选中的图书资料填写到右侧编辑框。
        private void booksGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = booksGrid.Rows[e.RowIndex];

            isbnTextBox.Text = Convert.ToString(row.Cells["Column5"].Value);
            bookTitleTextBox.Text = Convert.ToString(row.Cells["Column6"].Value);
            authorTextBox.Text = Convert.ToString(row.Cells["Column7"].Value);
            publisherTextBox.Text = Convert.ToString(row.Cells["Column8"].Value);
            LocationTextBox.Text = Convert.ToString(row.Cells["Column9"].Value);
        }

        // 保留图书编号，更新书名、作者、出版社和馆藏位置。
        private void saveBookButton_Click(object sender, EventArgs e)
        {
            string bookId = isbnTextBox.Text.Trim();
            string bookTitle = bookTitleTextBox.Text.Trim();
            string author = authorTextBox.Text.Trim();
            string publisher = publisherTextBox.Text.Trim();
            string location = LocationTextBox.Text.Trim();

            if (bookId == "")
            {
                MessageBox.Show("请先从列表中选择图书");
                return;
            }

            if (bookTitle == "")
            {
                MessageBox.Show("书名不能为空");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Books.Where(p => p.BookId == bookId);

            if (q.Count() > 0)
            {
                Book book = q.First();

                book.BookTitle = bookTitle;
                book.Author = author;
                book.Publisher = publisher;
                book.Location = location;

                // 将前面对查询对象属性的修改真正提交到数据库。
                context.SubmitChanges();

                LoadBooks();

                MessageBox.Show("修改成功");
            }
            else
            {
                MessageBox.Show("该图书不存在");
                LoadBooks();
            }

            context.Dispose();
        }


        // 已有借阅历史的图书保留，避免删除历史记录所需的关联资料。
        private void deleteBookButton_Click(object sender, EventArgs e)
        {
            string bookId = isbnTextBox.Text.Trim();

            if (bookId == "")
            {
                MessageBox.Show("请先从列表中选择图书");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Books.Where(p => p.BookId == bookId);

            var records = context.BorrowRecords.Where(
                p => p.BookId == bookId);

            if (q.Count() == 0)
            {
                MessageBox.Show("该图书不存在");
            }
            else if (records.Count() > 0)
            {
                MessageBox.Show("该图书有借阅记录，不能删除");
            }
            else
            {
                DialogResult result = MessageBox.Show(
                    "确定删除这本图书吗？",
                    "删除确认",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    context.Books.DeleteAllOnSubmit(q);
                    // 执行DeleteAllOnSubmit登记的删除操作。
                    context.SubmitChanges();

                    isbnTextBox.Clear();
                    bookTitleTextBox.Clear();
                    authorTextBox.Clear();
                    publisherTextBox.Clear();
                    LocationTextBox.Clear();

                    LoadBooks();

                    MessageBox.Show("删除成功");
                }
            }

            context.Dispose();
        }


        // 按图书编号精确查询；输入为空时恢复全部图书。
        private void searchBooksButton_Click_1(object sender, EventArgs e)
        {

            string bookId = isbnFilter.Text.Trim();

            if (bookId == "")
            {
                LoadBooks();
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Books.Where(p => p.BookId == bookId);

            booksGrid.DataSource = q;
        }
        #endregion

    #region 借阅查询

        // 管理员登录后重新读取界面数据，显示其他操作产生的最新记录。
        public void RefreshData()
        {
            LoadReaders();
            LoadBooks();
            LoadIrisReaders();
            LoadBorrowSettings();
            LoadAdministrators();
            LoadBorrowQuery("", DateTime.Today, DateTime.Today, false);
        }

        // 日期查询按借出日期筛选；统计值针对列表中的这些借阅记录。
        // 按读者或借出日期筛选记录，并统计当前结果中的借阅、已还、续借和超期数量。
        private void LoadBorrowQuery(string readerId, DateTime start, DateTime end, bool byDate)
        {
            LibraryDataContext context = new LibraryDataContext();
            DateTime now = DateTime.Now;
            var records = context.BorrowRecords.Where(
                p => readerId == "" || p.ReaderId == readerId);
            // 两个查询按钮分别按读者或借出日期查询；日期条件启用时才追加范围筛选。
            if (byDate)
            {
                records = records.Where(p => p.BorrowTime >= start && p.BorrowTime < end);
            }

            metricTitle0.Text = "借阅次数";
            metricTitle1.Text = "其中已还";
            metricTitle2.Text = "累计续借";
            metricTitle3.Text = "当前超期";
            metricValue0.Text = records.Count().ToString();
            metricValue1.Text = records.Where(p => p.ReturnTime != null).Count().ToString();
            metricValue2.Text = "0";
            if (records.Count() > 0)
                // 累计续借是当前结果中每条借阅记录续借次数之和，不是按续借发生日期统计。
                metricValue2.Text = records.Sum(p => p.RenewCount).ToString();
            metricValue3.Text = records.Where(
                p => p.ReturnTime == null && p.DueTime < now).Count().ToString();

            var q = from p in records
                    orderby p.BorrowTime descending, p.BorrowId descending
                    select new
                    {
                        读者编号 = p.ReaderId,
                        姓名 = p.Reader.ReaderName,
                        图书编号 = p.BookId,
                        书名 = p.Book.BookTitle,
                        借出时间 = p.BorrowTime,
                        应还时间 = p.DueTime,
                        归还时间 = p.ReturnTime,
                        续借次数 = p.RenewCount,
                        状态 = p.ReturnTime != null ? "已归还" :
                            (p.DueTime < now ? "已超期" : "借阅中")
                    };
            borrowRecordsGrid.ReadOnly = true;
            borrowRecordsGrid.AllowUserToAddRows = false;
            borrowRecordsGrid.DataSource = q;
        }

        // 按读者编号查询借阅历史，编号为空时显示全部读者。
        private void searchBorrowByReaderButton_Click(object sender, EventArgs e)
        {
            statListTitle.Text = "按读者查询的借阅记录";
            LoadBorrowQuery(statReaderId.Text.Trim(), DateTime.Today, DateTime.Today, false);
        }

        // 按借出日期查询，包含开始日期和结束日期当天。
        private void searchBorrowByDateButton_Click(object sender, EventArgs e)
        {
            DateTime start = startDatePicker.Value.Date;
            DateTime end = endDatePicker.Value.Date;
            if (start > end)
            {
                MessageBox.Show("开始日期不能晚于结束日期");
                return;
            }
            statListTitle.Text = "按借出日期查询的记录";
            // 结束日期加一天并使用小于比较，包含结束当天的全部时刻。
            LoadBorrowQuery("", start, end.AddDays(1), true);
        }

        #endregion

    #region 系统设置
        // 读取编号为1的全局设置，显示到四个数字输入框。
        private void LoadBorrowSettings()
        {
            LibraryDataContext context = new LibraryDataContext();

            var q = context.BorrowSettings.Where(p => p.SettingId == 1);

            if (q.Count() > 0)
            {
                BorrowSetting setting = q.First();

                maxBooksNumeric.Value = setting.MaxBorrowCount;
                loanDaysNumeric.Value = setting.BorrowDays;
                renewCountNumeric.Value = setting.MaxRenewCount;
                renewDaysNumeric.Value = setting.RenewDays;
            }
            else
            {
                MessageBox.Show("数据库中没有借阅设置");
            }

            context.Dispose();
        }


        // 更新同一条全局设置，后续借阅或续借使用这些数值。
        private void saveBorrowSettingsButton_Click(object sender, EventArgs e)
        {
            LibraryDataContext context = new LibraryDataContext();

            var q = context.BorrowSettings.Where(p => p.SettingId == 1);

            if (q.Count() > 0)
            {
                BorrowSetting setting = q.First();

                setting.MaxBorrowCount = Convert.ToInt32(maxBooksNumeric.Value);
                setting.BorrowDays = Convert.ToInt32(loanDaysNumeric.Value);
                setting.MaxRenewCount = Convert.ToInt32(renewCountNumeric.Value);
                setting.RenewDays = Convert.ToInt32(renewDaysNumeric.Value);

                // 将前面对查询对象属性的修改真正提交到数据库。
                context.SubmitChanges();

                MessageBox.Show("借阅设置保存成功");
            }
            else
            {
                MessageBox.Show("数据库中没有借阅设置");
            }

            context.Dispose();
        }
        // 按现有设计显示管理员账号资料；管理员增删功能暂未实现。
        private void LoadAdministrators()
        {
            LibraryDataContext context = new LibraryDataContext();

            var q = context.Administrators;

            administratorsGrid.DataSource = q;
        }




        #endregion

    }
}
