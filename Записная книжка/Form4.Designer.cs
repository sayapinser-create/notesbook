namespace notesbook
{
    partial class Form4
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnAdminLogout = new System.Windows.Forms.Button();
            this.tabControlAdmin = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.btnEditCategory = new System.Windows.Forms.Button();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvEntries = new System.Windows.Forms.DataGridView();
            this.lblEntryUserId = new System.Windows.Forms.Label();
            this.txtEntryUserId = new System.Windows.Forms.TextBox();
            this.lblEntryCategoryId = new System.Windows.Forms.Label();
            this.txtEntryCategoryId = new System.Windows.Forms.TextBox();
            this.lblEntryPriorityId = new System.Windows.Forms.Label();
            this.txtEntryPriorityId = new System.Windows.Forms.TextBox();
            this.lblEntryStatusId = new System.Windows.Forms.Label();
            this.txtEntryStatusId = new System.Windows.Forms.TextBox();
            this.lblEntryStart = new System.Windows.Forms.Label();
            this.dtpEntryStart = new System.Windows.Forms.DateTimePicker();
            this.lblEntryEnd = new System.Windows.Forms.Label();
            this.dtpEntryEnd = new System.Windows.Forms.DateTimePicker();
            this.lblEntryTitle = new System.Windows.Forms.Label();
            this.txtEntryTitle = new System.Windows.Forms.TextBox();
            this.lblEntryText = new System.Windows.Forms.Label();
            this.txtEntryText = new System.Windows.Forms.TextBox();
            this.btnAddEntry = new System.Windows.Forms.Button();
            this.btnEditEntry = new System.Windows.Forms.Button();
            this.btnDeleteEntry = new System.Windows.Forms.Button();
            this.btnClearEntry = new System.Windows.Forms.Button();
            this.btnRefreshEntries = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnDropTable = new System.Windows.Forms.Button();
            this.dgvTables = new System.Windows.Forms.DataGridView();
            this.btnCreateTable = new System.Windows.Forms.Button();
            this.txtNewTableName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.grpStatQuery = new System.Windows.Forms.GroupBox();
            this.chkStatDateFilter = new System.Windows.Forms.CheckBox();
            this.lblStatFrom = new System.Windows.Forms.Label();
            this.dtpStatFrom = new System.Windows.Forms.DateTimePicker();
            this.lblStatTo = new System.Windows.Forms.Label();
            this.dtpStatTo = new System.Windows.Forms.DateTimePicker();
            this.lblStatUser = new System.Windows.Forms.Label();
            this.cmbStatUser = new System.Windows.Forms.ComboBox();
            this.lblStatCat = new System.Windows.Forms.Label();
            this.cmbStatCategory = new System.Windows.Forms.ComboBox();
            this.lblStatChartType = new System.Windows.Forms.Label();
            this.cmbStatChartMode = new System.Windows.Forms.ComboBox();
            this.btnResetStatFilter = new System.Windows.Forms.Button();
            this.chartStats = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.lblStatInProgress = new System.Windows.Forms.Label();
            this.lblStatOverdue = new System.Windows.Forms.Label();
            this.lblStatCompleted = new System.Windows.Forms.Label();
            this.lblStatNotes = new System.Windows.Forms.Label();
            this.lblStatUsers = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabControlAdmin.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.grpStatQuery.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStats)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Администратор";
            // 
            // btnAdminLogout
            // 
            this.btnAdminLogout.Location = new System.Drawing.Point(868, 12);
            this.btnAdminLogout.Name = "btnAdminLogout";
            this.btnAdminLogout.Size = new System.Drawing.Size(100, 30);
            this.btnAdminLogout.TabIndex = 1;
            this.btnAdminLogout.Text = "Выйти";
            this.btnAdminLogout.UseVisualStyleBackColor = true;
            this.btnAdminLogout.Click += new System.EventHandler(this.btnAdminLogout_Click);
            // 
            // tabControlAdmin
            // 
            this.tabControlAdmin.Controls.Add(this.tabPage1);
            this.tabControlAdmin.Controls.Add(this.tabPage2);
            this.tabControlAdmin.Controls.Add(this.tabPage3);
            this.tabControlAdmin.Controls.Add(this.tabPage4);
            this.tabControlAdmin.Location = new System.Drawing.Point(13, 52);
            this.tabControlAdmin.Name = "tabControlAdmin";
            this.tabControlAdmin.SelectedIndex = 0;
            this.tabControlAdmin.Size = new System.Drawing.Size(955, 488);
            this.tabControlAdmin.TabIndex = 2;
            this.tabControlAdmin.SelectedIndexChanged += new System.EventHandler(this.tabControlAdmin_SelectedIndexChanged);
            // 
            // tabPage1 (Категории)
            // 
            this.tabPage1.Controls.Add(this.btnDeleteCategory);
            this.tabPage1.Controls.Add(this.btnEditCategory);
            this.tabPage1.Controls.Add(this.btnAddCategory);
            this.tabPage1.Controls.Add(this.txtCategoryName);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.dgvCategories);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(947, 455);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Категории";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // btnDeleteCategory
            // 
            this.btnDeleteCategory.Location = new System.Drawing.Point(245, 328);
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Size = new System.Drawing.Size(89, 28);
            this.btnDeleteCategory.TabIndex = 5;
            this.btnDeleteCategory.Text = "Удалить";
            this.btnDeleteCategory.UseVisualStyleBackColor = true;
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);
            // 
            // btnEditCategory
            // 
            this.btnEditCategory.Location = new System.Drawing.Point(134, 325);
            this.btnEditCategory.Name = "btnEditCategory";
            this.btnEditCategory.Size = new System.Drawing.Size(105, 31);
            this.btnEditCategory.TabIndex = 4;
            this.btnEditCategory.Text = "Изменить";
            this.btnEditCategory.UseVisualStyleBackColor = true;
            this.btnEditCategory.Click += new System.EventHandler(this.btnEditCategory_Click);
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.Location = new System.Drawing.Point(22, 325);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(105, 31);
            this.btnAddCategory.TabIndex = 3;
            this.btnAddCategory.Text = "Добавить";
            this.btnAddCategory.UseVisualStyleBackColor = true;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            // 
            // txtCategoryName
            // 
            this.txtCategoryName.Location = new System.Drawing.Point(134, 274);
            this.txtCategoryName.Name = "txtCategoryName";
            this.txtCategoryName.Size = new System.Drawing.Size(185, 26);
            this.txtCategoryName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 274);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Название:";
            // 
            // dgvCategories
            // 
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategories.Location = new System.Drawing.Point(22, 26);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.RowHeadersWidth = 62;
            this.dgvCategories.RowTemplate.Height = 28;
            this.dgvCategories.Size = new System.Drawing.Size(353, 217);
            this.dgvCategories.TabIndex = 0;
            this.dgvCategories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategories_CellClick);
            // 
            // tabPage2 (Записи — CRUD по строкам entries)
            // 
            this.tabPage2.Controls.Add(this.btnRefreshEntries);
            this.tabPage2.Controls.Add(this.btnClearEntry);
            this.tabPage2.Controls.Add(this.btnDeleteEntry);
            this.tabPage2.Controls.Add(this.btnEditEntry);
            this.tabPage2.Controls.Add(this.btnAddEntry);
            this.tabPage2.Controls.Add(this.txtEntryText);
            this.tabPage2.Controls.Add(this.lblEntryText);
            this.tabPage2.Controls.Add(this.txtEntryTitle);
            this.tabPage2.Controls.Add(this.lblEntryTitle);
            this.tabPage2.Controls.Add(this.dtpEntryEnd);
            this.tabPage2.Controls.Add(this.lblEntryEnd);
            this.tabPage2.Controls.Add(this.dtpEntryStart);
            this.tabPage2.Controls.Add(this.lblEntryStart);
            this.tabPage2.Controls.Add(this.txtEntryStatusId);
            this.tabPage2.Controls.Add(this.lblEntryStatusId);
            this.tabPage2.Controls.Add(this.txtEntryPriorityId);
            this.tabPage2.Controls.Add(this.lblEntryPriorityId);
            this.tabPage2.Controls.Add(this.txtEntryCategoryId);
            this.tabPage2.Controls.Add(this.lblEntryCategoryId);
            this.tabPage2.Controls.Add(this.txtEntryUserId);
            this.tabPage2.Controls.Add(this.lblEntryUserId);
            this.tabPage2.Controls.Add(this.dgvEntries);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(947, 455);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Записи";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvEntries
            // 
            this.dgvEntries.AllowUserToAddRows = false;
            this.dgvEntries.AllowUserToDeleteRows = false;
            this.dgvEntries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntries.Location = new System.Drawing.Point(14, 12);
            this.dgvEntries.MultiSelect = false;
            this.dgvEntries.Name = "dgvEntries";
            this.dgvEntries.ReadOnly = true;
            this.dgvEntries.RowHeadersWidth = 51;
            this.dgvEntries.RowTemplate.Height = 26;
            this.dgvEntries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEntries.Size = new System.Drawing.Size(918, 250);
            this.dgvEntries.TabIndex = 0;
            this.dgvEntries.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEntries_CellClick);
            // 
            // lblEntryUserId
            // 
            this.lblEntryUserId.AutoSize = true;
            this.lblEntryUserId.Location = new System.Drawing.Point(14, 280);
            this.lblEntryUserId.Name = "lblEntryUserId";
            this.lblEntryUserId.Size = new System.Drawing.Size(75, 20);
            this.lblEntryUserId.TabIndex = 1;
            this.lblEntryUserId.Text = "ID польз.:";
            // 
            // txtEntryUserId
            // 
            this.txtEntryUserId.Location = new System.Drawing.Point(94, 277);
            this.txtEntryUserId.Name = "txtEntryUserId";
            this.txtEntryUserId.Size = new System.Drawing.Size(58, 26);
            this.txtEntryUserId.TabIndex = 2;
            // 
            // lblEntryCategoryId
            // 
            this.lblEntryCategoryId.AutoSize = true;
            this.lblEntryCategoryId.Location = new System.Drawing.Point(162, 280);
            this.lblEntryCategoryId.Name = "lblEntryCategoryId";
            this.lblEntryCategoryId.Size = new System.Drawing.Size(72, 20);
            this.lblEntryCategoryId.TabIndex = 3;
            this.lblEntryCategoryId.Text = "ID катег.:";
            // 
            // txtEntryCategoryId
            // 
            this.txtEntryCategoryId.Location = new System.Drawing.Point(238, 277);
            this.txtEntryCategoryId.Name = "txtEntryCategoryId";
            this.txtEntryCategoryId.Size = new System.Drawing.Size(58, 26);
            this.txtEntryCategoryId.TabIndex = 4;
            // 
            // lblEntryPriorityId
            // 
            this.lblEntryPriorityId.AutoSize = true;
            this.lblEntryPriorityId.Location = new System.Drawing.Point(306, 280);
            this.lblEntryPriorityId.Name = "lblEntryPriorityId";
            this.lblEntryPriorityId.Size = new System.Drawing.Size(74, 20);
            this.lblEntryPriorityId.TabIndex = 5;
            this.lblEntryPriorityId.Text = "ID приор.:";
            // 
            // txtEntryPriorityId
            // 
            this.txtEntryPriorityId.Location = new System.Drawing.Point(384, 277);
            this.txtEntryPriorityId.Name = "txtEntryPriorityId";
            this.txtEntryPriorityId.Size = new System.Drawing.Size(58, 26);
            this.txtEntryPriorityId.TabIndex = 6;
            // 
            // lblEntryStatusId
            // 
            this.lblEntryStatusId.AutoSize = true;
            this.lblEntryStatusId.Location = new System.Drawing.Point(452, 280);
            this.lblEntryStatusId.Name = "lblEntryStatusId";
            this.lblEntryStatusId.Size = new System.Drawing.Size(65, 20);
            this.lblEntryStatusId.TabIndex = 7;
            this.lblEntryStatusId.Text = "ID стат.:";
            // 
            // txtEntryStatusId
            // 
            this.txtEntryStatusId.Location = new System.Drawing.Point(522, 277);
            this.txtEntryStatusId.Name = "txtEntryStatusId";
            this.txtEntryStatusId.Size = new System.Drawing.Size(58, 26);
            this.txtEntryStatusId.TabIndex = 8;
            // 
            // lblEntryStart
            // 
            this.lblEntryStart.AutoSize = true;
            this.lblEntryStart.Location = new System.Drawing.Point(592, 280);
            this.lblEntryStart.Name = "lblEntryStart";
            this.lblEntryStart.Size = new System.Drawing.Size(58, 20);
            this.lblEntryStart.TabIndex = 9;
            this.lblEntryStart.Text = "Начало:";
            // 
            // dtpEntryStart
            // 
            this.dtpEntryStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntryStart.Location = new System.Drawing.Point(654, 277);
            this.dtpEntryStart.Name = "dtpEntryStart";
            this.dtpEntryStart.Size = new System.Drawing.Size(110, 26);
            this.dtpEntryStart.TabIndex = 10;
            // 
            // lblEntryEnd
            // 
            this.lblEntryEnd.AutoSize = true;
            this.lblEntryEnd.Location = new System.Drawing.Point(772, 280);
            this.lblEntryEnd.Name = "lblEntryEnd";
            this.lblEntryEnd.Size = new System.Drawing.Size(48, 20);
            this.lblEntryEnd.TabIndex = 11;
            this.lblEntryEnd.Text = "Конец:";
            // 
            // dtpEntryEnd
            // 
            this.dtpEntryEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEntryEnd.Location = new System.Drawing.Point(824, 277);
            this.dtpEntryEnd.Name = "dtpEntryEnd";
            this.dtpEntryEnd.Size = new System.Drawing.Size(108, 26);
            this.dtpEntryEnd.TabIndex = 12;
            // 
            // lblEntryTitle
            // 
            this.lblEntryTitle.AutoSize = true;
            this.lblEntryTitle.Location = new System.Drawing.Point(14, 322);
            this.lblEntryTitle.Name = "lblEntryTitle";
            this.lblEntryTitle.Size = new System.Drawing.Size(78, 20);
            this.lblEntryTitle.TabIndex = 13;
            this.lblEntryTitle.Text = "Заголовок:";
            // 
            // txtEntryTitle
            // 
            this.txtEntryTitle.Location = new System.Drawing.Point(98, 319);
            this.txtEntryTitle.Name = "txtEntryTitle";
            this.txtEntryTitle.Size = new System.Drawing.Size(260, 26);
            this.txtEntryTitle.TabIndex = 14;
            // 
            // lblEntryText
            // 
            this.lblEntryText.AutoSize = true;
            this.lblEntryText.Location = new System.Drawing.Point(370, 322);
            this.lblEntryText.Name = "lblEntryText";
            this.lblEntryText.Size = new System.Drawing.Size(52, 20);
            this.lblEntryText.TabIndex = 15;
            this.lblEntryText.Text = "Текст:";
            // 
            // txtEntryText
            // 
            this.txtEntryText.Location = new System.Drawing.Point(426, 319);
            this.txtEntryText.Name = "txtEntryText";
            this.txtEntryText.Size = new System.Drawing.Size(506, 26);
            this.txtEntryText.TabIndex = 16;
            // 
            // btnAddEntry
            // 
            this.btnAddEntry.Location = new System.Drawing.Point(14, 368);
            this.btnAddEntry.Name = "btnAddEntry";
            this.btnAddEntry.Size = new System.Drawing.Size(150, 34);
            this.btnAddEntry.TabIndex = 17;
            this.btnAddEntry.Text = "Добавить запись";
            this.btnAddEntry.UseVisualStyleBackColor = true;
            this.btnAddEntry.Click += new System.EventHandler(this.btnAddEntry_Click);
            // 
            // btnEditEntry
            // 
            this.btnEditEntry.Location = new System.Drawing.Point(176, 368);
            this.btnEditEntry.Name = "btnEditEntry";
            this.btnEditEntry.Size = new System.Drawing.Size(150, 34);
            this.btnEditEntry.TabIndex = 18;
            this.btnEditEntry.Text = "Изменить запись";
            this.btnEditEntry.UseVisualStyleBackColor = true;
            this.btnEditEntry.Click += new System.EventHandler(this.btnEditEntry_Click);
            // 
            // btnDeleteEntry
            // 
            this.btnDeleteEntry.Location = new System.Drawing.Point(338, 368);
            this.btnDeleteEntry.Name = "btnDeleteEntry";
            this.btnDeleteEntry.Size = new System.Drawing.Size(150, 34);
            this.btnDeleteEntry.TabIndex = 19;
            this.btnDeleteEntry.Text = "Удалить запись";
            this.btnDeleteEntry.UseVisualStyleBackColor = true;
            this.btnDeleteEntry.Click += new System.EventHandler(this.btnDeleteEntry_Click);
            // 
            // btnClearEntry
            // 
            this.btnClearEntry.Location = new System.Drawing.Point(500, 368);
            this.btnClearEntry.Name = "btnClearEntry";
            this.btnClearEntry.Size = new System.Drawing.Size(120, 34);
            this.btnClearEntry.TabIndex = 20;
            this.btnClearEntry.Text = "Очистить";
            this.btnClearEntry.UseVisualStyleBackColor = true;
            this.btnClearEntry.Click += new System.EventHandler(this.btnClearEntry_Click);
            // 
            // btnRefreshEntries
            // 
            this.btnRefreshEntries.Location = new System.Drawing.Point(772, 368);
            this.btnRefreshEntries.Name = "btnRefreshEntries";
            this.btnRefreshEntries.Size = new System.Drawing.Size(160, 34);
            this.btnRefreshEntries.TabIndex = 21;
            this.btnRefreshEntries.Text = "Обновить таблицу";
            this.btnRefreshEntries.UseVisualStyleBackColor = true;
            this.btnRefreshEntries.Click += new System.EventHandler(this.btnRefreshEntries_Click);
            // 
            // tabPage3 (Таблицы)
            // 
            this.tabPage3.Controls.Add(this.btnDropTable);
            this.tabPage3.Controls.Add(this.dgvTables);
            this.tabPage3.Controls.Add(this.btnCreateTable);
            this.tabPage3.Controls.Add(this.txtNewTableName);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(947, 455);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Таблицы";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnDropTable
            // 
            this.btnDropTable.Location = new System.Drawing.Point(26, 314);
            this.btnDropTable.Name = "btnDropTable";
            this.btnDropTable.Size = new System.Drawing.Size(271, 33);
            this.btnDropTable.TabIndex = 5;
            this.btnDropTable.Text = "Удалить выбранную таблицу";
            this.btnDropTable.UseVisualStyleBackColor = true;
            this.btnDropTable.Click += new System.EventHandler(this.btnDeleteTable_Click);
            // 
            // dgvTables
            // 
            this.dgvTables.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTables.Location = new System.Drawing.Point(26, 127);
            this.dgvTables.Name = "dgvTables";
            this.dgvTables.RowHeadersWidth = 62;
            this.dgvTables.RowTemplate.Height = 28;
            this.dgvTables.Size = new System.Drawing.Size(481, 167);
            this.dgvTables.TabIndex = 4;
            // 
            // btnCreateTable
            // 
            this.btnCreateTable.Location = new System.Drawing.Point(394, 81);
            this.btnCreateTable.Name = "btnCreateTable";
            this.btnCreateTable.Size = new System.Drawing.Size(113, 24);
            this.btnCreateTable.TabIndex = 3;
            this.btnCreateTable.Text = "Создать";
            this.btnCreateTable.UseVisualStyleBackColor = true;
            this.btnCreateTable.Click += new System.EventHandler(this.btnCreateTable_Click);
            // 
            // txtNewTableName
            // 
            this.txtNewTableName.Location = new System.Drawing.Point(192, 80);
            this.txtNewTableName.Name = "txtNewTableName";
            this.txtNewTableName.Size = new System.Drawing.Size(183, 26);
            this.txtNewTableName.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 80);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(163, 20);
            this.label5.TabIndex = 1;
            this.label5.Text = "Имя новой таблицы:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 28);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(279, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "СОЗДАНИЕ И УДАЛЕНИЕ ТАБЛИЦ";
            // 
            // tabPage4 (Статистика с параметрами выборки)
            // 
            this.tabPage4.Controls.Add(this.grpStatQuery);
            this.tabPage4.Controls.Add(this.chartStats);
            this.tabPage4.Controls.Add(this.btnExportExcel);
            this.tabPage4.Controls.Add(this.btnShowChart);
            this.tabPage4.Controls.Add(this.btnRefreshStats);
            this.tabPage4.Controls.Add(this.lblStatInProgress);
            this.tabPage4.Controls.Add(this.lblStatOverdue);
            this.tabPage4.Controls.Add(this.lblStatCompleted);
            this.tabPage4.Controls.Add(this.lblStatNotes);
            this.tabPage4.Controls.Add(this.lblStatUsers);
            this.tabPage4.Controls.Add(this.label6);
            this.tabPage4.Location = new System.Drawing.Point(4, 29);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(947, 455);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Статистика";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // grpStatQuery
            // 
            this.grpStatQuery.Controls.Add(this.btnResetStatFilter);
            this.grpStatQuery.Controls.Add(this.cmbStatChartMode);
            this.grpStatQuery.Controls.Add(this.lblStatChartType);
            this.grpStatQuery.Controls.Add(this.cmbStatCategory);
            this.grpStatQuery.Controls.Add(this.lblStatCat);
            this.grpStatQuery.Controls.Add(this.cmbStatUser);
            this.grpStatQuery.Controls.Add(this.lblStatUser);
            this.grpStatQuery.Controls.Add(this.dtpStatTo);
            this.grpStatQuery.Controls.Add(this.lblStatTo);
            this.grpStatQuery.Controls.Add(this.dtpStatFrom);
            this.grpStatQuery.Controls.Add(this.lblStatFrom);
            this.grpStatQuery.Controls.Add(this.chkStatDateFilter);
            this.grpStatQuery.Location = new System.Drawing.Point(14, 10);
            this.grpStatQuery.Name = "grpStatQuery";
            this.grpStatQuery.Size = new System.Drawing.Size(918, 96);
            this.grpStatQuery.TabIndex = 9;
            this.grpStatQuery.TabStop = false;
            this.grpStatQuery.Text = "Параметры выборки и отчёта";
            // 
            // chkStatDateFilter
            // 
            this.chkStatDateFilter.AutoSize = true;
            this.chkStatDateFilter.Location = new System.Drawing.Point(12, 26);
            this.chkStatDateFilter.Name = "chkStatDateFilter";
            this.chkStatDateFilter.Size = new System.Drawing.Size(110, 24);
            this.chkStatDateFilter.TabIndex = 0;
            this.chkStatDateFilter.Text = "За период:";
            this.chkStatDateFilter.UseVisualStyleBackColor = true;
            // 
            // lblStatFrom
            // 
            this.lblStatFrom.AutoSize = true;
            this.lblStatFrom.Location = new System.Drawing.Point(128, 28);
            this.lblStatFrom.Name = "lblStatFrom";
            this.lblStatFrom.Size = new System.Drawing.Size(18, 20);
            this.lblStatFrom.TabIndex = 1;
            this.lblStatFrom.Text = "с";
            // 
            // dtpStatFrom
            // 
            this.dtpStatFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStatFrom.Location = new System.Drawing.Point(150, 24);
            this.dtpStatFrom.Name = "dtpStatFrom";
            this.dtpStatFrom.Size = new System.Drawing.Size(115, 26);
            this.dtpStatFrom.TabIndex = 2;
            // 
            // lblStatTo
            // 
            this.lblStatTo.AutoSize = true;
            this.lblStatTo.Location = new System.Drawing.Point(272, 28);
            this.lblStatTo.Name = "lblStatTo";
            this.lblStatTo.Size = new System.Drawing.Size(26, 20);
            this.lblStatTo.TabIndex = 3;
            this.lblStatTo.Text = "по";
            // 
            // dtpStatTo
            // 
            this.dtpStatTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStatTo.Location = new System.Drawing.Point(302, 24);
            this.dtpStatTo.Name = "dtpStatTo";
            this.dtpStatTo.Size = new System.Drawing.Size(115, 26);
            this.dtpStatTo.TabIndex = 4;
            // 
            // lblStatUser
            // 
            this.lblStatUser.AutoSize = true;
            this.lblStatUser.Location = new System.Drawing.Point(432, 28);
            this.lblStatUser.Name = "lblStatUser";
            this.lblStatUser.Size = new System.Drawing.Size(102, 20);
            this.lblStatUser.TabIndex = 5;
            this.lblStatUser.Text = "Пользователь:";
            // 
            // cmbStatUser
            // 
            this.cmbStatUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatUser.FormattingEnabled = true;
            this.cmbStatUser.Location = new System.Drawing.Point(542, 24);
            this.cmbStatUser.Name = "cmbStatUser";
            this.cmbStatUser.Size = new System.Drawing.Size(130, 28);
            this.cmbStatUser.TabIndex = 6;
            // 
            // lblStatCat
            // 
            this.lblStatCat.AutoSize = true;
            this.lblStatCat.Location = new System.Drawing.Point(684, 28);
            this.lblStatCat.Name = "lblStatCat";
            this.lblStatCat.Size = new System.Drawing.Size(80, 20);
            this.lblStatCat.TabIndex = 7;
            this.lblStatCat.Text = "Категория:";
            // 
            // cmbStatCategory
            // 
            this.cmbStatCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatCategory.FormattingEnabled = true;
            this.cmbStatCategory.Location = new System.Drawing.Point(772, 24);
            this.cmbStatCategory.Name = "cmbStatCategory";
            this.cmbStatCategory.Size = new System.Drawing.Size(134, 28);
            this.cmbStatCategory.TabIndex = 8;
            // 
            // lblStatChartType
            // 
            this.lblStatChartType.AutoSize = true;
            this.lblStatChartType.Location = new System.Drawing.Point(12, 62);
            this.lblStatChartType.Name = "lblStatChartType";
            this.lblStatChartType.Size = new System.Drawing.Size(118, 20);
            this.lblStatChartType.TabIndex = 9;
            this.lblStatChartType.Text = "Что показывать:";
            // 
            // cmbStatChartMode
            // 
            this.cmbStatChartMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatChartMode.FormattingEnabled = true;
            this.cmbStatChartMode.Items.AddRange(new object[] {
            "По статусам и категориям",
            "По статусам",
            "По категориям",
            "По приоритетам",
            "По пользователям"});
            this.cmbStatChartMode.Location = new System.Drawing.Point(150, 58);
            this.cmbStatChartMode.Name = "cmbStatChartMode";
            this.cmbStatChartMode.Size = new System.Drawing.Size(267, 28);
            this.cmbStatChartMode.TabIndex = 10;
            // 
            // btnResetStatFilter
            // 
            this.btnResetStatFilter.Location = new System.Drawing.Point(772, 58);
            this.btnResetStatFilter.Name = "btnResetStatFilter";
            this.btnResetStatFilter.Size = new System.Drawing.Size(134, 28);
            this.btnResetStatFilter.TabIndex = 11;
            this.btnResetStatFilter.Text = "Сбросить фильтр";
            this.btnResetStatFilter.UseVisualStyleBackColor = true;
            this.btnResetStatFilter.Click += new System.EventHandler(this.btnResetStatFilter_Click);
            // 
            // chartStats
            // 
            this.chartStats.BackColor = System.Drawing.Color.White;
            this.chartStats.BorderlineColor = System.Drawing.Color.LightGray;
            this.chartStats.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            this.chartStats.Location = new System.Drawing.Point(242, 114);
            this.chartStats.Name = "chartStats";
            this.chartStats.Size = new System.Drawing.Size(690, 326);
            this.chartStats.TabIndex = 8;
            this.chartStats.Text = "Статистика";
            this.chartStats.Visible = false;
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.btnExportExcel.Location = new System.Drawing.Point(18, 392);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(206, 36);
            this.btnExportExcel.TabIndex = 7;
            this.btnExportExcel.Text = "Экспорт в Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnShowChart
            // 
            this.btnShowChart.Location = new System.Drawing.Point(18, 348);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(206, 36);
            this.btnShowChart.TabIndex = 6;
            this.btnShowChart.Text = "Показать график";
            this.btnShowChart.UseVisualStyleBackColor = true;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            // 
            // btnRefreshStats
            // 
            this.btnRefreshStats.Location = new System.Drawing.Point(18, 304);
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Size = new System.Drawing.Size(206, 34);
            this.btnRefreshStats.TabIndex = 5;
            this.btnRefreshStats.Text = "Обновить данные";
            this.btnRefreshStats.UseVisualStyleBackColor = true;
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);
            // 
            // lblStatOverdue
            // 
            this.lblStatOverdue.AutoSize = true;
            this.lblStatOverdue.Location = new System.Drawing.Point(18, 258);
            this.lblStatOverdue.Name = "lblStatOverdue";
            this.lblStatOverdue.Size = new System.Drawing.Size(118, 20);
            this.lblStatOverdue.TabIndex = 4;
            this.lblStatOverdue.Text = "Просрочено: 0";
            // 
            // lblStatInProgress
            // 
            this.lblStatInProgress.AutoSize = true;
            this.lblStatInProgress.Location = new System.Drawing.Point(18, 228);
            this.lblStatInProgress.Name = "lblStatInProgress";
            this.lblStatInProgress.Size = new System.Drawing.Size(112, 20);
            this.lblStatInProgress.TabIndex = 10;
            this.lblStatInProgress.Text = "В процессе: 0";
            // 
            // lblStatCompleted
            // 
            this.lblStatCompleted.AutoSize = true;
            this.lblStatCompleted.Location = new System.Drawing.Point(18, 198);
            this.lblStatCompleted.Name = "lblStatCompleted";
            this.lblStatCompleted.Size = new System.Drawing.Size(112, 20);
            this.lblStatCompleted.TabIndex = 3;
            this.lblStatCompleted.Text = "Выполнено: 0";
            // 
            // lblStatNotes
            // 
            this.lblStatNotes.AutoSize = true;
            this.lblStatNotes.Location = new System.Drawing.Point(18, 168);
            this.lblStatNotes.Name = "lblStatNotes";
            this.lblStatNotes.Size = new System.Drawing.Size(135, 20);
            this.lblStatNotes.TabIndex = 2;
            this.lblStatNotes.Text = "Записей в выборке: 0";
            // 
            // lblStatUsers
            // 
            this.lblStatUsers.AutoSize = true;
            this.lblStatUsers.Location = new System.Drawing.Point(18, 138);
            this.lblStatUsers.Name = "lblStatUsers";
            this.lblStatUsers.Size = new System.Drawing.Size(192, 20);
            this.lblStatUsers.TabIndex = 1;
            this.lblStatUsers.Text = "Всего пользователей: 0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 112);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(171, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "ОТЧЕТ ПО ВЫБОРКЕ";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 556);
            this.Controls.Add(this.tabControlAdmin);
            this.Controls.Add(this.btnAdminLogout);
            this.Controls.Add(this.label1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.Load += new System.EventHandler(this.Form4_Load);
            this.tabControlAdmin.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntries)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTables)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.grpStatQuery.ResumeLayout(false);
            this.grpStatQuery.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStats)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAdminLogout;
        private System.Windows.Forms.TabControl tabControlAdmin;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.Button btnEditCategory;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvEntries;
        private System.Windows.Forms.Label lblEntryUserId;
        private System.Windows.Forms.TextBox txtEntryUserId;
        private System.Windows.Forms.Label lblEntryCategoryId;
        private System.Windows.Forms.TextBox txtEntryCategoryId;
        private System.Windows.Forms.Label lblEntryPriorityId;
        private System.Windows.Forms.TextBox txtEntryPriorityId;
        private System.Windows.Forms.Label lblEntryStatusId;
        private System.Windows.Forms.TextBox txtEntryStatusId;
        private System.Windows.Forms.Label lblEntryStart;
        private System.Windows.Forms.DateTimePicker dtpEntryStart;
        private System.Windows.Forms.Label lblEntryEnd;
        private System.Windows.Forms.DateTimePicker dtpEntryEnd;
        private System.Windows.Forms.Label lblEntryTitle;
        private System.Windows.Forms.TextBox txtEntryTitle;
        private System.Windows.Forms.Label lblEntryText;
        private System.Windows.Forms.TextBox txtEntryText;
        private System.Windows.Forms.Button btnAddEntry;
        private System.Windows.Forms.Button btnEditEntry;
        private System.Windows.Forms.Button btnDeleteEntry;
        private System.Windows.Forms.Button btnClearEntry;
        private System.Windows.Forms.Button btnRefreshEntries;
        private System.Windows.Forms.Button btnDropTable;
        private System.Windows.Forms.DataGridView dgvTables;
        private System.Windows.Forms.Button btnCreateTable;
        private System.Windows.Forms.TextBox txtNewTableName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox grpStatQuery;
        private System.Windows.Forms.CheckBox chkStatDateFilter;
        private System.Windows.Forms.Label lblStatFrom;
        private System.Windows.Forms.DateTimePicker dtpStatFrom;
        private System.Windows.Forms.Label lblStatTo;
        private System.Windows.Forms.DateTimePicker dtpStatTo;
        private System.Windows.Forms.Label lblStatUser;
        private System.Windows.Forms.ComboBox cmbStatUser;
        private System.Windows.Forms.Label lblStatCat;
        private System.Windows.Forms.ComboBox cmbStatCategory;
        private System.Windows.Forms.Label lblStatChartType;
        private System.Windows.Forms.ComboBox cmbStatChartMode;
        private System.Windows.Forms.Button btnResetStatFilter;
        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStats;
        private System.Windows.Forms.Label lblStatInProgress;
        private System.Windows.Forms.Label lblStatOverdue;
        private System.Windows.Forms.Label lblStatCompleted;
        private System.Windows.Forms.Label lblStatNotes;
        private System.Windows.Forms.Label lblStatUsers;
        private System.Windows.Forms.Label label6;
    }
}
