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
    public partial class ReaderForm : Form
    {
        // 当前识别登录的读者编号，借还查询据此限定记录归属。
        private string currentReaderId = "";

        // 初始化读者窗体，使用设计器中的固定列显示借阅记录。
        public ReaderForm()
        {
            InitializeComponent();
            BorrowRecords.AutoGenerateColumns = false;
            BorrowRecords.ReadOnly = true;
        }


        // 最小化读者窗体。
        private void Minibutton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // 退出整个程序。
        private void Closebutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 清除本次读者编号和记录，再返回首页等待下一次识别。
        private void BacktoStartbutton_Click(object sender, EventArgs e)
        {
            currentReaderId = "";
            txtBookId.Clear();
            // 清空上一位读者的列表，避免切换身份时残留旧数据显示。
            BorrowRecords.DataSource = null;
            Program.StartWindow.Show();
            this.Hide();
        }

        // 按识别得到的读者编号读取个人资料；返回true表示可以进入读者界面。
        public bool LoadReader(string readerId)
        {
            // 先清除旧身份；查询不到新读者时不会继续沿用上一位读者的编号。
            currentReaderId = "";
            txtBookId.Clear();
            bookTitleLabel.Text = "-";
            bookAuthorLabel.Text = "-";
            bookStatusLabel.Text = "-";
            // 清空上一位读者的列表，避免切换身份时残留旧数据显示。
            BorrowRecords.DataSource = null;

            readerIdLabel.Text = "-";
            readerNameLabel.Text = "-";
            readerClassLabel.Text = "-";

            bool success = false;

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Readers.Where(p => p.ReaderId == readerId);

            // Count确认查到记录后，才能用First取得第一条记录。
            if (q.Count() > 0)
            {
                Reader reader = q.First();

                currentReaderId = reader.ReaderId;

                readerIdLabel.Text = reader.ReaderId;
                readerNameLabel.Text = reader.ReaderName;
                readerClassLabel.Text = reader.ClassName;

                success = true;
            }
            else
            {
                MessageBox.Show("该读者资料不存在");
            }

            context.Dispose();

            if (success) LoadBorrowRecords();
            return success;
        }

        // 查询输入编号对应的图书，并根据未归还记录显示借阅状态。
        private void LoadBook()
        {

            string bookId = txtBookId.Text.Trim();

            bookTitleLabel.Text = "-";
            bookAuthorLabel.Text = "-";
            bookStatusLabel.Text = "-";

            if (bookId == "")
            {
                MessageBox.Show("请输入图书编号");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.Books.Where(p => p.BookId == bookId);

            if (q.Count() > 0)
            {
                Book book = q.First();

                bookTitleLabel.Text = book.BookTitle;
                bookAuthorLabel.Text = book.Author;

                var records = context.BorrowRecords.Where(
                    p => p.BookId == bookId && p.ReturnTime == null);

                if (records.Count() > 0)
                {
                    BorrowRecord record = records.First();

                    if (record.ReaderId == currentReaderId)
                    {
                        bookStatusLabel.Text = "你已借阅";
                    }
                    else
                    {
                        bookStatusLabel.Text = "已借出";
                    }
                }
                else
                {
                    bookStatusLabel.Text = "未借出";
                }
            }
            else
            {
                MessageBox.Show("没有找到这本图书");
            }

            context.Dispose();
        }
        #region 借阅记录

        // 点击查询按钮时加载图书资料。
        private void Searchbutton_Click(object sender, EventArgs e)
        {
            LoadBook();
        }

        // 只查询当前读者的历史记录，生成状态文字，再直接绑定下方列表。
        private void LoadBorrowRecords()
        {
            LibraryDataContext context = new LibraryDataContext();
            DateTime now = DateTime.Now;
            var q = from p in context.BorrowRecords
                    where p.ReaderId == currentReaderId
                    orderby p.BorrowTime descending, p.BorrowId descending
                    select new
                    {
                        p.BookId,
                        BookTitle = p.Book.BookTitle,
                        p.BorrowTime,
                        p.DueTime,
                        State = p.ReturnTime != null ? "已归还" :
                            (p.DueTime < now ? "已超期" : "借阅中")
                    };
            // 按指导书直接绑定；每次保存后用新的查询重新加载。
            // 按指导书直接绑定查询，因此这里不在绑定后立即释放context。
            BorrowRecords.DataSource = q;
        }

        // 点击历史记录行后，把图书编号填入查询框，供查询、归还或续借使用。
        private void BorrowRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtBookId.Text = Convert.ToString(
                BorrowRecords.Rows[e.RowIndex].Cells["bookNumber"].Value);
            LoadBook();
        }

        #endregion

        #region 借出归还续借

        // 检查图书和借阅上限后，按指导书的新增流程创建一条借阅记录。
        private void Borrowbutton_Click(object sender, EventArgs e)
        {
            string bookId = txtBookId.Text.Trim();

            if (currentReaderId == "")
            {
                MessageBox.Show("请先登录读者账号");
                return;
            }

            if (bookId == "")
            {
                MessageBox.Show("请输入图书编号");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var readers = context.Readers.Where(p => p.ReaderId == currentReaderId);
            var books = context.Books.Where(p => p.BookId == bookId);
            var settings = context.BorrowSettings.Where(p => p.SettingId == 1);
            var records = context.BorrowRecords.Where(
                p => p.BookId == bookId && p.ReturnTime == null);
            // 借阅上限只统计当前读者尚未归还的图书。
            var myRecords = context.BorrowRecords.Where(
                p => p.ReaderId == currentReaderId && p.ReturnTime == null);

            if (readers.Count() == 0)
            {
                MessageBox.Show("读者资料不存在，请重新登录");
            }
            else if (books.Count() == 0)
            {
                MessageBox.Show("没有找到这本图书");
            }
            else if (settings.Count() == 0)
            {
                MessageBox.Show("数据库中没有借阅设置");
            }
            else if (records.Count() > 0)
            {
                MessageBox.Show("这本图书已经借出");
            }
            else
            {
                BorrowSetting setting = settings.First();

                if (myRecords.Count() >= setting.MaxBorrowCount)
                {
                    MessageBox.Show("已达到借阅上限");
                }
                else
                {
                    DateTime borrowTime = DateTime.Now;

                    BorrowRecord record = new BorrowRecord();
                    record.ReaderId = currentReaderId;
                    record.BookId = bookId;
                    record.BorrowTime = borrowTime;
                    // 按借出时的借阅天数计算应还时间，并将结果保存到本条记录。
                    record.DueTime = borrowTime.AddDays(setting.BorrowDays);
                    record.ReturnTime = null;
                    record.RenewCount = 0;

                    try
                    {
                        context.BorrowRecords.InsertOnSubmit(record);
                        // 执行InsertOnSubmit登记的新增操作，提交成功后再刷新界面。
                        context.SubmitChanges();

                        // 保存后重新读取图书状态和借阅列表，使界面显示最新结果。
                        LoadBook();
                        LoadBorrowRecords();

                        MessageBox.Show("借出成功");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("借出失败：" + ex.Message);
                    }
                }
            }

            context.Dispose();
        }

        // 只查找当前读者自己的未归还记录，填写归还时间并保存。
        private void Returnbutton_Click(object sender, EventArgs e)
        {
            string bookId = txtBookId.Text.Trim();

            if (currentReaderId == "")
            {
                MessageBox.Show("请先登录读者账号");
                return;
            }

            if (bookId == "")
            {
                MessageBox.Show("请输入图书编号");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.BorrowRecords.Where(
                p => p.ReaderId == currentReaderId
                && p.BookId == bookId && p.ReturnTime == null);

            // Count确认查到记录后，才能用First取得第一条记录。
            if (q.Count() > 0)
            {
                BorrowRecord record = q.First();
                // 填写归还时间即结束借阅；保留这条记录用于历史查询。
                record.ReturnTime = DateTime.Now;

                try
                {
                    // 将前面对查询对象属性的修改真正提交到数据库。
                    context.SubmitChanges();

                    // 保存后重新读取图书状态和借阅列表，使界面显示最新结果。
                    LoadBook();
                    LoadBorrowRecords();

                    MessageBox.Show("归还成功");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("归还失败：" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("你没有这本图书的未归还记录");
            }

            context.Dispose();
        }

        // 只续借本人的未归还图书，检查超期和次数上限后延长原应还时间。
        private void Renewbutton_Click(object sender, EventArgs e)
        {
            string bookId = txtBookId.Text.Trim();

            if (currentReaderId == "")
            {
                MessageBox.Show("请先登录读者账号");
                return;
            }

            if (bookId == "")
            {
                MessageBox.Show("请输入图书编号");
                return;
            }

            LibraryDataContext context = new LibraryDataContext();

            var q = context.BorrowRecords.Where(
                p => p.ReaderId == currentReaderId
                && p.BookId == bookId && p.ReturnTime == null);
            var settings = context.BorrowSettings.Where(p => p.SettingId == 1);

            if (q.Count() == 0)
            {
                MessageBox.Show("你没有这本图书的未归还记录");
            }
            else if (settings.Count() == 0)
            {
                MessageBox.Show("数据库中没有借阅设置");
            }
            else
            {
                BorrowRecord record = q.First();
                BorrowSetting setting = settings.First();

                if (record.DueTime < DateTime.Now)
                {
                    MessageBox.Show("图书已超期，请先归还");
                }
                else if (record.RenewCount >= setting.MaxRenewCount)
                {
                    MessageBox.Show("已达到续借上限");
                }
                else
                {
                    // 从原应还时间向后延长，下一行同步增加已续借次数。
                    record.DueTime = record.DueTime.AddDays(setting.RenewDays);
                    record.RenewCount = record.RenewCount + 1;

                    try
                    {
                        // 将前面对查询对象属性的修改真正提交到数据库。
                        context.SubmitChanges();

                        // 保存后重新读取图书状态和借阅列表，使界面显示最新结果。
                        LoadBook();
                        LoadBorrowRecords();

                        MessageBox.Show("续借成功");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("续借失败：" + ex.Message);
                    }
                }
            }

            context.Dispose();
        }

        #endregion

    }
}
