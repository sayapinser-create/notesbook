namespace notesbook
{
    partial class Form3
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
            this.btnLogout = new System.Windows.Forms.Button();
            this.grpFilters = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.chkOverdueOnly = new System.Windows.Forms.CheckBox();
            this.cmbFilterCategory = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbFilterPriority = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvNotes = new System.Windows.Forms.DataGridView();
            this.grpAddNote = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpNoteDateEnd = new System.Windows.Forms.DateTimePicker();
            this.btnAddNote = new System.Windows.Forms.Button();
            this.textNoteText = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpNoteDate = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbNotePriority = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbNoteCategory = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textNoteTitle = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.btnShowNotes = new System.Windows.Forms.Button();
            this.btnEditNote = new System.Windows.Forms.Button();
            this.btnCancelEdit = new System.Windows.Forms.Button();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            this.grpAddNote.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(944, 12);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(115, 32);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // grpFilters
            // 
            this.grpFilters.Controls.Add(this.label2);
            this.grpFilters.Controls.Add(this.chkOverdueOnly);
            this.grpFilters.Controls.Add(this.cmbFilterCategory);
            this.grpFilters.Controls.Add(this.btnSearch);
            this.grpFilters.Controls.Add(this.label3);
            this.grpFilters.Controls.Add(this.txtSearch);
            this.grpFilters.Controls.Add(this.cmbFilterPriority);
            this.grpFilters.Controls.Add(this.label5);
            this.grpFilters.Location = new System.Drawing.Point(16, 81);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(676, 168);
            this.grpFilters.TabIndex = 2;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "Фильтры и поиск";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Категория";
            // 
            // chkOverdueOnly
            // 
            this.chkOverdueOnly.AutoSize = true;
            this.chkOverdueOnly.Location = new System.Drawing.Point(10, 124);
            this.chkOverdueOnly.Name = "chkOverdueOnly";
            this.chkOverdueOnly.Size = new System.Drawing.Size(279, 24);
            this.chkOverdueOnly.TabIndex = 13;
            this.chkOverdueOnly.Text = "Показать только просроченные";
            this.chkOverdueOnly.UseVisualStyleBackColor = true;
            // 
            // cmbFilterCategory
            // 
            this.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterCategory.FormattingEnabled = true;
            this.cmbFilterCategory.Items.AddRange(new object[] {
            "Работа",
            "Учеба",
            "Личное"});
            this.cmbFilterCategory.Location = new System.Drawing.Point(101, 35);
            this.cmbFilterCategory.Name = "cmbFilterCategory";
            this.cmbFilterCategory.Size = new System.Drawing.Size(193, 28);
            this.cmbFilterCategory.TabIndex = 4;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(310, 73);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(103, 26);
            this.btnSearch.TabIndex = 12;
            this.btnSearch.Text = "Найти";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(334, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Приоритет";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(100, 73);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(179, 26);
            this.txtSearch.TabIndex = 11;
            // 
            // cmbFilterPriority
            // 
            this.cmbFilterPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterPriority.FormattingEnabled = true;
            this.cmbFilterPriority.Items.AddRange(new object[] {
            "Высокий",
            "Средний",
            "Низкий"});
            this.cmbFilterPriority.Location = new System.Drawing.Point(433, 35);
            this.cmbFilterPriority.Name = "cmbFilterPriority";
            this.cmbFilterPriority.Size = new System.Drawing.Size(200, 28);
            this.cmbFilterPriority.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 73);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "Поиск";
            // 
            // dgvNotes
            // 
            this.dgvNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotes.Location = new System.Drawing.Point(12, 283);
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.RowHeadersWidth = 62;
            this.dgvNotes.RowTemplate.Height = 28;
            this.dgvNotes.Size = new System.Drawing.Size(1047, 442);
            this.dgvNotes.TabIndex = 14;
            // 
            // grpAddNote
            // 
            this.grpAddNote.Controls.Add(this.label10);
            this.grpAddNote.Controls.Add(this.dtpNoteDateEnd);
            this.grpAddNote.Controls.Add(this.btnAddNote);
            this.grpAddNote.Controls.Add(this.textNoteText);
            this.grpAddNote.Controls.Add(this.label9);
            this.grpAddNote.Controls.Add(this.dtpNoteDate);
            this.grpAddNote.Controls.Add(this.label8);
            this.grpAddNote.Controls.Add(this.label7);
            this.grpAddNote.Controls.Add(this.cmbNotePriority);
            this.grpAddNote.Controls.Add(this.label6);
            this.grpAddNote.Controls.Add(this.cmbNoteCategory);
            this.grpAddNote.Controls.Add(this.label4);
            this.grpAddNote.Controls.Add(this.textNoteTitle);
            this.grpAddNote.Controls.Add(this.label1);
            this.grpAddNote.Location = new System.Drawing.Point(12, 752);
            this.grpAddNote.Name = "grpAddNote";
            this.grpAddNote.Size = new System.Drawing.Size(1047, 365);
            this.grpAddNote.TabIndex = 15;
            this.grpAddNote.TabStop = false;
            this.grpAddNote.Text = "Добавить новую запись";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(740, 123);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 20);
            this.label10.TabIndex = 14;
            this.label10.Text = "Конец";
            // 
            // dtpNoteDateEnd
            // 
            this.dtpNoteDateEnd.Location = new System.Drawing.Point(810, 123);
            this.dtpNoteDateEnd.Name = "dtpNoteDateEnd";
            this.dtpNoteDateEnd.Size = new System.Drawing.Size(200, 26);
            this.dtpNoteDateEnd.TabIndex = 13;
            // 
            // btnAddNote
            // 
            this.btnAddNote.Location = new System.Drawing.Point(469, 312);
            this.btnAddNote.Name = "btnAddNote";
            this.btnAddNote.Size = new System.Drawing.Size(180, 37);
            this.btnAddNote.TabIndex = 12;
            this.btnAddNote.Text = "Добавить запись";
            this.btnAddNote.UseVisualStyleBackColor = true;
            this.btnAddNote.Click += new System.EventHandler(this.btnAddNote_Click);
            // 
            // textNoteText
            // 
            this.textNoteText.Location = new System.Drawing.Point(104, 170);
            this.textNoteText.Multiline = true;
            this.textNoteText.Name = "textNoteText";
            this.textNoteText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textNoteText.Size = new System.Drawing.Size(927, 126);
            this.textNoteText.TabIndex = 11;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(15, 211);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 20);
            this.label9.TabIndex = 10;
            this.label9.Text = "Текст";
            // 
            // dtpNoteDate
            // 
            this.dtpNoteDate.Location = new System.Drawing.Point(469, 122);
            this.dtpNoteDate.Name = "dtpNoteDate";
            this.dtpNoteDate.Size = new System.Drawing.Size(200, 26);
            this.dtpNoteDate.TabIndex = 9;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(373, 121);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 20);
            this.label8.TabIndex = 8;
            this.label8.Text = "Начало";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(11, 121);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 20);
            this.label7.TabIndex = 6;
            // 
            // cmbNotePriority
            // 
            this.cmbNotePriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNotePriority.FormattingEnabled = true;
            this.cmbNotePriority.Items.AddRange(new object[] {
            "Высокий",
            "Средний",
            "Низкий"});
            this.cmbNotePriority.Location = new System.Drawing.Point(469, 76);
            this.cmbNotePriority.Name = "cmbNotePriority";
            this.cmbNotePriority.Size = new System.Drawing.Size(193, 28);
            this.cmbNotePriority.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(369, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 20);
            this.label6.TabIndex = 4;
            this.label6.Text = "Приоритет";
            // 
            // cmbNoteCategory
            // 
            this.cmbNoteCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNoteCategory.FormattingEnabled = true;
            this.cmbNoteCategory.Items.AddRange(new object[] {
            "Работа",
            "Учеба",
            "Личное"});
            this.cmbNoteCategory.Location = new System.Drawing.Point(104, 76);
            this.cmbNoteCategory.Name = "cmbNoteCategory";
            this.cmbNoteCategory.Size = new System.Drawing.Size(231, 28);
            this.cmbNoteCategory.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 79);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Категория";
            // 
            // textNoteTitle
            // 
            this.textNoteTitle.Location = new System.Drawing.Point(105, 33);
            this.textNoteTitle.Name = "textNoteTitle";
            this.textNoteTitle.Size = new System.Drawing.Size(233, 26);
            this.textNoteTitle.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Заголовок";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(136, 18);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(0, 20);
            this.lblUserName.TabIndex = 16;
            // 
            // btnShowNotes
            // 
            this.btnShowNotes.Location = new System.Drawing.Point(838, 225);
            this.btnShowNotes.Name = "btnShowNotes";
            this.btnShowNotes.Size = new System.Drawing.Size(160, 35);
            this.btnShowNotes.TabIndex = 17;
            this.btnShowNotes.Text = "Показать записи";
            this.btnShowNotes.UseVisualStyleBackColor = true;
            this.btnShowNotes.Click += new System.EventHandler(this.btnShowNotes_Click);
            // 
            // btnEditNote
            // 
            this.btnEditNote.Location = new System.Drawing.Point(838, 181);
            this.btnEditNote.Name = "btnEditNote";
            this.btnEditNote.Size = new System.Drawing.Size(160, 38);
            this.btnEditNote.TabIndex = 18;
            this.btnEditNote.Text = "Редактировать";
            this.btnEditNote.UseVisualStyleBackColor = true;
            // 
            // btnCancelEdit
            // 
            this.btnCancelEdit.Location = new System.Drawing.Point(723, 222);
            this.btnCancelEdit.Name = "btnCancelEdit";
            this.btnCancelEdit.Size = new System.Drawing.Size(94, 38);
            this.btnCancelEdit.TabIndex = 19;
            this.btnCancelEdit.Text = "Отмена";
            this.btnCancelEdit.UseVisualStyleBackColor = true;
            this.btnCancelEdit.Visible = false;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.Location = new System.Drawing.Point(699, 115);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(108, 29);
            this.btnApplyFilter.TabIndex = 20;
            this.btnApplyFilter.Text = "Применить";
            this.btnApplyFilter.UseVisualStyleBackColor = true;
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.Location = new System.Drawing.Point(838, 115);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(96, 29);
            this.btnResetFilter.TabIndex = 21;
            this.btnResetFilter.Text = "Сбросить";
            this.btnResetFilter.UseVisualStyleBackColor = true;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 1181);
            this.Controls.Add(this.btnResetFilter);
            this.Controls.Add(this.btnApplyFilter);
            this.Controls.Add(this.btnCancelEdit);
            this.Controls.Add(this.btnEditNote);
            this.Controls.Add(this.btnShowNotes);
            this.Controls.Add(this.lblUserName);
            this.Controls.Add(this.grpAddNote);
            this.Controls.Add(this.dgvNotes);
            this.Controls.Add(this.grpFilters);
            this.Controls.Add(this.btnLogout);
            this.Name = "Form3";
            this.Text = "Form3";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            this.grpAddNote.ResumeLayout(false);
            this.grpAddNote.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbFilterPriority;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.CheckBox chkOverdueOnly;
        private System.Windows.Forms.DataGridView dgvNotes;
        private System.Windows.Forms.GroupBox grpAddNote;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbNoteCategory;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textNoteTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddNote;
        private System.Windows.Forms.TextBox textNoteText;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpNoteDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbNotePriority;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpNoteDateEnd;
        private System.Windows.Forms.Button btnShowNotes;
        private System.Windows.Forms.Button btnEditNote;
        private System.Windows.Forms.Button btnCancelEdit;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnResetFilter;
    }
}