namespace Library_manage_system
{
    partial class ReaderForm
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
            this.toppanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.Minibutton = new System.Windows.Forms.Button();
            this.Closebutton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.readerClassLabel = new System.Windows.Forms.Label();
            this.readerNameLabel = new System.Windows.Forms.Label();
            this.readerIdLabel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BacktoStartbutton = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label13 = new System.Windows.Forms.Label();
            this.Returnbutton = new System.Windows.Forms.Button();
            this.Borrowbutton = new System.Windows.Forms.Button();
            this.Renewbutton = new System.Windows.Forms.Button();
            this.txtBookId = new System.Windows.Forms.TextBox();
            this.bookStatusLabel = new System.Windows.Forms.Label();
            this.bookAuthorLabel = new System.Windows.Forms.Label();
            this.bookTitleLabel = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Searchbutton = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.BorrowRecords = new System.Windows.Forms.DataGridView();
            this.bookNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BorrowTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ToReturnTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BookState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.toppanel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BorrowRecords)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toppanel
            // 
            this.toppanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(229)))));
            this.toppanel.Controls.Add(this.label1);
            this.toppanel.Controls.Add(this.Minibutton);
            this.toppanel.Controls.Add(this.Closebutton);
            this.toppanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toppanel.Location = new System.Drawing.Point(0, 0);
            this.toppanel.Name = "toppanel";
            this.toppanel.Size = new System.Drawing.Size(1200, 64);
            this.toppanel.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label1.Location = new System.Drawing.Point(26, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 31);
            this.label1.TabIndex = 2;
            this.label1.Text = "读者界面";
            // 
            // Minibutton
            // 
            this.Minibutton.FlatAppearance.BorderSize = 0;
            this.Minibutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Minibutton.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.Minibutton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.Minibutton.Location = new System.Drawing.Point(1069, 16);
            this.Minibutton.Name = "Minibutton";
            this.Minibutton.Size = new System.Drawing.Size(44, 36);
            this.Minibutton.TabIndex = 1;
            this.Minibutton.Text = "−";
            this.Minibutton.UseVisualStyleBackColor = true;
            this.Minibutton.Click += new System.EventHandler(this.Minibutton_Click);
            // 
            // Closebutton
            // 
            this.Closebutton.FlatAppearance.BorderSize = 0;
            this.Closebutton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(228)))), ((int)(((byte)(228)))));
            this.Closebutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Closebutton.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.Closebutton.Location = new System.Drawing.Point(1128, 16);
            this.Closebutton.Name = "Closebutton";
            this.Closebutton.Size = new System.Drawing.Size(44, 36);
            this.Closebutton.TabIndex = 0;
            this.Closebutton.Text = "×";
            this.Closebutton.UseVisualStyleBackColor = true;
            this.Closebutton.Click += new System.EventHandler(this.Closebutton_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(243)))), ((int)(((byte)(237)))));
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.readerClassLabel);
            this.panel1.Controls.Add(this.readerNameLabel);
            this.panel1.Controls.Add(this.readerIdLabel);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.BacktoStartbutton);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.panel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.panel1.Location = new System.Drawing.Point(15, 15);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(264, 606);
            this.panel1.TabIndex = 2;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.label12.Location = new System.Drawing.Point(62, 48);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(74, 22);
            this.label12.TabIndex = 14;
            this.label12.Text = "读者信息";
            // 
            // readerClassLabel
            // 
            this.readerClassLabel.AutoSize = true;
            this.readerClassLabel.Location = new System.Drawing.Point(149, 230);
            this.readerClassLabel.Name = "readerClassLabel";
            this.readerClassLabel.Size = new System.Drawing.Size(15, 20);
            this.readerClassLabel.TabIndex = 13;
            this.readerClassLabel.Text = "-";
            // 
            // readerNameLabel
            // 
            this.readerNameLabel.AutoSize = true;
            this.readerNameLabel.Location = new System.Drawing.Point(149, 164);
            this.readerNameLabel.Name = "readerNameLabel";
            this.readerNameLabel.Size = new System.Drawing.Size(15, 20);
            this.readerNameLabel.TabIndex = 12;
            this.readerNameLabel.Text = "-";
            // 
            // readerIdLabel
            // 
            this.readerIdLabel.AutoSize = true;
            this.readerIdLabel.Location = new System.Drawing.Point(149, 103);
            this.readerIdLabel.Name = "readerIdLabel";
            this.readerIdLabel.Size = new System.Drawing.Size(15, 20);
            this.readerIdLabel.TabIndex = 11;
            this.readerIdLabel.Text = "-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(29, 230);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "班级";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(29, 164);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "姓名";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "学号";
            // 
            // BacktoStartbutton
            // 
            this.BacktoStartbutton.BackColor = System.Drawing.Color.White;
            this.BacktoStartbutton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.BacktoStartbutton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.BacktoStartbutton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(229)))));
            this.BacktoStartbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BacktoStartbutton.Location = new System.Drawing.Point(42, 548);
            this.BacktoStartbutton.Name = "BacktoStartbutton";
            this.BacktoStartbutton.Size = new System.Drawing.Size(180, 38);
            this.BacktoStartbutton.TabIndex = 7;
            this.BacktoStartbutton.Text = "返回首页";
            this.BacktoStartbutton.UseVisualStyleBackColor = false;
            this.BacktoStartbutton.Click += new System.EventHandler(this.BacktoStartbutton_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel3, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.tableLayoutPanel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.tableLayoutPanel2.Location = new System.Drawing.Point(285, 15);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(900, 606);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.Returnbutton);
            this.panel2.Controls.Add(this.Borrowbutton);
            this.panel2.Controls.Add(this.Renewbutton);
            this.panel2.Controls.Add(this.txtBookId);
            this.panel2.Controls.Add(this.bookStatusLabel);
            this.panel2.Controls.Add(this.bookAuthorLabel);
            this.panel2.Controls.Add(this.bookTitleLabel);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.Searchbutton);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(894, 145);
            this.panel2.TabIndex = 2;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(16, 4);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(122, 22);
            this.label13.TabIndex = 33;
            this.label13.Text = "图书查询与借还";
            // 
            // Returnbutton
            // 
            this.Returnbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(229)))));
            this.Returnbutton.FlatAppearance.BorderSize = 0;
            this.Returnbutton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.Returnbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Returnbutton.Location = new System.Drawing.Point(260, 108);
            this.Returnbutton.Name = "Returnbutton";
            this.Returnbutton.Size = new System.Drawing.Size(110, 34);
            this.Returnbutton.TabIndex = 32;
            this.Returnbutton.Text = "归还";
            this.Returnbutton.UseVisualStyleBackColor = false;
            this.Returnbutton.Click += new System.EventHandler(this.Returnbutton_Click);
            // 
            // Borrowbutton
            // 
            this.Borrowbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.Borrowbutton.FlatAppearance.BorderSize = 0;
            this.Borrowbutton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(105)))), ((int)(((byte)(75)))));
            this.Borrowbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Borrowbutton.ForeColor = System.Drawing.Color.White;
            this.Borrowbutton.Location = new System.Drawing.Point(116, 108);
            this.Borrowbutton.Name = "Borrowbutton";
            this.Borrowbutton.Size = new System.Drawing.Size(110, 34);
            this.Borrowbutton.TabIndex = 31;
            this.Borrowbutton.Text = "借出";
            this.Borrowbutton.UseVisualStyleBackColor = false;
            this.Borrowbutton.Click += new System.EventHandler(this.Borrowbutton_Click);
            this.Renewbutton.BackColor = this.Returnbutton.BackColor;
            this.Renewbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Renewbutton.Location = new System.Drawing.Point(404, 108);
            this.Renewbutton.Size = new System.Drawing.Size(110, 34);
            this.Renewbutton.Name = "Renewbutton";
            this.Renewbutton.Text = "续借";
            this.Renewbutton.Click += new System.EventHandler(this.Renewbutton_Click);
            // 
            // txtBookId
            // 
            this.txtBookId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBookId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.txtBookId.Location = new System.Drawing.Point(171, 38);
            this.txtBookId.Name = "txtBookId";
            this.txtBookId.Size = new System.Drawing.Size(240, 27);
            this.txtBookId.TabIndex = 30;
            // 
            // bookStatusLabel
            // 
            this.bookStatusLabel.AutoSize = true;
            this.bookStatusLabel.Location = new System.Drawing.Point(576, 73);
            this.bookStatusLabel.Name = "bookStatusLabel";
            this.bookStatusLabel.Size = new System.Drawing.Size(15, 20);
            this.bookStatusLabel.TabIndex = 29;
            this.bookStatusLabel.Text = "-";
            // 
            // bookAuthorLabel
            // 
            this.bookAuthorLabel.AutoSize = true;
            this.bookAuthorLabel.Location = new System.Drawing.Point(329, 73);
            this.bookAuthorLabel.Name = "bookAuthorLabel";
            this.bookAuthorLabel.Size = new System.Drawing.Size(15, 20);
            this.bookAuthorLabel.TabIndex = 28;
            this.bookAuthorLabel.Text = "-";
            // 
            // bookTitleLabel
            // 
            this.bookTitleLabel.AutoSize = true;
            this.bookTitleLabel.Location = new System.Drawing.Point(123, 73);
            this.bookTitleLabel.Name = "bookTitleLabel";
            this.bookTitleLabel.Size = new System.Drawing.Size(15, 20);
            this.bookTitleLabel.TabIndex = 27;
            this.bookTitleLabel.Text = "-";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(442, 73);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(84, 20);
            this.label8.TabIndex = 26;
            this.label8.Text = "借阅状态：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(224, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 20);
            this.label7.TabIndex = 25;
            this.label7.Text = "作者：";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(37, 73);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 20);
            this.label6.TabIndex = 24;
            this.label6.Text = "书名：";
            // 
            // Searchbutton
            // 
            this.Searchbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.Searchbutton.FlatAppearance.BorderSize = 0;
            this.Searchbutton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(105)))), ((int)(((byte)(75)))));
            this.Searchbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Searchbutton.ForeColor = System.Drawing.Color.White;
            this.Searchbutton.Location = new System.Drawing.Point(430, 33);
            this.Searchbutton.Name = "Searchbutton";
            this.Searchbutton.Size = new System.Drawing.Size(96, 34);
            this.Searchbutton.TabIndex = 23;
            this.Searchbutton.Text = "查询";
            this.Searchbutton.UseVisualStyleBackColor = false;
            this.Searchbutton.Click += new System.EventHandler(this.Searchbutton_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 38);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 20);
            this.label5.TabIndex = 22;
            this.label5.Text = "图书编号：";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label14);
            this.panel3.Controls.Add(this.BorrowRecords);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 154);
            this.panel3.Name = "panel3";
            this.panel3.Padding = new System.Windows.Forms.Padding(0, 36, 0, 0);
            this.panel3.Size = new System.Drawing.Size(894, 449);
            this.panel3.TabIndex = 3;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(16, 8);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(74, 22);
            this.label14.TabIndex = 2;
            this.label14.Text = "借阅记录";
            // 
            // BorrowRecords
            // 
            this.BorrowRecords.AllowUserToAddRows = false;
            this.BorrowRecords.AllowUserToDeleteRows = false;
            this.BorrowRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.BorrowRecords.BackgroundColor = System.Drawing.Color.White;
            this.BorrowRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.BorrowRecords.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.BorrowRecords.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.BorrowRecords.ColumnHeadersHeight = 36;
            this.BorrowRecords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.bookNumber,
            this.BookName,
            this.BorrowTime,
            this.ToReturnTime,
            this.BookState});
            this.BorrowRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BorrowRecords.EnableHeadersVisualStyles = false;
            this.BorrowRecords.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.BorrowRecords.Location = new System.Drawing.Point(0, 36);
            this.BorrowRecords.MultiSelect = false;
            this.BorrowRecords.Name = "BorrowRecords";
            this.BorrowRecords.ReadOnly = true;
            this.BorrowRecords.RowHeadersVisible = false;
            this.BorrowRecords.RowTemplate.Height = 34;
            this.BorrowRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.BorrowRecords.Size = new System.Drawing.Size(894, 413);
            this.BorrowRecords.TabIndex = 1;
            this.BorrowRecords.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.BorrowRecords_CellClick);
            // 
            // bookNumber
            // 
            this.bookNumber.DataPropertyName = "BookId";
            this.bookNumber.HeaderText = "图书编号";
            this.bookNumber.Name = "bookNumber";
            this.bookNumber.ReadOnly = true;
            // 
            // BookName
            // 
            this.BookName.DataPropertyName = "BookTitle";
            this.BookName.HeaderText = "书名";
            this.BookName.Name = "BookName";
            this.BookName.ReadOnly = true;
            // 
            // BorrowTime
            // 
            this.BorrowTime.DataPropertyName = "BorrowTime";
            this.BorrowTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            this.BorrowTime.HeaderText = "借出时间";
            this.BorrowTime.Name = "BorrowTime";
            this.BorrowTime.ReadOnly = true;
            // 
            // ToReturnTime
            // 
            this.ToReturnTime.DataPropertyName = "DueTime";
            this.ToReturnTime.DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            this.ToReturnTime.HeaderText = "应还时间";
            this.ToReturnTime.Name = "ToReturnTime";
            this.ToReturnTime.ReadOnly = true;
            // 
            // BookState
            // 
            this.BookState.DataPropertyName = "State";
            this.BookState.HeaderText = "状态";
            this.BookState.Name = "BookState";
            this.BookState.ReadOnly = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 64);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1200, 636);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // ReaderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.toppanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ReaderForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reader";
            this.toppanel.ResumeLayout(false);
            this.toppanel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BorrowRecords)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel toppanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Minibutton;
        private System.Windows.Forms.Button Closebutton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label readerClassLabel;
        private System.Windows.Forms.Label readerNameLabel;
        private System.Windows.Forms.Label readerIdLabel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BacktoStartbutton;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button Returnbutton;
        private System.Windows.Forms.Button Borrowbutton;
        private System.Windows.Forms.Button Renewbutton;
        private System.Windows.Forms.TextBox txtBookId;
        private System.Windows.Forms.Label bookStatusLabel;
        private System.Windows.Forms.Label bookAuthorLabel;
        private System.Windows.Forms.Label bookTitleLabel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button Searchbutton;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView BorrowRecords;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookName;
        private System.Windows.Forms.DataGridViewTextBoxColumn BorrowTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn ToReturnTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn BookState;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
