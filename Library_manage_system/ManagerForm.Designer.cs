namespace Library_manage_system
{
    partial class ManagerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManagerForm));
            this.headerPanel = new System.Windows.Forms.Panel();
            this.backButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.minimizeButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.managerTabs = new System.Windows.Forms.TabControl();
            this.readerManagementPage = new System.Windows.Forms.TabPage();
            this.readerEditorTabs = new System.Windows.Forms.TabControl();
            this.editReaderPage = new System.Windows.Forms.TabPage();
            this.deleteReaderButton = new System.Windows.Forms.Button();
            this.saveReaderButton = new System.Windows.Forms.Button();
            this.readerIdTextBoxCaption = new System.Windows.Forms.Label();
            this.readerIdTextBox = new System.Windows.Forms.TextBox();
            this.readerNameTextBoxCaption = new System.Windows.Forms.Label();
            this.readerNameTextBox = new System.Windows.Forms.TextBox();
            this.departmentTextBoxCaption = new System.Windows.Forms.Label();
            this.departmentTextBox = new System.Windows.Forms.TextBox();
            this.addReaderPage = new System.Windows.Forms.TabPage();
            this.newReaderButton = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.newReaderIdTextBox = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.newReaderNameTextBox = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.newReaderClassTextBox = new System.Windows.Forms.TextBox();
            this.readersGrid = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.irisRegistrationPage = new System.Windows.Forms.TabPage();
            this.irisReadersGrid = new System.Windows.Forms.DataGridView();
            this.ReaderNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ReaderName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IrisState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.irisRegistrationPanel = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.axIrisingFramework1 = new AxIRISINGFRAMEWORKLib.AxIrisingFramework();
            this.connectDeviceButton = new System.Windows.Forms.Button();
            this.startRegistrationButton = new System.Windows.Forms.Button();
            this.deleteIrisButton = new System.Windows.Forms.Button();
            this.selectedReaderIdLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.selectedReaderNameLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.searchIrisReaderButton = new System.Windows.Forms.Button();
            this.irisReaderIdTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.bookManagementPage = new System.Windows.Forms.TabPage();
            this.bookEditorTabs = new System.Windows.Forms.TabControl();
            this.editBookPage = new System.Windows.Forms.TabPage();
            this.isbnTextBoxCaption = new System.Windows.Forms.Label();
            this.isbnTextBox = new System.Windows.Forms.TextBox();
            this.bookTitleTextBoxCaption = new System.Windows.Forms.Label();
            this.bookTitleTextBox = new System.Windows.Forms.TextBox();
            this.authorTextBoxCaption = new System.Windows.Forms.Label();
            this.authorTextBox = new System.Windows.Forms.TextBox();
            this.publisherTextBoxCaption = new System.Windows.Forms.Label();
            this.publisherTextBox = new System.Windows.Forms.TextBox();
            this.LocationTextBoxCaption = new System.Windows.Forms.Label();
            this.LocationTextBox = new System.Windows.Forms.TextBox();
            this.deleteBookButton = new System.Windows.Forms.Button();
            this.saveBookButton = new System.Windows.Forms.Button();
            this.addBookPage = new System.Windows.Forms.TabPage();
            this.label10 = new System.Windows.Forms.Label();
            this.newBookIdTextBox = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.newBookTitleTextBox = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.newBookAuthorTextBox = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.newBookPublisherTextBox = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.newBookLocationTextBox = new System.Windows.Forms.TextBox();
            this.addBookButton = new System.Windows.Forms.Button();
            this.booksGrid = new System.Windows.Forms.DataGridView();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.isbnFilterCaption = new System.Windows.Forms.Label();
            this.isbnFilter = new System.Windows.Forms.TextBox();
            this.searchBooksButton = new System.Windows.Forms.Button();
            this.borrowQueryPage = new System.Windows.Forms.TabPage();
            this.label18 = new System.Windows.Forms.Label();
            this.startDatePickerCaption = new System.Windows.Forms.Label();
            this.startDatePicker = new System.Windows.Forms.DateTimePicker();
            this.endDatePickerCaption = new System.Windows.Forms.Label();
            this.endDatePicker = new System.Windows.Forms.DateTimePicker();
            this.searchBorrowByDateButton = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.statReaderCaption = new System.Windows.Forms.Label();
            this.statReaderId = new System.Windows.Forms.TextBox();
            this.searchBorrowByReaderButton = new System.Windows.Forms.Button();
            this.statisticsSummary = new System.Windows.Forms.Panel();
            this.metricTitle0 = new System.Windows.Forms.Label();
            this.metricValue0 = new System.Windows.Forms.Label();
            this.metricSeparator0 = new System.Windows.Forms.Panel();
            this.metricTitle1 = new System.Windows.Forms.Label();
            this.metricValue1 = new System.Windows.Forms.Label();
            this.metricSeparator1 = new System.Windows.Forms.Panel();
            this.metricTitle2 = new System.Windows.Forms.Label();
            this.metricValue2 = new System.Windows.Forms.Label();
            this.metricSeparator2 = new System.Windows.Forms.Panel();
            this.metricTitle3 = new System.Windows.Forms.Label();
            this.metricValue3 = new System.Windows.Forms.Label();
            this.borrowRecordsGrid = new System.Windows.Forms.DataGridView();
            this.statListTitle = new System.Windows.Forms.Label();
            this.settingsPage = new System.Windows.Forms.TabPage();
            this.settingsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.borrowSettingsPanel = new System.Windows.Forms.Panel();
            this.saveBorrowSettingsButton = new System.Windows.Forms.Button();
            this.maxBooksNumericCaption = new System.Windows.Forms.Label();
            this.maxBooksNumeric = new System.Windows.Forms.NumericUpDown();
            this.maxBooksNumericUnit = new System.Windows.Forms.Label();
            this.loanDaysNumericCaption = new System.Windows.Forms.Label();
            this.loanDaysNumeric = new System.Windows.Forms.NumericUpDown();
            this.loanDaysNumericUnit = new System.Windows.Forms.Label();
            this.renewCountNumericCaption = new System.Windows.Forms.Label();
            this.renewCountNumeric = new System.Windows.Forms.NumericUpDown();
            this.renewCountNumericUnit = new System.Windows.Forms.Label();
            this.renewDaysNumericCaption = new System.Windows.Forms.Label();
            this.renewDaysNumeric = new System.Windows.Forms.NumericUpDown();
            this.renewDaysNumericUnit = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.administratorSettingsPanel = new System.Windows.Forms.Panel();
            this.administratorsGrid = new System.Windows.Forms.DataGridView();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label16 = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.managerTabs.SuspendLayout();
            this.readerManagementPage.SuspendLayout();
            this.readerEditorTabs.SuspendLayout();
            this.editReaderPage.SuspendLayout();
            this.addReaderPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.readersGrid)).BeginInit();
            this.irisRegistrationPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.irisReadersGrid)).BeginInit();
            this.irisRegistrationPanel.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axIrisingFramework1)).BeginInit();
            this.bookManagementPage.SuspendLayout();
            this.bookEditorTabs.SuspendLayout();
            this.editBookPage.SuspendLayout();
            this.addBookPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.booksGrid)).BeginInit();
            this.borrowQueryPage.SuspendLayout();
            this.statisticsSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.borrowRecordsGrid)).BeginInit();
            this.settingsPage.SuspendLayout();
            this.settingsLayout.SuspendLayout();
            this.borrowSettingsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxBooksNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loanDaysNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.renewCountNumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.renewDaysNumeric)).BeginInit();
            this.administratorSettingsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.administratorsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(229)))));
            this.headerPanel.Controls.Add(this.backButton);
            this.headerPanel.Controls.Add(this.label1);
            this.headerPanel.Controls.Add(this.minimizeButton);
            this.headerPanel.Controls.Add(this.closeButton);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.headerPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(900, 69);
            this.headerPanel.TabIndex = 0;
            // 
            // backButton
            // 
            this.backButton.FlatAppearance.BorderSize = 0;
            this.backButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.backButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backButton.Location = new System.Drawing.Point(640, 21);
            this.backButton.Margin = new System.Windows.Forms.Padding(2);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(74, 28);
            this.backButton.TabIndex = 6;
            this.backButton.Text = "返回";
            this.backButton.UseVisualStyleBackColor = true;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 18F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(21, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 31);
            this.label1.TabIndex = 5;
            this.label1.Text = "管理员界面";
            // 
            // minimizeButton
            // 
            this.minimizeButton.FlatAppearance.BorderSize = 0;
            this.minimizeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.minimizeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minimizeButton.Location = new System.Drawing.Point(732, 21);
            this.minimizeButton.Margin = new System.Windows.Forms.Padding(2);
            this.minimizeButton.Name = "minimizeButton";
            this.minimizeButton.Size = new System.Drawing.Size(67, 28);
            this.minimizeButton.TabIndex = 4;
            this.minimizeButton.Text = "-";
            this.minimizeButton.UseVisualStyleBackColor = true;
            this.minimizeButton.Click += new System.EventHandler(this.minimizeButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.FlatAppearance.BorderSize = 0;
            this.closeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(215)))), ((int)(((byte)(211)))));
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.Location = new System.Drawing.Point(817, 21);
            this.closeButton.Margin = new System.Windows.Forms.Padding(2);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(62, 28);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "X";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // managerTabs
            // 
            this.managerTabs.Controls.Add(this.readerManagementPage);
            this.managerTabs.Controls.Add(this.irisRegistrationPage);
            this.managerTabs.Controls.Add(this.bookManagementPage);
            this.managerTabs.Controls.Add(this.borrowQueryPage);
            this.managerTabs.Controls.Add(this.settingsPage);
            this.managerTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.managerTabs.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.managerTabs.ItemSize = new System.Drawing.Size(140, 42);
            this.managerTabs.Location = new System.Drawing.Point(0, 69);
            this.managerTabs.Margin = new System.Windows.Forms.Padding(2);
            this.managerTabs.Name = "managerTabs";
            this.managerTabs.SelectedIndex = 0;
            this.managerTabs.Size = new System.Drawing.Size(900, 491);
            this.managerTabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.managerTabs.TabIndex = 1;
            // 
            // readerManagementPage
            // 
            this.readerManagementPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.readerManagementPage.Controls.Add(this.readerEditorTabs);
            this.readerManagementPage.Controls.Add(this.readersGrid);
            this.readerManagementPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.readerManagementPage.Location = new System.Drawing.Point(4, 46);
            this.readerManagementPage.Margin = new System.Windows.Forms.Padding(2);
            this.readerManagementPage.Name = "readerManagementPage";
            this.readerManagementPage.Padding = new System.Windows.Forms.Padding(2);
            this.readerManagementPage.Size = new System.Drawing.Size(892, 441);
            this.readerManagementPage.TabIndex = 0;
            this.readerManagementPage.Text = "读者管理";
            // 
            // readerEditorTabs
            // 
            this.readerEditorTabs.Controls.Add(this.editReaderPage);
            this.readerEditorTabs.Controls.Add(this.addReaderPage);
            this.readerEditorTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.readerEditorTabs.ItemSize = new System.Drawing.Size(140, 36);
            this.readerEditorTabs.Location = new System.Drawing.Point(562, 2);
            this.readerEditorTabs.Margin = new System.Windows.Forms.Padding(2);
            this.readerEditorTabs.Name = "readerEditorTabs";
            this.readerEditorTabs.SelectedIndex = 0;
            this.readerEditorTabs.Size = new System.Drawing.Size(328, 437);
            this.readerEditorTabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.readerEditorTabs.TabIndex = 1;
            // 
            // editReaderPage
            // 
            this.editReaderPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.editReaderPage.Controls.Add(this.deleteReaderButton);
            this.editReaderPage.Controls.Add(this.saveReaderButton);
            this.editReaderPage.Controls.Add(this.readerIdTextBoxCaption);
            this.editReaderPage.Controls.Add(this.readerIdTextBox);
            this.editReaderPage.Controls.Add(this.readerNameTextBoxCaption);
            this.editReaderPage.Controls.Add(this.readerNameTextBox);
            this.editReaderPage.Controls.Add(this.departmentTextBoxCaption);
            this.editReaderPage.Controls.Add(this.departmentTextBox);
            this.editReaderPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.editReaderPage.Location = new System.Drawing.Point(4, 40);
            this.editReaderPage.Margin = new System.Windows.Forms.Padding(2);
            this.editReaderPage.Name = "editReaderPage";
            this.editReaderPage.Padding = new System.Windows.Forms.Padding(2);
            this.editReaderPage.Size = new System.Drawing.Size(320, 393);
            this.editReaderPage.TabIndex = 0;
            this.editReaderPage.Text = "更改与删除";
            // 
            // deleteReaderButton
            // 
            this.deleteReaderButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.deleteReaderButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteReaderButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(218)))));
            this.deleteReaderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteReaderButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.deleteReaderButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.deleteReaderButton.Location = new System.Drawing.Point(194, 272);
            this.deleteReaderButton.Name = "deleteReaderButton";
            this.deleteReaderButton.Size = new System.Drawing.Size(105, 32);
            this.deleteReaderButton.TabIndex = 18;
            this.deleteReaderButton.Text = "删除读者";
            this.deleteReaderButton.UseVisualStyleBackColor = false;
            this.deleteReaderButton.Click += new System.EventHandler(this.deleteReaderButton_Click);
            // 
            // saveReaderButton
            // 
            this.saveReaderButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.saveReaderButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveReaderButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.saveReaderButton.FlatAppearance.BorderSize = 0;
            this.saveReaderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveReaderButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.saveReaderButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.saveReaderButton.Location = new System.Drawing.Point(49, 272);
            this.saveReaderButton.Name = "saveReaderButton";
            this.saveReaderButton.Size = new System.Drawing.Size(105, 32);
            this.saveReaderButton.TabIndex = 17;
            this.saveReaderButton.Text = "更改并保存";
            this.saveReaderButton.UseVisualStyleBackColor = false;
            this.saveReaderButton.Click += new System.EventHandler(this.saveReaderButton_Click);
            // 
            // readerIdTextBoxCaption
            // 
            this.readerIdTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.readerIdTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.readerIdTextBoxCaption.Location = new System.Drawing.Point(59, 82);
            this.readerIdTextBoxCaption.Name = "readerIdTextBoxCaption";
            this.readerIdTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.readerIdTextBoxCaption.TabIndex = 11;
            this.readerIdTextBoxCaption.Text = "编号";
            // 
            // readerIdTextBox
            // 
            this.readerIdTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.readerIdTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.readerIdTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.readerIdTextBox.Location = new System.Drawing.Point(131, 79);
            this.readerIdTextBox.MaxLength = 20;
            this.readerIdTextBox.Name = "readerIdTextBox";
            this.readerIdTextBox.ReadOnly = true;
            this.readerIdTextBox.Size = new System.Drawing.Size(131, 27);
            this.readerIdTextBox.TabIndex = 12;
            // 
            // readerNameTextBoxCaption
            // 
            this.readerNameTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.readerNameTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.readerNameTextBoxCaption.Location = new System.Drawing.Point(59, 132);
            this.readerNameTextBoxCaption.Name = "readerNameTextBoxCaption";
            this.readerNameTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.readerNameTextBoxCaption.TabIndex = 13;
            this.readerNameTextBoxCaption.Text = "姓名";
            // 
            // readerNameTextBox
            // 
            this.readerNameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.readerNameTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.readerNameTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.readerNameTextBox.Location = new System.Drawing.Point(130, 127);
            this.readerNameTextBox.MaxLength = 50;
            this.readerNameTextBox.Name = "readerNameTextBox";
            this.readerNameTextBox.Size = new System.Drawing.Size(131, 27);
            this.readerNameTextBox.TabIndex = 14;
            // 
            // departmentTextBoxCaption
            // 
            this.departmentTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.departmentTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.departmentTextBoxCaption.Location = new System.Drawing.Point(60, 186);
            this.departmentTextBoxCaption.Name = "departmentTextBoxCaption";
            this.departmentTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.departmentTextBoxCaption.TabIndex = 15;
            this.departmentTextBoxCaption.Text = "班级 ";
            // 
            // departmentTextBox
            // 
            this.departmentTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.departmentTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.departmentTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.departmentTextBox.Location = new System.Drawing.Point(130, 181);
            this.departmentTextBox.MaxLength = 50;
            this.departmentTextBox.Name = "departmentTextBox";
            this.departmentTextBox.Size = new System.Drawing.Size(131, 27);
            this.departmentTextBox.TabIndex = 16;
            // 
            // addReaderPage
            // 
            this.addReaderPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.addReaderPage.Controls.Add(this.newReaderButton);
            this.addReaderPage.Controls.Add(this.label7);
            this.addReaderPage.Controls.Add(this.newReaderIdTextBox);
            this.addReaderPage.Controls.Add(this.label8);
            this.addReaderPage.Controls.Add(this.newReaderNameTextBox);
            this.addReaderPage.Controls.Add(this.label9);
            this.addReaderPage.Controls.Add(this.newReaderClassTextBox);
            this.addReaderPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.addReaderPage.Location = new System.Drawing.Point(4, 40);
            this.addReaderPage.Margin = new System.Windows.Forms.Padding(2);
            this.addReaderPage.Name = "addReaderPage";
            this.addReaderPage.Padding = new System.Windows.Forms.Padding(2);
            this.addReaderPage.Size = new System.Drawing.Size(320, 393);
            this.addReaderPage.TabIndex = 1;
            this.addReaderPage.Text = "读者注册";
            // 
            // newReaderButton
            // 
            this.newReaderButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.newReaderButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.newReaderButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.newReaderButton.FlatAppearance.BorderSize = 0;
            this.newReaderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newReaderButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newReaderButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.newReaderButton.Location = new System.Drawing.Point(115, 266);
            this.newReaderButton.Name = "newReaderButton";
            this.newReaderButton.Size = new System.Drawing.Size(105, 32);
            this.newReaderButton.TabIndex = 23;
            this.newReaderButton.Text = "新增读者";
            this.newReaderButton.UseVisualStyleBackColor = false;
            this.newReaderButton.Click += new System.EventHandler(this.newReaderButton_Click);
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label7.Location = new System.Drawing.Point(50, 78);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 24);
            this.label7.TabIndex = 17;
            this.label7.Text = "编号";
            // 
            // newReaderIdTextBox
            // 
            this.newReaderIdTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newReaderIdTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newReaderIdTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newReaderIdTextBox.Location = new System.Drawing.Point(122, 74);
            this.newReaderIdTextBox.MaxLength = 20;
            this.newReaderIdTextBox.Name = "newReaderIdTextBox";
            this.newReaderIdTextBox.Size = new System.Drawing.Size(131, 27);
            this.newReaderIdTextBox.TabIndex = 18;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label8.Location = new System.Drawing.Point(50, 127);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 24);
            this.label8.TabIndex = 19;
            this.label8.Text = "姓名";
            // 
            // newReaderNameTextBox
            // 
            this.newReaderNameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newReaderNameTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newReaderNameTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newReaderNameTextBox.Location = new System.Drawing.Point(122, 122);
            this.newReaderNameTextBox.MaxLength = 50;
            this.newReaderNameTextBox.Name = "newReaderNameTextBox";
            this.newReaderNameTextBox.Size = new System.Drawing.Size(131, 27);
            this.newReaderNameTextBox.TabIndex = 20;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label9.Location = new System.Drawing.Point(51, 181);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 24);
            this.label9.TabIndex = 21;
            this.label9.Text = "班级 ";
            // 
            // newReaderClassTextBox
            // 
            this.newReaderClassTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newReaderClassTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newReaderClassTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newReaderClassTextBox.Location = new System.Drawing.Point(122, 176);
            this.newReaderClassTextBox.MaxLength = 50;
            this.newReaderClassTextBox.Name = "newReaderClassTextBox";
            this.newReaderClassTextBox.Size = new System.Drawing.Size(131, 27);
            this.newReaderClassTextBox.TabIndex = 22;
            // 
            // readersGrid
            // 
            this.readersGrid.AllowUserToAddRows = false;
            this.readersGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.readersGrid.BackgroundColor = System.Drawing.Color.White;
            this.readersGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.readersGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.readersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.readersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.readersGrid.Dock = System.Windows.Forms.DockStyle.Left;
            this.readersGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.readersGrid.Location = new System.Drawing.Point(2, 2);
            this.readersGrid.Margin = new System.Windows.Forms.Padding(2);
            this.readersGrid.Name = "readersGrid";
            this.readersGrid.RowTemplate.Height = 27;
            this.readersGrid.Size = new System.Drawing.Size(560, 437);
            this.readersGrid.TabIndex = 0;
            this.readersGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.readersGrid_CellClick);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "ReaderId";
            this.Column1.HeaderText = "读者编号";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "ReaderName";
            this.Column2.HeaderText = "姓名";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "ClassName";
            this.Column3.HeaderText = "班级";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "IrisState";
            this.Column4.HeaderText = "虹膜状态";
            this.Column4.Name = "Column4";
            // 
            // irisRegistrationPage
            // 
            this.irisRegistrationPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.irisRegistrationPage.Controls.Add(this.irisReadersGrid);
            this.irisRegistrationPage.Controls.Add(this.irisRegistrationPanel);
            this.irisRegistrationPage.Controls.Add(this.searchIrisReaderButton);
            this.irisRegistrationPage.Controls.Add(this.irisReaderIdTextBox);
            this.irisRegistrationPage.Controls.Add(this.label2);
            this.irisRegistrationPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.irisRegistrationPage.Location = new System.Drawing.Point(4, 46);
            this.irisRegistrationPage.Margin = new System.Windows.Forms.Padding(2);
            this.irisRegistrationPage.Name = "irisRegistrationPage";
            this.irisRegistrationPage.Padding = new System.Windows.Forms.Padding(2);
            this.irisRegistrationPage.Size = new System.Drawing.Size(892, 441);
            this.irisRegistrationPage.TabIndex = 1;
            this.irisRegistrationPage.Text = "虹膜注册";
            // 
            // irisReadersGrid
            // 
            this.irisReadersGrid.AllowUserToAddRows = false;
            this.irisReadersGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.irisReadersGrid.BackgroundColor = System.Drawing.Color.White;
            this.irisReadersGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.irisReadersGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.irisReadersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.irisReadersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ReaderNumber,
            this.ReaderName,
            this.IrisState});
            this.irisReadersGrid.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.irisReadersGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.irisReadersGrid.Location = new System.Drawing.Point(2, 68);
            this.irisReadersGrid.Margin = new System.Windows.Forms.Padding(2);
            this.irisReadersGrid.Name = "irisReadersGrid";
            this.irisReadersGrid.RowTemplate.Height = 27;
            this.irisReadersGrid.Size = new System.Drawing.Size(359, 371);
            this.irisReadersGrid.TabIndex = 4;
            this.irisReadersGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.irisReadersGrid_CellClick);
            // 
            // ReaderNumber
            // 
            this.ReaderNumber.DataPropertyName = "ReaderId";
            this.ReaderNumber.HeaderText = "读者编号";
            this.ReaderNumber.Name = "ReaderNumber";
            // 
            // ReaderName
            // 
            this.ReaderName.DataPropertyName = "ReaderName";
            this.ReaderName.HeaderText = "姓名";
            this.ReaderName.Name = "ReaderName";
            // 
            // IrisState
            // 
            this.IrisState.DataPropertyName = "IrisState";
            this.IrisState.HeaderText = "虹膜状态";
            this.IrisState.Name = "IrisState";
            // 
            // irisRegistrationPanel
            // 
            this.irisRegistrationPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.irisRegistrationPanel.Controls.Add(this.panel4);
            this.irisRegistrationPanel.Controls.Add(this.startRegistrationButton);
            this.irisRegistrationPanel.Controls.Add(this.deleteIrisButton);
            this.irisRegistrationPanel.Controls.Add(this.selectedReaderIdLabel);
            this.irisRegistrationPanel.Controls.Add(this.label5);
            this.irisRegistrationPanel.Controls.Add(this.selectedReaderNameLabel);
            this.irisRegistrationPanel.Controls.Add(this.label3);
            this.irisRegistrationPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.irisRegistrationPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.irisRegistrationPanel.Location = new System.Drawing.Point(361, 2);
            this.irisRegistrationPanel.Margin = new System.Windows.Forms.Padding(2);
            this.irisRegistrationPanel.Name = "irisRegistrationPanel";
            this.irisRegistrationPanel.Size = new System.Drawing.Size(529, 437);
            this.irisRegistrationPanel.TabIndex = 3;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.axIrisingFramework1);
            this.panel4.Controls.Add(this.connectDeviceButton);
            this.panel4.Location = new System.Drawing.Point(50, 50);
            this.panel4.Margin = new System.Windows.Forms.Padding(2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(436, 301);
            this.panel4.TabIndex = 5;
            // 
            // axIrisingFramework1
            // 
            this.axIrisingFramework1.Enabled = true;
            this.axIrisingFramework1.Location = new System.Drawing.Point(0, 54);
            this.axIrisingFramework1.Margin = new System.Windows.Forms.Padding(2);
            this.axIrisingFramework1.Name = "axIrisingFramework1";
            this.axIrisingFramework1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axIrisingFramework1.OcxState")));
            this.axIrisingFramework1.Size = new System.Drawing.Size(436, 195);
            this.axIrisingFramework1.TabIndex = 12;
            this.axIrisingFramework1.EnrollStateCallback += new AxIRISINGFRAMEWORKLib._DIrisingFrameworkEvents_EnrollStateCallbackEventHandler(this.OnEnroll);
            // 
            // connectDeviceButton
            // 
            this.connectDeviceButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(229)))));
            this.connectDeviceButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.connectDeviceButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(218)))));
            this.connectDeviceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.connectDeviceButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.connectDeviceButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.connectDeviceButton.Location = new System.Drawing.Point(292, 16);
            this.connectDeviceButton.Name = "connectDeviceButton";
            this.connectDeviceButton.Size = new System.Drawing.Size(124, 33);
            this.connectDeviceButton.TabIndex = 11;
            this.connectDeviceButton.Text = "连接设备";
            this.connectDeviceButton.UseVisualStyleBackColor = false;
            this.connectDeviceButton.Click += new System.EventHandler(this.connectDeviceButton_Click);
            // 
            // startRegistrationButton
            // 
            this.startRegistrationButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.startRegistrationButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.startRegistrationButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.startRegistrationButton.FlatAppearance.BorderSize = 0;
            this.startRegistrationButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.startRegistrationButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.startRegistrationButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.startRegistrationButton.Location = new System.Drawing.Point(92, 376);
            this.startRegistrationButton.Name = "startRegistrationButton";
            this.startRegistrationButton.Size = new System.Drawing.Size(140, 33);
            this.startRegistrationButton.TabIndex = 12;
            this.startRegistrationButton.Text = "采集并注册";
            this.startRegistrationButton.UseVisualStyleBackColor = false;
            this.startRegistrationButton.Click += new System.EventHandler(this.startRegistrationButton_Click);
            // 
            // deleteIrisButton
            // 
            this.deleteIrisButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(229)))));
            this.deleteIrisButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteIrisButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(218)))));
            this.deleteIrisButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteIrisButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.deleteIrisButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.deleteIrisButton.Location = new System.Drawing.Point(286, 376);
            this.deleteIrisButton.Name = "deleteIrisButton";
            this.deleteIrisButton.Size = new System.Drawing.Size(154, 33);
            this.deleteIrisButton.TabIndex = 13;
            this.deleteIrisButton.Text = "删除虹膜";
            this.deleteIrisButton.UseVisualStyleBackColor = false;
            this.deleteIrisButton.Click += new System.EventHandler(this.deleteIrisButton_Click);
            // 
            // selectedReaderIdLabel
            // 
            this.selectedReaderIdLabel.AutoSize = true;
            this.selectedReaderIdLabel.Location = new System.Drawing.Point(257, 18);
            this.selectedReaderIdLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.selectedReaderIdLabel.Name = "selectedReaderIdLabel";
            this.selectedReaderIdLabel.Size = new System.Drawing.Size(25, 20);
            this.selectedReaderIdLabel.TabIndex = 3;
            this.selectedReaderIdLabel.Text = "—";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(189, 19);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "读者编号：";
            // 
            // selectedReaderNameLabel
            // 
            this.selectedReaderNameLabel.AutoSize = true;
            this.selectedReaderNameLabel.Location = new System.Drawing.Point(90, 18);
            this.selectedReaderNameLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.selectedReaderNameLabel.Name = "selectedReaderNameLabel";
            this.selectedReaderNameLabel.Size = new System.Drawing.Size(25, 20);
            this.selectedReaderNameLabel.TabIndex = 1;
            this.selectedReaderNameLabel.Text = "—";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "当前读者：";
            // 
            // searchIrisReaderButton
            // 
            this.searchIrisReaderButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.searchIrisReaderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchIrisReaderButton.ForeColor = System.Drawing.Color.White;
            this.searchIrisReaderButton.Location = new System.Drawing.Point(261, 21);
            this.searchIrisReaderButton.Margin = new System.Windows.Forms.Padding(2);
            this.searchIrisReaderButton.Name = "searchIrisReaderButton";
            this.searchIrisReaderButton.Size = new System.Drawing.Size(72, 29);
            this.searchIrisReaderButton.TabIndex = 2;
            this.searchIrisReaderButton.Text = "查找";
            this.searchIrisReaderButton.UseVisualStyleBackColor = false;
            this.searchIrisReaderButton.Click += new System.EventHandler(this.searchIrisReaderButton_Click);
            // 
            // irisReaderIdTextBox
            // 
            this.irisReaderIdTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.irisReaderIdTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.irisReaderIdTextBox.Location = new System.Drawing.Point(95, 23);
            this.irisReaderIdTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.irisReaderIdTextBox.Name = "irisReaderIdTextBox";
            this.irisReaderIdTextBox.Size = new System.Drawing.Size(140, 27);
            this.irisReaderIdTextBox.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 25);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "读者编号：";
            // 
            // bookManagementPage
            // 
            this.bookManagementPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.bookManagementPage.Controls.Add(this.bookEditorTabs);
            this.bookManagementPage.Controls.Add(this.booksGrid);
            this.bookManagementPage.Controls.Add(this.isbnFilterCaption);
            this.bookManagementPage.Controls.Add(this.isbnFilter);
            this.bookManagementPage.Controls.Add(this.searchBooksButton);
            this.bookManagementPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.bookManagementPage.Location = new System.Drawing.Point(4, 46);
            this.bookManagementPage.Margin = new System.Windows.Forms.Padding(2);
            this.bookManagementPage.Name = "bookManagementPage";
            this.bookManagementPage.Padding = new System.Windows.Forms.Padding(2);
            this.bookManagementPage.Size = new System.Drawing.Size(892, 441);
            this.bookManagementPage.TabIndex = 2;
            this.bookManagementPage.Text = "图书管理";
            // 
            // bookEditorTabs
            // 
            this.bookEditorTabs.Controls.Add(this.editBookPage);
            this.bookEditorTabs.Controls.Add(this.addBookPage);
            this.bookEditorTabs.Dock = System.Windows.Forms.DockStyle.Right;
            this.bookEditorTabs.ItemSize = new System.Drawing.Size(140, 36);
            this.bookEditorTabs.Location = new System.Drawing.Point(537, 2);
            this.bookEditorTabs.Margin = new System.Windows.Forms.Padding(2);
            this.bookEditorTabs.Name = "bookEditorTabs";
            this.bookEditorTabs.SelectedIndex = 0;
            this.bookEditorTabs.Size = new System.Drawing.Size(353, 437);
            this.bookEditorTabs.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.bookEditorTabs.TabIndex = 18;
            // 
            // editBookPage
            // 
            this.editBookPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.editBookPage.Controls.Add(this.isbnTextBoxCaption);
            this.editBookPage.Controls.Add(this.isbnTextBox);
            this.editBookPage.Controls.Add(this.bookTitleTextBoxCaption);
            this.editBookPage.Controls.Add(this.bookTitleTextBox);
            this.editBookPage.Controls.Add(this.authorTextBoxCaption);
            this.editBookPage.Controls.Add(this.authorTextBox);
            this.editBookPage.Controls.Add(this.publisherTextBoxCaption);
            this.editBookPage.Controls.Add(this.publisherTextBox);
            this.editBookPage.Controls.Add(this.LocationTextBoxCaption);
            this.editBookPage.Controls.Add(this.LocationTextBox);
            this.editBookPage.Controls.Add(this.deleteBookButton);
            this.editBookPage.Controls.Add(this.saveBookButton);
            this.editBookPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.editBookPage.Location = new System.Drawing.Point(4, 40);
            this.editBookPage.Margin = new System.Windows.Forms.Padding(2);
            this.editBookPage.Name = "editBookPage";
            this.editBookPage.Padding = new System.Windows.Forms.Padding(2);
            this.editBookPage.Size = new System.Drawing.Size(345, 393);
            this.editBookPage.TabIndex = 0;
            this.editBookPage.Text = "更改与删除";
            // 
            // isbnTextBoxCaption
            // 
            this.isbnTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.isbnTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.isbnTextBoxCaption.Location = new System.Drawing.Point(16, 39);
            this.isbnTextBoxCaption.Name = "isbnTextBoxCaption";
            this.isbnTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.isbnTextBoxCaption.TabIndex = 19;
            this.isbnTextBoxCaption.Text = "图书编号";
            // 
            // isbnTextBox
            // 
            this.isbnTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.isbnTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.isbnTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.isbnTextBox.Location = new System.Drawing.Point(110, 38);
            this.isbnTextBox.MaxLength = 20;
            this.isbnTextBox.Name = "isbnTextBox";
            this.isbnTextBox.ReadOnly = true;
            this.isbnTextBox.Size = new System.Drawing.Size(144, 27);
            this.isbnTextBox.TabIndex = 20;
            // 
            // bookTitleTextBoxCaption
            // 
            this.bookTitleTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.bookTitleTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.bookTitleTextBoxCaption.Location = new System.Drawing.Point(16, 94);
            this.bookTitleTextBoxCaption.Name = "bookTitleTextBoxCaption";
            this.bookTitleTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.bookTitleTextBoxCaption.TabIndex = 21;
            this.bookTitleTextBoxCaption.Text = "书名";
            // 
            // bookTitleTextBox
            // 
            this.bookTitleTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.bookTitleTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.bookTitleTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.bookTitleTextBox.Location = new System.Drawing.Point(110, 94);
            this.bookTitleTextBox.MaxLength = 200;
            this.bookTitleTextBox.Name = "bookTitleTextBox";
            this.bookTitleTextBox.Size = new System.Drawing.Size(144, 27);
            this.bookTitleTextBox.TabIndex = 22;
            // 
            // authorTextBoxCaption
            // 
            this.authorTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.authorTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.authorTextBoxCaption.Location = new System.Drawing.Point(16, 149);
            this.authorTextBoxCaption.Name = "authorTextBoxCaption";
            this.authorTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.authorTextBoxCaption.TabIndex = 23;
            this.authorTextBoxCaption.Text = "作者";
            // 
            // authorTextBox
            // 
            this.authorTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.authorTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.authorTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.authorTextBox.Location = new System.Drawing.Point(110, 148);
            this.authorTextBox.MaxLength = 100;
            this.authorTextBox.Name = "authorTextBox";
            this.authorTextBox.Size = new System.Drawing.Size(144, 27);
            this.authorTextBox.TabIndex = 24;
            // 
            // publisherTextBoxCaption
            // 
            this.publisherTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.publisherTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.publisherTextBoxCaption.Location = new System.Drawing.Point(16, 193);
            this.publisherTextBoxCaption.Name = "publisherTextBoxCaption";
            this.publisherTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.publisherTextBoxCaption.TabIndex = 25;
            this.publisherTextBoxCaption.Text = "出版社";
            // 
            // publisherTextBox
            // 
            this.publisherTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.publisherTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.publisherTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.publisherTextBox.Location = new System.Drawing.Point(110, 194);
            this.publisherTextBox.MaxLength = 100;
            this.publisherTextBox.Name = "publisherTextBox";
            this.publisherTextBox.Size = new System.Drawing.Size(144, 27);
            this.publisherTextBox.TabIndex = 26;
            // 
            // LocationTextBoxCaption
            // 
            this.LocationTextBoxCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.LocationTextBoxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.LocationTextBoxCaption.Location = new System.Drawing.Point(16, 242);
            this.LocationTextBoxCaption.Name = "LocationTextBoxCaption";
            this.LocationTextBoxCaption.Size = new System.Drawing.Size(70, 24);
            this.LocationTextBoxCaption.TabIndex = 29;
            this.LocationTextBoxCaption.Text = "馆藏位置";
            // 
            // LocationTextBox
            // 
            this.LocationTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LocationTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.LocationTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.LocationTextBox.Location = new System.Drawing.Point(110, 242);
            this.LocationTextBox.MaxLength = 100;
            this.LocationTextBox.Name = "LocationTextBox";
            this.LocationTextBox.Size = new System.Drawing.Size(144, 27);
            this.LocationTextBox.TabIndex = 30;
            // 
            // deleteBookButton
            // 
            this.deleteBookButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.deleteBookButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteBookButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(218)))));
            this.deleteBookButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteBookButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.deleteBookButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(61)))), ((int)(((byte)(61)))));
            this.deleteBookButton.Location = new System.Drawing.Point(202, 345);
            this.deleteBookButton.Name = "deleteBookButton";
            this.deleteBookButton.Size = new System.Drawing.Size(105, 32);
            this.deleteBookButton.TabIndex = 18;
            this.deleteBookButton.Text = "删除图书";
            this.deleteBookButton.UseVisualStyleBackColor = false;
            this.deleteBookButton.Click += new System.EventHandler(this.deleteBookButton_Click);
            // 
            // saveBookButton
            // 
            this.saveBookButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.saveBookButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveBookButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.saveBookButton.FlatAppearance.BorderSize = 0;
            this.saveBookButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveBookButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.saveBookButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.saveBookButton.Location = new System.Drawing.Point(49, 345);
            this.saveBookButton.Name = "saveBookButton";
            this.saveBookButton.Size = new System.Drawing.Size(105, 32);
            this.saveBookButton.TabIndex = 17;
            this.saveBookButton.Text = "更改并保存";
            this.saveBookButton.UseVisualStyleBackColor = false;
            this.saveBookButton.Click += new System.EventHandler(this.saveBookButton_Click);
            // 
            // addBookPage
            // 
            this.addBookPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.addBookPage.Controls.Add(this.label10);
            this.addBookPage.Controls.Add(this.newBookIdTextBox);
            this.addBookPage.Controls.Add(this.label11);
            this.addBookPage.Controls.Add(this.newBookTitleTextBox);
            this.addBookPage.Controls.Add(this.label12);
            this.addBookPage.Controls.Add(this.newBookAuthorTextBox);
            this.addBookPage.Controls.Add(this.label13);
            this.addBookPage.Controls.Add(this.newBookPublisherTextBox);
            this.addBookPage.Controls.Add(this.label14);
            this.addBookPage.Controls.Add(this.newBookLocationTextBox);
            this.addBookPage.Controls.Add(this.addBookButton);
            this.addBookPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.addBookPage.Location = new System.Drawing.Point(4, 40);
            this.addBookPage.Margin = new System.Windows.Forms.Padding(2);
            this.addBookPage.Name = "addBookPage";
            this.addBookPage.Padding = new System.Windows.Forms.Padding(2);
            this.addBookPage.Size = new System.Drawing.Size(345, 393);
            this.addBookPage.TabIndex = 1;
            this.addBookPage.Text = "新增图书";
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label10.Location = new System.Drawing.Point(18, 48);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(70, 24);
            this.label10.TabIndex = 24;
            this.label10.Text = "图书编号";
            // 
            // newBookIdTextBox
            // 
            this.newBookIdTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newBookIdTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newBookIdTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newBookIdTextBox.Location = new System.Drawing.Point(110, 46);
            this.newBookIdTextBox.MaxLength = 20;
            this.newBookIdTextBox.Name = "newBookIdTextBox";
            this.newBookIdTextBox.Size = new System.Drawing.Size(144, 27);
            this.newBookIdTextBox.TabIndex = 25;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label11.Location = new System.Drawing.Point(18, 98);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(70, 24);
            this.label11.TabIndex = 26;
            this.label11.Text = "书名";
            // 
            // newBookTitleTextBox
            // 
            this.newBookTitleTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newBookTitleTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newBookTitleTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newBookTitleTextBox.Location = new System.Drawing.Point(110, 98);
            this.newBookTitleTextBox.MaxLength = 200;
            this.newBookTitleTextBox.Name = "newBookTitleTextBox";
            this.newBookTitleTextBox.Size = new System.Drawing.Size(144, 27);
            this.newBookTitleTextBox.TabIndex = 27;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label12.Location = new System.Drawing.Point(18, 154);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(70, 24);
            this.label12.TabIndex = 28;
            this.label12.Text = "作者";
            // 
            // newBookAuthorTextBox
            // 
            this.newBookAuthorTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newBookAuthorTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newBookAuthorTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newBookAuthorTextBox.Location = new System.Drawing.Point(110, 152);
            this.newBookAuthorTextBox.MaxLength = 100;
            this.newBookAuthorTextBox.Name = "newBookAuthorTextBox";
            this.newBookAuthorTextBox.Size = new System.Drawing.Size(144, 27);
            this.newBookAuthorTextBox.TabIndex = 29;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label13.Location = new System.Drawing.Point(18, 210);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(70, 24);
            this.label13.TabIndex = 30;
            this.label13.Text = "出版社";
            // 
            // newBookPublisherTextBox
            // 
            this.newBookPublisherTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newBookPublisherTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newBookPublisherTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newBookPublisherTextBox.Location = new System.Drawing.Point(110, 210);
            this.newBookPublisherTextBox.MaxLength = 100;
            this.newBookPublisherTextBox.Name = "newBookPublisherTextBox";
            this.newBookPublisherTextBox.Size = new System.Drawing.Size(144, 27);
            this.newBookPublisherTextBox.TabIndex = 31;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label14.Location = new System.Drawing.Point(18, 274);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(70, 24);
            this.label14.TabIndex = 34;
            this.label14.Text = "馆藏位置";
            // 
            // newBookLocationTextBox
            // 
            this.newBookLocationTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newBookLocationTextBox.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.newBookLocationTextBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.newBookLocationTextBox.Location = new System.Drawing.Point(110, 274);
            this.newBookLocationTextBox.MaxLength = 100;
            this.newBookLocationTextBox.Name = "newBookLocationTextBox";
            this.newBookLocationTextBox.Size = new System.Drawing.Size(144, 27);
            this.newBookLocationTextBox.TabIndex = 35;
            // 
            // addBookButton
            // 
            this.addBookButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.addBookButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addBookButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.addBookButton.FlatAppearance.BorderSize = 0;
            this.addBookButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addBookButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.addBookButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.addBookButton.Location = new System.Drawing.Point(110, 341);
            this.addBookButton.Name = "addBookButton";
            this.addBookButton.Size = new System.Drawing.Size(105, 32);
            this.addBookButton.TabIndex = 23;
            this.addBookButton.Text = "新增图书";
            this.addBookButton.UseVisualStyleBackColor = false;
            this.addBookButton.Click += new System.EventHandler(this.addBookButton_Click);
            // 
            // booksGrid
            // 
            this.booksGrid.AllowUserToAddRows = false;
            this.booksGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.booksGrid.BackgroundColor = System.Drawing.Color.White;
            this.booksGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.booksGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.booksGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.booksGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9});
            this.booksGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.booksGrid.Location = new System.Drawing.Point(6, 53);
            this.booksGrid.Margin = new System.Windows.Forms.Padding(2);
            this.booksGrid.Name = "booksGrid";
            this.booksGrid.RowTemplate.Height = 27;
            this.booksGrid.Size = new System.Drawing.Size(528, 402);
            this.booksGrid.TabIndex = 17;
            this.booksGrid.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.booksGrid_CellClick);
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "BookId";
            this.Column5.HeaderText = "图书编号";
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.DataPropertyName = "BookTitle";
            this.Column6.HeaderText = "书名";
            this.Column6.Name = "Column6";
            // 
            // Column7
            // 
            this.Column7.DataPropertyName = "Author";
            this.Column7.HeaderText = "作者";
            this.Column7.Name = "Column7";
            // 
            // Column8
            // 
            this.Column8.DataPropertyName = "Publisher";
            this.Column8.HeaderText = "出版社";
            this.Column8.Name = "Column8";
            // 
            // Column9
            // 
            this.Column9.DataPropertyName = "Location";
            this.Column9.HeaderText = "馆藏位置";
            this.Column9.Name = "Column9";
            // 
            // isbnFilterCaption
            // 
            this.isbnFilterCaption.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.isbnFilterCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.isbnFilterCaption.Location = new System.Drawing.Point(19, 18);
            this.isbnFilterCaption.Name = "isbnFilterCaption";
            this.isbnFilterCaption.Size = new System.Drawing.Size(81, 24);
            this.isbnFilterCaption.TabIndex = 14;
            this.isbnFilterCaption.Text = "图书编号:";
            // 
            // isbnFilter
            // 
            this.isbnFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.isbnFilter.Font = new System.Drawing.Font("Microsoft YaHei", 10.5F);
            this.isbnFilter.Location = new System.Drawing.Point(106, 16);
            this.isbnFilter.Name = "isbnFilter";
            this.isbnFilter.Size = new System.Drawing.Size(179, 26);
            this.isbnFilter.TabIndex = 15;
            // 
            // searchBooksButton
            // 
            this.searchBooksButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.searchBooksButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchBooksButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.searchBooksButton.FlatAppearance.BorderSize = 0;
            this.searchBooksButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchBooksButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.searchBooksButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.searchBooksButton.Location = new System.Drawing.Point(307, 13);
            this.searchBooksButton.Name = "searchBooksButton";
            this.searchBooksButton.Size = new System.Drawing.Size(81, 31);
            this.searchBooksButton.TabIndex = 16;
            this.searchBooksButton.Text = "查询";
            this.searchBooksButton.UseVisualStyleBackColor = false;
            this.searchBooksButton.Click += new System.EventHandler(this.searchBooksButton_Click_1);
            // 
            // borrowQueryPage
            // 
            this.borrowQueryPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.borrowQueryPage.Controls.Add(this.label18);
            this.borrowQueryPage.Controls.Add(this.startDatePickerCaption);
            this.borrowQueryPage.Controls.Add(this.startDatePicker);
            this.borrowQueryPage.Controls.Add(this.endDatePickerCaption);
            this.borrowQueryPage.Controls.Add(this.endDatePicker);
            this.borrowQueryPage.Controls.Add(this.searchBorrowByDateButton);
            this.borrowQueryPage.Controls.Add(this.label17);
            this.borrowQueryPage.Controls.Add(this.statReaderCaption);
            this.borrowQueryPage.Controls.Add(this.statReaderId);
            this.borrowQueryPage.Controls.Add(this.searchBorrowByReaderButton);
            this.borrowQueryPage.Controls.Add(this.statisticsSummary);
            this.borrowQueryPage.Controls.Add(this.borrowRecordsGrid);
            this.borrowQueryPage.Controls.Add(this.statListTitle);
            this.borrowQueryPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.borrowQueryPage.Location = new System.Drawing.Point(4, 46);
            this.borrowQueryPage.Margin = new System.Windows.Forms.Padding(2);
            this.borrowQueryPage.Name = "borrowQueryPage";
            this.borrowQueryPage.Padding = new System.Windows.Forms.Padding(2);
            this.borrowQueryPage.Size = new System.Drawing.Size(892, 441);
            this.borrowQueryPage.TabIndex = 3;
            this.borrowQueryPage.Text = "借阅查询";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(20, 70);
            this.label18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(174, 20);
            this.label18.TabIndex = 34;
            this.label18.Text = "按借出日期查询借阅记录";
            // 
            // startDatePickerCaption
            // 
            this.startDatePickerCaption.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.startDatePickerCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.startDatePickerCaption.Location = new System.Drawing.Point(220, 49);
            this.startDatePickerCaption.Name = "startDatePickerCaption";
            this.startDatePickerCaption.Size = new System.Drawing.Size(140, 18);
            this.startDatePickerCaption.TabIndex = 25;
            this.startDatePickerCaption.Text = "开始日期";
            // 
            // startDatePicker
            // 
            this.startDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startDatePicker.Location = new System.Drawing.Point(222, 70);
            this.startDatePicker.Name = "startDatePicker";
            this.startDatePicker.Size = new System.Drawing.Size(138, 27);
            this.startDatePicker.TabIndex = 26;
            // 
            // endDatePickerCaption
            // 
            this.endDatePickerCaption.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.endDatePickerCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.endDatePickerCaption.Location = new System.Drawing.Point(411, 47);
            this.endDatePickerCaption.Name = "endDatePickerCaption";
            this.endDatePickerCaption.Size = new System.Drawing.Size(140, 18);
            this.endDatePickerCaption.TabIndex = 27;
            this.endDatePickerCaption.Text = "结束日期";
            // 
            // endDatePicker
            // 
            this.endDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.endDatePicker.Location = new System.Drawing.Point(413, 68);
            this.endDatePicker.Name = "endDatePicker";
            this.endDatePicker.Size = new System.Drawing.Size(138, 27);
            this.endDatePicker.TabIndex = 28;
            // 
            // searchBorrowByDateButton
            // 
            this.searchBorrowByDateButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.searchBorrowByDateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchBorrowByDateButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.searchBorrowByDateButton.FlatAppearance.BorderSize = 0;
            this.searchBorrowByDateButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchBorrowByDateButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.searchBorrowByDateButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.searchBorrowByDateButton.Location = new System.Drawing.Point(588, 64);
            this.searchBorrowByDateButton.Name = "searchBorrowByDateButton";
            this.searchBorrowByDateButton.Size = new System.Drawing.Size(94, 31);
            this.searchBorrowByDateButton.TabIndex = 33;
            this.searchBorrowByDateButton.Text = "查询";
            this.searchBorrowByDateButton.UseVisualStyleBackColor = false;
            this.searchBorrowByDateButton.Click += new System.EventHandler(this.searchBorrowByDateButton_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(20, 117);
            this.label17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(129, 20);
            this.label17.TabIndex = 24;
            this.label17.Text = "查询读者借阅记录";
            // 
            // statReaderCaption
            // 
            this.statReaderCaption.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.statReaderCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.statReaderCaption.Location = new System.Drawing.Point(172, 117);
            this.statReaderCaption.Name = "statReaderCaption";
            this.statReaderCaption.Size = new System.Drawing.Size(70, 18);
            this.statReaderCaption.TabIndex = 19;
            this.statReaderCaption.Text = "读者编号";
            // 
            // statReaderId
            // 
            this.statReaderId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.statReaderId.Font = new System.Drawing.Font("Microsoft YaHei", 10.5F);
            this.statReaderId.Location = new System.Drawing.Point(265, 113);
            this.statReaderId.Name = "statReaderId";
            this.statReaderId.Size = new System.Drawing.Size(132, 26);
            this.statReaderId.TabIndex = 20;
            // 
            // searchBorrowByReaderButton
            // 
            this.searchBorrowByReaderButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.searchBorrowByReaderButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchBorrowByReaderButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.searchBorrowByReaderButton.FlatAppearance.BorderSize = 0;
            this.searchBorrowByReaderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchBorrowByReaderButton.Font = new System.Drawing.Font("Microsoft YaHei", 11F);
            this.searchBorrowByReaderButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.searchBorrowByReaderButton.Location = new System.Drawing.Point(432, 112);
            this.searchBorrowByReaderButton.Name = "searchBorrowByReaderButton";
            this.searchBorrowByReaderButton.Size = new System.Drawing.Size(94, 31);
            this.searchBorrowByReaderButton.TabIndex = 23;
            this.searchBorrowByReaderButton.Text = "查询";
            this.searchBorrowByReaderButton.UseVisualStyleBackColor = false;
            this.searchBorrowByReaderButton.Click += new System.EventHandler(this.searchBorrowByReaderButton_Click);
            // 
            // statisticsSummary
            // 
            this.statisticsSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(239)))), ((int)(((byte)(229)))));
            this.statisticsSummary.Controls.Add(this.metricTitle0);
            this.statisticsSummary.Controls.Add(this.metricValue0);
            this.statisticsSummary.Controls.Add(this.metricSeparator0);
            this.statisticsSummary.Controls.Add(this.metricTitle1);
            this.statisticsSummary.Controls.Add(this.metricValue1);
            this.statisticsSummary.Controls.Add(this.metricSeparator1);
            this.statisticsSummary.Controls.Add(this.metricTitle2);
            this.statisticsSummary.Controls.Add(this.metricValue2);
            this.statisticsSummary.Controls.Add(this.metricSeparator2);
            this.statisticsSummary.Controls.Add(this.metricTitle3);
            this.statisticsSummary.Controls.Add(this.metricValue3);
            this.statisticsSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.statisticsSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.statisticsSummary.Location = new System.Drawing.Point(2, 2);
            this.statisticsSummary.Name = "statisticsSummary";
            this.statisticsSummary.Size = new System.Drawing.Size(888, 42);
            this.statisticsSummary.TabIndex = 18;
            // 
            // metricTitle0
            // 
            this.metricTitle0.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.metricTitle0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.metricTitle0.Location = new System.Drawing.Point(16, 11);
            this.metricTitle0.Name = "metricTitle0";
            this.metricTitle0.Size = new System.Drawing.Size(103, 20);
            this.metricTitle0.TabIndex = 0;
            this.metricTitle0.Text = "借出";
            // 
            // metricValue0
            // 
            this.metricValue0.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Bold);
            this.metricValue0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.metricValue0.Location = new System.Drawing.Point(134, 7);
            this.metricValue0.Name = "metricValue0";
            this.metricValue0.Size = new System.Drawing.Size(55, 25);
            this.metricValue0.TabIndex = 1;
            this.metricValue0.Text = "—";
            // 
            // metricSeparator0
            // 
            this.metricSeparator0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(228)))), ((int)(((byte)(222)))));
            this.metricSeparator0.Location = new System.Drawing.Point(191, 10);
            this.metricSeparator0.Name = "metricSeparator0";
            this.metricSeparator0.Size = new System.Drawing.Size(1, 24);
            this.metricSeparator0.TabIndex = 2;
            // 
            // metricTitle1
            // 
            this.metricTitle1.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.metricTitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.metricTitle1.Location = new System.Drawing.Point(218, 11);
            this.metricTitle1.Name = "metricTitle1";
            this.metricTitle1.Size = new System.Drawing.Size(103, 20);
            this.metricTitle1.TabIndex = 3;
            this.metricTitle1.Text = "归还";
            // 
            // metricValue1
            // 
            this.metricValue1.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Bold);
            this.metricValue1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.metricValue1.Location = new System.Drawing.Point(326, 7);
            this.metricValue1.Name = "metricValue1";
            this.metricValue1.Size = new System.Drawing.Size(55, 25);
            this.metricValue1.TabIndex = 4;
            this.metricValue1.Text = "—";
            // 
            // metricSeparator1
            // 
            this.metricSeparator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(228)))), ((int)(((byte)(222)))));
            this.metricSeparator1.Location = new System.Drawing.Point(393, 10);
            this.metricSeparator1.Name = "metricSeparator1";
            this.metricSeparator1.Size = new System.Drawing.Size(1, 24);
            this.metricSeparator1.TabIndex = 5;
            // 
            // metricTitle2
            // 
            this.metricTitle2.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.metricTitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.metricTitle2.Location = new System.Drawing.Point(421, 11);
            this.metricTitle2.Name = "metricTitle2";
            this.metricTitle2.Size = new System.Drawing.Size(103, 20);
            this.metricTitle2.TabIndex = 6;
            this.metricTitle2.Text = "续借";
            // 
            // metricValue2
            // 
            this.metricValue2.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Bold);
            this.metricValue2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.metricValue2.Location = new System.Drawing.Point(538, 7);
            this.metricValue2.Name = "metricValue2";
            this.metricValue2.Size = new System.Drawing.Size(55, 25);
            this.metricValue2.TabIndex = 7;
            this.metricValue2.Text = "—";
            // 
            // metricSeparator2
            // 
            this.metricSeparator2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(228)))), ((int)(((byte)(222)))));
            this.metricSeparator2.Location = new System.Drawing.Point(595, 10);
            this.metricSeparator2.Name = "metricSeparator2";
            this.metricSeparator2.Size = new System.Drawing.Size(1, 24);
            this.metricSeparator2.TabIndex = 8;
            // 
            // metricTitle3
            // 
            this.metricTitle3.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.metricTitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.metricTitle3.Location = new System.Drawing.Point(621, 11);
            this.metricTitle3.Name = "metricTitle3";
            this.metricTitle3.Size = new System.Drawing.Size(103, 20);
            this.metricTitle3.TabIndex = 9;
            this.metricTitle3.Text = "当前超期";
            // 
            // metricValue3
            // 
            this.metricValue3.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Bold);
            this.metricValue3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(100)))), ((int)(((byte)(82)))));
            this.metricValue3.Location = new System.Drawing.Point(740, 7);
            this.metricValue3.Name = "metricValue3";
            this.metricValue3.Size = new System.Drawing.Size(55, 25);
            this.metricValue3.TabIndex = 10;
            this.metricValue3.Text = "—";
            // 
            // borrowRecordsGrid
            // 
            this.borrowRecordsGrid.AllowUserToAddRows = false;
            this.borrowRecordsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.borrowRecordsGrid.BackgroundColor = System.Drawing.Color.White;
            this.borrowRecordsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.borrowRecordsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.borrowRecordsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.borrowRecordsGrid.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.borrowRecordsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.borrowRecordsGrid.Location = new System.Drawing.Point(2, 181);
            this.borrowRecordsGrid.Margin = new System.Windows.Forms.Padding(2);
            this.borrowRecordsGrid.Name = "borrowRecordsGrid";
            this.borrowRecordsGrid.RowTemplate.Height = 27;
            this.borrowRecordsGrid.Size = new System.Drawing.Size(888, 258);
            this.borrowRecordsGrid.TabIndex = 17;
            // 
            // statListTitle
            // 
            this.statListTitle.Font = new System.Drawing.Font("Microsoft YaHei", 13F, System.Drawing.FontStyle.Bold);
            this.statListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(48)))));
            this.statListTitle.Location = new System.Drawing.Point(7, 142);
            this.statListTitle.Name = "statListTitle";
            this.statListTitle.Size = new System.Drawing.Size(94, 24);
            this.statListTitle.TabIndex = 16;
            this.statListTitle.Text = "借阅流水";
            // 
            // settingsPage
            // 
            this.settingsPage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.settingsPage.Controls.Add(this.settingsLayout);
            this.settingsPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.settingsPage.Location = new System.Drawing.Point(4, 46);
            this.settingsPage.Margin = new System.Windows.Forms.Padding(2);
            this.settingsPage.Name = "settingsPage";
            this.settingsPage.Padding = new System.Windows.Forms.Padding(2);
            this.settingsPage.Size = new System.Drawing.Size(892, 441);
            this.settingsPage.TabIndex = 4;
            this.settingsPage.Text = "系统设置";
            // 
            // settingsLayout
            // 
            this.settingsLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.settingsLayout.ColumnCount = 2;
            this.settingsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.settingsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.settingsLayout.Controls.Add(this.borrowSettingsPanel, 0, 0);
            this.settingsLayout.Controls.Add(this.administratorSettingsPanel, 0, 1);
            this.settingsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsLayout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.settingsLayout.Location = new System.Drawing.Point(2, 2);
            this.settingsLayout.Margin = new System.Windows.Forms.Padding(2);
            this.settingsLayout.Name = "settingsLayout";
            this.settingsLayout.RowCount = 2;
            this.settingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.settingsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.settingsLayout.Size = new System.Drawing.Size(888, 437);
            this.settingsLayout.TabIndex = 0;
            // 
            // borrowSettingsPanel
            // 
            this.borrowSettingsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.borrowSettingsPanel.Controls.Add(this.saveBorrowSettingsButton);
            this.borrowSettingsPanel.Controls.Add(this.maxBooksNumericCaption);
            this.borrowSettingsPanel.Controls.Add(this.maxBooksNumeric);
            this.borrowSettingsPanel.Controls.Add(this.maxBooksNumericUnit);
            this.borrowSettingsPanel.Controls.Add(this.loanDaysNumericCaption);
            this.borrowSettingsPanel.Controls.Add(this.loanDaysNumeric);
            this.borrowSettingsPanel.Controls.Add(this.loanDaysNumericUnit);
            this.borrowSettingsPanel.Controls.Add(this.renewCountNumericCaption);
            this.borrowSettingsPanel.Controls.Add(this.renewCountNumeric);
            this.borrowSettingsPanel.Controls.Add(this.renewCountNumericUnit);
            this.borrowSettingsPanel.Controls.Add(this.renewDaysNumericCaption);
            this.borrowSettingsPanel.Controls.Add(this.renewDaysNumeric);
            this.borrowSettingsPanel.Controls.Add(this.renewDaysNumericUnit);
            this.borrowSettingsPanel.Controls.Add(this.label15);
            this.borrowSettingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.borrowSettingsPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.borrowSettingsPanel.Location = new System.Drawing.Point(2, 2);
            this.borrowSettingsPanel.Margin = new System.Windows.Forms.Padding(2);
            this.borrowSettingsPanel.Name = "borrowSettingsPanel";
            this.borrowSettingsPanel.Size = new System.Drawing.Size(440, 214);
            this.borrowSettingsPanel.TabIndex = 0;
            // 
            // saveBorrowSettingsButton
            // 
            this.saveBorrowSettingsButton.Location = new System.Drawing.Point(317, 167);
            this.saveBorrowSettingsButton.Name = "saveBorrowSettingsButton";
            this.saveBorrowSettingsButton.Size = new System.Drawing.Size(106, 33);
            this.saveBorrowSettingsButton.TabIndex = 25;
            this.saveBorrowSettingsButton.Text = "保存设置";
            this.saveBorrowSettingsButton.UseVisualStyleBackColor = true;
            this.saveBorrowSettingsButton.Click += new System.EventHandler(this.saveBorrowSettingsButton_Click);
            // 
            // maxBooksNumericCaption
            // 
            this.maxBooksNumericCaption.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.maxBooksNumericCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.maxBooksNumericCaption.Location = new System.Drawing.Point(28, 42);
            this.maxBooksNumericCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.maxBooksNumericCaption.Name = "maxBooksNumericCaption";
            this.maxBooksNumericCaption.Size = new System.Drawing.Size(85, 25);
            this.maxBooksNumericCaption.TabIndex = 13;
            this.maxBooksNumericCaption.Text = "借阅上限";
            // 
            // maxBooksNumeric
            // 
            this.maxBooksNumeric.Location = new System.Drawing.Point(123, 42);
            this.maxBooksNumeric.Margin = new System.Windows.Forms.Padding(4);
            this.maxBooksNumeric.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.maxBooksNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.maxBooksNumeric.Name = "maxBooksNumeric";
            this.maxBooksNumeric.Size = new System.Drawing.Size(130, 27);
            this.maxBooksNumeric.TabIndex = 14;
            this.maxBooksNumeric.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // maxBooksNumericUnit
            // 
            this.maxBooksNumericUnit.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.maxBooksNumericUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(48)))));
            this.maxBooksNumericUnit.Location = new System.Drawing.Point(274, 42);
            this.maxBooksNumericUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.maxBooksNumericUnit.Name = "maxBooksNumericUnit";
            this.maxBooksNumericUnit.Size = new System.Drawing.Size(27, 25);
            this.maxBooksNumericUnit.TabIndex = 15;
            this.maxBooksNumericUnit.Text = "册";
            // 
            // loanDaysNumericCaption
            // 
            this.loanDaysNumericCaption.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.loanDaysNumericCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.loanDaysNumericCaption.Location = new System.Drawing.Point(28, 79);
            this.loanDaysNumericCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.loanDaysNumericCaption.Name = "loanDaysNumericCaption";
            this.loanDaysNumericCaption.Size = new System.Drawing.Size(85, 25);
            this.loanDaysNumericCaption.TabIndex = 16;
            this.loanDaysNumericCaption.Text = "借阅期限";
            // 
            // loanDaysNumeric
            // 
            this.loanDaysNumeric.Location = new System.Drawing.Point(123, 76);
            this.loanDaysNumeric.Margin = new System.Windows.Forms.Padding(4);
            this.loanDaysNumeric.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.loanDaysNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.loanDaysNumeric.Name = "loanDaysNumeric";
            this.loanDaysNumeric.Size = new System.Drawing.Size(130, 27);
            this.loanDaysNumeric.TabIndex = 17;
            this.loanDaysNumeric.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // loanDaysNumericUnit
            // 
            this.loanDaysNumericUnit.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.loanDaysNumericUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(48)))));
            this.loanDaysNumericUnit.Location = new System.Drawing.Point(274, 79);
            this.loanDaysNumericUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.loanDaysNumericUnit.Name = "loanDaysNumericUnit";
            this.loanDaysNumericUnit.Size = new System.Drawing.Size(27, 25);
            this.loanDaysNumericUnit.TabIndex = 18;
            this.loanDaysNumericUnit.Text = "天";
            // 
            // renewCountNumericCaption
            // 
            this.renewCountNumericCaption.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.renewCountNumericCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.renewCountNumericCaption.Location = new System.Drawing.Point(28, 115);
            this.renewCountNumericCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.renewCountNumericCaption.Name = "renewCountNumericCaption";
            this.renewCountNumericCaption.Size = new System.Drawing.Size(85, 25);
            this.renewCountNumericCaption.TabIndex = 19;
            this.renewCountNumericCaption.Text = "续借上限";
            // 
            // renewCountNumeric
            // 
            this.renewCountNumeric.Location = new System.Drawing.Point(123, 111);
            this.renewCountNumeric.Margin = new System.Windows.Forms.Padding(4);
            this.renewCountNumeric.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.renewCountNumeric.Name = "renewCountNumeric";
            this.renewCountNumeric.Size = new System.Drawing.Size(130, 27);
            this.renewCountNumeric.TabIndex = 20;
            this.renewCountNumeric.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // renewCountNumericUnit
            // 
            this.renewCountNumericUnit.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.renewCountNumericUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(48)))));
            this.renewCountNumericUnit.Location = new System.Drawing.Point(274, 111);
            this.renewCountNumericUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.renewCountNumericUnit.Name = "renewCountNumericUnit";
            this.renewCountNumericUnit.Size = new System.Drawing.Size(27, 25);
            this.renewCountNumericUnit.TabIndex = 21;
            this.renewCountNumericUnit.Text = "次";
            // 
            // renewDaysNumericCaption
            // 
            this.renewDaysNumericCaption.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.renewDaysNumericCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(128)))), ((int)(((byte)(122)))));
            this.renewDaysNumericCaption.Location = new System.Drawing.Point(28, 151);
            this.renewDaysNumericCaption.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.renewDaysNumericCaption.Name = "renewDaysNumericCaption";
            this.renewDaysNumericCaption.Size = new System.Drawing.Size(85, 25);
            this.renewDaysNumericCaption.TabIndex = 22;
            this.renewDaysNumericCaption.Text = "续借延长";
            // 
            // renewDaysNumeric
            // 
            this.renewDaysNumeric.Location = new System.Drawing.Point(123, 146);
            this.renewDaysNumeric.Margin = new System.Windows.Forms.Padding(4);
            this.renewDaysNumeric.Maximum = new decimal(new int[] {
            3650,
            0,
            0,
            0});
            this.renewDaysNumeric.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.renewDaysNumeric.Name = "renewDaysNumeric";
            this.renewDaysNumeric.Size = new System.Drawing.Size(130, 27);
            this.renewDaysNumeric.TabIndex = 23;
            this.renewDaysNumeric.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // renewDaysNumericUnit
            // 
            this.renewDaysNumericUnit.Font = new System.Drawing.Font("Microsoft YaHei", 10F);
            this.renewDaysNumericUnit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(52)))), ((int)(((byte)(48)))));
            this.renewDaysNumericUnit.Location = new System.Drawing.Point(274, 151);
            this.renewDaysNumericUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.renewDaysNumericUnit.Name = "renewDaysNumericUnit";
            this.renewDaysNumericUnit.Size = new System.Drawing.Size(27, 25);
            this.renewDaysNumericUnit.TabIndex = 24;
            this.renewDaysNumericUnit.Text = "天";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.label15.Location = new System.Drawing.Point(14, 7);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(74, 22);
            this.label15.TabIndex = 0;
            this.label15.Text = "借阅设置";
            // 
            // administratorSettingsPanel
            // 
            this.administratorSettingsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.administratorSettingsPanel.Controls.Add(this.administratorsGrid);
            this.administratorSettingsPanel.Controls.Add(this.label16);
            this.administratorSettingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.administratorSettingsPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(78)))), ((int)(((byte)(59)))));
            this.administratorSettingsPanel.Location = new System.Drawing.Point(2, 220);
            this.administratorSettingsPanel.Margin = new System.Windows.Forms.Padding(2);
            this.administratorSettingsPanel.Name = "administratorSettingsPanel";
            this.administratorSettingsPanel.Size = new System.Drawing.Size(440, 215);
            this.administratorSettingsPanel.TabIndex = 1;
            // 
            // administratorsGrid
            // 
            this.administratorsGrid.AllowUserToAddRows = false;
            this.administratorsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.administratorsGrid.BackgroundColor = System.Drawing.Color.White;
            this.administratorsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.administratorsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.administratorsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.administratorsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column10,
            this.Column11});
            this.administratorsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(227)))), ((int)(((byte)(216)))));
            this.administratorsGrid.Location = new System.Drawing.Point(0, 32);
            this.administratorsGrid.Margin = new System.Windows.Forms.Padding(2);
            this.administratorsGrid.Name = "administratorsGrid";
            this.administratorsGrid.RowTemplate.Height = 27;
            this.administratorsGrid.Size = new System.Drawing.Size(440, 110);
            this.administratorsGrid.TabIndex = 1;
            // 
            // Column10
            // 
            this.Column10.DataPropertyName = "UserName";
            this.Column10.HeaderText = "账号";
            this.Column10.Name = "Column10";
            // 
            // Column11
            // 
            this.Column11.DataPropertyName = "Password";
            this.Column11.HeaderText = "密码";
            this.Column11.Name = "Column11";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.label16.Location = new System.Drawing.Point(14, 7);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(90, 22);
            this.label16.TabIndex = 0;
            this.label16.Text = "管理员设置";
            // 
            // ManagerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.managerTabs);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ManagerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manager";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ManagerForm_FormClosing);
            this.VisibleChanged += new System.EventHandler(this.ManagerForm_VisibleChanged);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.managerTabs.ResumeLayout(false);
            this.readerManagementPage.ResumeLayout(false);
            this.readerEditorTabs.ResumeLayout(false);
            this.editReaderPage.ResumeLayout(false);
            this.editReaderPage.PerformLayout();
            this.addReaderPage.ResumeLayout(false);
            this.addReaderPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.readersGrid)).EndInit();
            this.irisRegistrationPage.ResumeLayout(false);
            this.irisRegistrationPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.irisReadersGrid)).EndInit();
            this.irisRegistrationPanel.ResumeLayout(false);
            this.irisRegistrationPanel.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.axIrisingFramework1)).EndInit();
            this.bookManagementPage.ResumeLayout(false);
            this.bookManagementPage.PerformLayout();
            this.bookEditorTabs.ResumeLayout(false);
            this.editBookPage.ResumeLayout(false);
            this.editBookPage.PerformLayout();
            this.addBookPage.ResumeLayout(false);
            this.addBookPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.booksGrid)).EndInit();
            this.borrowQueryPage.ResumeLayout(false);
            this.borrowQueryPage.PerformLayout();
            this.statisticsSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.borrowRecordsGrid)).EndInit();
            this.settingsPage.ResumeLayout(false);
            this.settingsLayout.ResumeLayout(false);
            this.borrowSettingsPanel.ResumeLayout(false);
            this.borrowSettingsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxBooksNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loanDaysNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.renewCountNumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.renewDaysNumeric)).EndInit();
            this.administratorSettingsPanel.ResumeLayout(false);
            this.administratorSettingsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.administratorsGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button minimizeButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.TabControl managerTabs;
        private System.Windows.Forms.TabPage readerManagementPage;
        private System.Windows.Forms.TabPage irisRegistrationPage;
        private System.Windows.Forms.TabPage bookManagementPage;
        private System.Windows.Forms.TabPage borrowQueryPage;
        private System.Windows.Forms.TabPage settingsPage;
        private System.Windows.Forms.DataGridView readersGrid;
        private System.Windows.Forms.DataGridView irisReadersGrid;
        private System.Windows.Forms.Panel irisRegistrationPanel;
        private System.Windows.Forms.Panel panel4;
        private AxIRISINGFRAMEWORKLib.AxIrisingFramework axIrisingFramework1;
        private System.Windows.Forms.Button connectDeviceButton;
        private System.Windows.Forms.Button startRegistrationButton;
        private System.Windows.Forms.Button deleteIrisButton;
        private System.Windows.Forms.Label selectedReaderIdLabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label selectedReaderNameLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button searchIrisReaderButton;
        private System.Windows.Forms.TextBox irisReaderIdTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabControl readerEditorTabs;
        private System.Windows.Forms.TabPage editReaderPage;
        private System.Windows.Forms.Button deleteReaderButton;
        private System.Windows.Forms.Button saveReaderButton;
        private System.Windows.Forms.Label readerIdTextBoxCaption;
        private System.Windows.Forms.TextBox readerIdTextBox;
        private System.Windows.Forms.Label readerNameTextBoxCaption;
        private System.Windows.Forms.TextBox readerNameTextBox;
        private System.Windows.Forms.Label departmentTextBoxCaption;
        private System.Windows.Forms.TextBox departmentTextBox;
        private System.Windows.Forms.TabPage addReaderPage;
        private System.Windows.Forms.Button newReaderButton;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox newReaderIdTextBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox newReaderNameTextBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox newReaderClassTextBox;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.DataGridView booksGrid;
        private System.Windows.Forms.Label isbnFilterCaption;
        private System.Windows.Forms.TextBox isbnFilter;
        private System.Windows.Forms.Button searchBooksButton;
        private System.Windows.Forms.TabControl bookEditorTabs;
        private System.Windows.Forms.TabPage editBookPage;
        private System.Windows.Forms.Label isbnTextBoxCaption;
        private System.Windows.Forms.TextBox isbnTextBox;
        private System.Windows.Forms.Label bookTitleTextBoxCaption;
        private System.Windows.Forms.TextBox bookTitleTextBox;
        private System.Windows.Forms.Label authorTextBoxCaption;
        private System.Windows.Forms.TextBox authorTextBox;
        private System.Windows.Forms.Label publisherTextBoxCaption;
        private System.Windows.Forms.TextBox publisherTextBox;
        private System.Windows.Forms.Label LocationTextBoxCaption;
        private System.Windows.Forms.TextBox LocationTextBox;
        private System.Windows.Forms.Button deleteBookButton;
        private System.Windows.Forms.Button saveBookButton;
        private System.Windows.Forms.TabPage addBookPage;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox newBookIdTextBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox newBookTitleTextBox;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox newBookAuthorTextBox;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox newBookPublisherTextBox;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox newBookLocationTextBox;
        private System.Windows.Forms.Button addBookButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.TableLayoutPanel settingsLayout;
        private System.Windows.Forms.Panel borrowSettingsPanel;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel administratorSettingsPanel;
        private System.Windows.Forms.DataGridView administratorsGrid;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label statReaderCaption;
        private System.Windows.Forms.TextBox statReaderId;
        private System.Windows.Forms.Button searchBorrowByReaderButton;
        private System.Windows.Forms.Panel statisticsSummary;
        private System.Windows.Forms.Label metricTitle0;
        private System.Windows.Forms.Label metricValue0;
        private System.Windows.Forms.Panel metricSeparator0;
        private System.Windows.Forms.Label metricTitle1;
        private System.Windows.Forms.Label metricValue1;
        private System.Windows.Forms.Panel metricSeparator1;
        private System.Windows.Forms.Label metricTitle2;
        private System.Windows.Forms.Label metricValue2;
        private System.Windows.Forms.Panel metricSeparator2;
        private System.Windows.Forms.Label metricTitle3;
        private System.Windows.Forms.Label metricValue3;
        private System.Windows.Forms.DataGridView borrowRecordsGrid;
        private System.Windows.Forms.Label statListTitle;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label startDatePickerCaption;
        private System.Windows.Forms.DateTimePicker startDatePicker;
        private System.Windows.Forms.Label endDatePickerCaption;
        private System.Windows.Forms.DateTimePicker endDatePicker;
        private System.Windows.Forms.Button searchBorrowByDateButton;
        private System.Windows.Forms.Label maxBooksNumericCaption;
        private System.Windows.Forms.NumericUpDown maxBooksNumeric;
        private System.Windows.Forms.Label maxBooksNumericUnit;
        private System.Windows.Forms.Label loanDaysNumericCaption;
        private System.Windows.Forms.NumericUpDown loanDaysNumeric;
        private System.Windows.Forms.Label loanDaysNumericUnit;
        private System.Windows.Forms.Label renewCountNumericCaption;
        private System.Windows.Forms.NumericUpDown renewCountNumeric;
        private System.Windows.Forms.Label renewCountNumericUnit;
        private System.Windows.Forms.Label renewDaysNumericCaption;
        private System.Windows.Forms.NumericUpDown renewDaysNumeric;
        private System.Windows.Forms.Label renewDaysNumericUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Button saveBorrowSettingsButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReaderNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn ReaderName;
        private System.Windows.Forms.DataGridViewTextBoxColumn IrisState;
    }
}
