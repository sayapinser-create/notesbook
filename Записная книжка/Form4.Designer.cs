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
            this.lblColName = new System.Windows.Forms.Label();
            this.txtNewColumnName = new System.Windows.Forms.TextBox();
            this.lblColType = new System.Windows.Forms.Label();
            this.cmbNewColumnType = new System.Windows.Forms.ComboBox();
            this.btnAddColumn = new System.Windows.Forms.Button();
            this.btnEditColumn = new System.Windows.Forms.Button();
            this.btnDropColumn = new System.Windows.Forms.Button();
            this.btnRefreshEntries = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnDropTable = new System.Windows.Forms.Button();
            this.dgvTables = new System.Windows.Forms.DataGridView();
            this.btnCreateTable = new System.Windows.Forms.Button();
            this.txtNewTableName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.chartStats = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.btnRefreshStats = new System.Windows.Forms.Button();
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
            this.btnAdminLogout.Location = new System.Drawing.Point(836, 13);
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
            this.tabControlAdmin.Location = new System.Drawing.Point(13, 61);
            this.tabControlAdmin.Name = "tabControlAdmin";
            this.tabControlAdmin.SelectedIndex = 0;
            this.tabControlAdmin.Size = new System.Drawing.Size(923, 419);
            this.tabControlAdmin.TabIndex = 2;
            this.tabControlAdmin.SelectedIndexChanged += new System.EventHandler(this.btnRefreshStats_Click);
            // 
            // tabPage1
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
            this.tabPage1.Size = new System.Drawing.Size(915, 386);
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
            // tabPage2 (Записи)
            // 
            this.tabPage2.Controls.Add(this.btnRefreshEntries);
            this.tabPage2.Controls.Add(this.btnDropColumn);
            this.tabPage2.Controls.Add(this.btnEditColumn);
            this.tabPage2.Controls.Add(this.btnAddColumn);
            this.tabPage2.Controls.Add(this.cmbNewColumnType);
            this.tabPage2.Controls.Add(this.lblColType);
            this.tabPage2.Controls.Add(this.txtNewColumnName);
            this.tabPage2.Controls.Add(this.lblColName);
            this.tabPage2.Controls.Add(this.dgvEntries);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(915, 386);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Записи";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvEntries
            // 
            this.dgvEntries.AllowUserToAddRows = false;
            this.dgvEntries.AllowUserToDeleteRows = false;
            this.dgvEntries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntries.Location = new System.Drawing.Point(16, 14);
            this.dgvEntries.Name = "dgvEntries";
            this.dgvEntries.ReadOnly = true;
            this.dgvEntries.RowHeadersWidth = 51;
            this.dgvEntries.RowTemplate.Height = 26;
            this.dgvEntries.Size = new System.Drawing.Size(882, 272);
            this.dgvEntries.TabIndex = 0;
            this.dgvEntries.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEntries_CellClick);
            // 
            // lblColName
            // 
            this.lblColName.AutoSize = true;
            this.lblColName.Location = new System.Drawing.Point(16, 302);
            this.lblColName.Name = "lblColName";
            this.lblColName.Size = new System.Drawing.Size(118, 20);
            this.lblColName.TabIndex = 1;
            this.lblColName.Text = "Имя колонки:";
            // 
            // txtNewColumnName
            // 
            this.txtNewColumnName.Location = new System.Drawing.Point(138, 299);
            this.txtNewColumnName.Name = "txtNewColumnName";
            this.txtNewColumnName.Size = new System.Drawing.Size(180, 26);
            this.txtNewColumnName.TabIndex = 2;
            // 
            // lblColType
            // 
            this.lblColType.AutoSize = true;
            this.lblColType.Location = new System.Drawing.Point(330, 302);
            this.lblColType.Name = "lblColType";
            this.lblColType.Size = new System.Drawing.Size(40, 20);
            this.lblColType.TabIndex = 3;
            this.lblColType.Text = "Тип:";
            // 
            // cmbNewColumnType
            // 
            this.cmbNewColumnType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewColumnType.FormattingEnabled = true;
            this.cmbNewColumnType.Items.AddRange(new object[] {
            "TEXT(50)",
            "TEXT(100)",
            "TEXT(255)",
            "INTEGER",
            "LONG",
            "DOUBLE",
            "DATETIME",
            "YESNO",
            "MEMO"});
            this.cmbNewColumnType.Location = new System.Drawing.Point(374, 299);
            this.cmbNewColumnType.Name = "cmbNewColumnType";
            this.cmbNewColumnType.Size = new System.Drawing.Size(135, 28);
            this.cmbNewColumnType.TabIndex = 4;
            // 
            // btnAddColumn
            // 
            this.btnAddColumn.Location = new System.Drawing.Point(16, 338);
            this.btnAddColumn.Name = "btnAddColumn";
            this.btnAddColumn.Size = new System.Drawing.Size(175, 32);
            this.btnAddColumn.TabIndex = 5;
            this.btnAddColumn.Text = "Добавить колонку";
            this.btnAddColumn.UseVisualStyleBackColor = true;
            this.btnAddColumn.Click += new System.EventHandler(this.btnAddColumn_Click);
            // 
            // btnEditColumn
            // 
            this.btnEditColumn.Location = new System.Drawing.Point(201, 338);
            this.btnEditColumn.Name = "btnEditColumn";
            this.btnEditColumn.Size = new System.Drawing.Size(175, 32);
            this.btnEditColumn.TabIndex = 6;
            this.btnEditColumn.Text = "Изменить колонку";
            this.btnEditColumn.UseVisualStyleBackColor = true;
            this.btnEditColumn.Click += new System.EventHandler(this.btnEditColumn_Click);
            // 
            // btnDropColumn
            // 
            this.btnDropColumn.Location = new System.Drawing.Point(386, 338);
            this.btnDropColumn.Name = "btnDropColumn";
            this.btnDropColumn.Size = new System.Drawing.Size(175, 32);
            this.btnDropColumn.TabIndex = 7;
            this.btnDropColumn.Text = "Удалить колонку";
            this.btnDropColumn.UseVisualStyleBackColor = true;
            this.btnDropColumn.Click += new System.EventHandler(this.btnDropColumn_Click);
            // 
            // btnRefreshEntries
            // 
            this.btnRefreshEntries.Location = new System.Drawing.Point(722, 338);
            this.btnRefreshEntries.Name = "btnRefreshEntries";
            this.btnRefreshEntries.Size = new System.Drawing.Size(176, 32);
            this.btnRefreshEntries.TabIndex = 8;
            this.btnRefreshEntries.Text = "Обновить таблицу";
            this.btnRefreshEntries.UseVisualStyleBackColor = true;
            this.btnRefreshEntries.Click += new System.EventHandler(this.btnRefreshEntries_Click);
            // 
            // tabPage3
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
            this.tabPage3.Size = new System.Drawing.Size(915, 386);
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
            // tabPage4 (Статистика)
            // 
            this.tabPage4.Controls.Add(this.chartStats);
            this.tabPage4.Controls.Add(this.btnExportExcel);
            this.tabPage4.Controls.Add(this.btnShowChart);
            this.tabPage4.Controls.Add(this.btnRefreshStats);
            this.tabPage4.Controls.Add(this.lblStatOverdue);
            this.tabPage4.Controls.Add(this.lblStatCompleted);
            this.tabPage4.Controls.Add(this.lblStatNotes);
            this.tabPage4.Controls.Add(this.lblStatUsers);
            this.tabPage4.Controls.Add(this.label6);
            this.tabPage4.Location = new System.Drawing.Point(4, 29);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(915, 386);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Статистика";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // chartStats
            // 
            this.chartStats.BackColor = System.Drawing.Color.White;
            this.chartStats.BorderlineColor = System.Drawing.Color.LightGray;
            this.chartStats.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            this.chartStats.Location = new System.Drawing.Point(242, 16);
            this.chartStats.Name = "chartStats";
            this.chartStats.Size = new System.Drawing.Size(656, 354);
            this.chartStats.TabIndex = 8;
            this.chartStats.Text = "Статистика";
            this.chartStats.Visible = false;
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(239)))), ((int)(((byte)(218)))));
            this.btnExportExcel.Location = new System.Drawing.Point(20, 294);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(202, 36);
            this.btnExportExcel.TabIndex = 7;
            this.btnExportExcel.Text = "Экспорт в Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // btnShowChart
            // 
            this.btnShowChart.Location = new System.Drawing.Point(20, 248);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(202, 36);
            this.btnShowChart.TabIndex = 6;
            this.btnShowChart.Text = "Показать график";
            this.btnShowChart.UseVisualStyleBackColor = true;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            // 
            // btnRefreshStats
            // 
            this.btnRefreshStats.Location = new System.Drawing.Point(20, 204);
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Size = new System.Drawing.Size(202, 34);
            this.btnRefreshStats.TabIndex = 5;
            this.btnRefreshStats.Text = "Обновить данные";
            this.btnRefreshStats.UseVisualStyleBackColor = true;
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);
            // 
            // lblStatOverdue
            // 
            this.lblStatOverdue.AutoSize = true;
            this.lblStatOverdue.Location = new System.Drawing.Point(20, 162);
            this.lblStatOverdue.Name = "lblStatOverdue";
            this.lblStatOverdue.Size = new System.Drawing.Size(118, 20);
            this.lblStatOverdue.TabIndex = 4;
            this.lblStatOverdue.Text = "Просрочено: 0";
            // 
            // lblStatCompleted
            // 
            this.lblStatCompleted.AutoSize = true;
            this.lblStatCompleted.Location = new System.Drawing.Point(20, 126);
            this.lblStatCompleted.Name = "lblStatCompleted";
            this.lblStatCompleted.Size = new System.Drawing.Size(112, 20);
            this.lblStatCompleted.TabIndex = 3;
            this.lblStatCompleted.Text = "Выполнено: 0";
            // 
            // lblStatNotes
            // 
            this.lblStatNotes.AutoSize = true;
            this.lblStatNotes.Location = new System.Drawing.Point(20, 92);
            this.lblStatNotes.Name = "lblStatNotes";
            this.lblStatNotes.Size = new System.Drawing.Size(135, 20);
            this.lblStatNotes.TabIndex = 2;
            this.lblStatNotes.Text = "Всего записей: 0";
            // 
            // lblStatUsers
            // 
            this.lblStatUsers.AutoSize = true;
            this.lblStatUsers.Location = new System.Drawing.Point(20, 58);
            this.lblStatUsers.Name = "lblStatUsers";
            this.lblStatUsers.Size = new System.Drawing.Size(192, 20);
            this.lblStatUsers.TabIndex = 1;
            this.lblStatUsers.Text = "Всего пользователей: 0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(171, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "ОТЧЕТ ПО СИСТЕМЕ";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(941, 512);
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
        private System.Windows.Forms.Label lblColName;
        private System.Windows.Forms.TextBox txtNewColumnName;
        private System.Windows.Forms.Label lblColType;
        private System.Windows.Forms.ComboBox cmbNewColumnType;
        private System.Windows.Forms.Button btnAddColumn;
        private System.Windows.Forms.Button btnEditColumn;
        private System.Windows.Forms.Button btnDropColumn;
        private System.Windows.Forms.Button btnRefreshEntries;
        private System.Windows.Forms.Button btnDropTable;
        private System.Windows.Forms.DataGridView dgvTables;
        private System.Windows.Forms.Button btnCreateTable;
        private System.Windows.Forms.TextBox txtNewTableName;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStats;
        private System.Windows.Forms.Label lblStatOverdue;
        private System.Windows.Forms.Label lblStatCompleted;
        private System.Windows.Forms.Label lblStatNotes;
        private System.Windows.Forms.Label lblStatUsers;
        private System.Windows.Forms.Label label6;
    }
}
