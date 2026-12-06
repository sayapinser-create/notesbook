using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace notesbook
{
    public partial class Form3 : Form
    {
        string dbPath = @"C:\Users\sayap\.gemini\antigravity\scratch\notesbook\NewNotesBook.accdb";
        string connectionString;
        int currentUserId = 0;
        int statusCompletedId = 1;
        int statusInProgressId = 2;
        int statusOverdueId = 3;
        int editingEntryId = 0;

        public Form3(int userId)
        {
            InitializeComponent();
            connectionString = $@"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={dbPath};";
            currentUserId = userId;

            // В Form3.Designer.cs уже подписаны btnShowNotes, btnAddNote, btnLogout и Load.
            // Подписываем только те кнопки, у которых нет подписки в Designer (чтобы не было двойного срабатывания!).
            if (btnEditNote != null) btnEditNote.Click += btnEditNote_Click;
            if (btnCancelEdit != null) btnCancelEdit.Click += btnCancelEdit_Click;
            if (btnSearch != null) btnSearch.Click += btnApplyFilter_Click;
            if (btnApplyFilter != null) btnApplyFilter.Click += btnApplyFilter_Click;
            if (btnResetFilter != null) btnResetFilter.Click += btnResetFilter_Click;

            // Защита от английских букв
            if (textNoteTitle != null) textNoteTitle.KeyPress += TextBox_KeyPress_Cyrillic;
            if (textNoteText != null) textNoteText.KeyPress += TextBox_KeyPress_Cyrillic;
            if (txtSearch != null) txtSearch.KeyPress += TextBox_KeyPress_Cyrillic;

            if (dgvNotes != null)
            {
                dgvNotes.CellDoubleClick += dgvNotes_CellDoubleClick;
                dgvNotes.CellFormatting += dgvNotes_CellFormatting;
                dgvNotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvNotes.MultiSelect = false;
                dgvNotes.ReadOnly = true;
                dgvNotes.AllowUserToAddRows = false;
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (currentUserId == 0)
            {
                MessageBox.Show("ID пользователя не передан!", "Ошибка");
                this.Close();
                return;
            }

            try
            {
                LoadStatusIds();
                LoadComboBoxes();

                if (btnCancelEdit != null) btnCancelEdit.Visible = false;
                if (dtpNoteDate != null) dtpNoteDate.Value = DateTime.Now;
                if (dtpNoteDateEnd != null) dtpNoteDateEnd.Value = DateTime.Now.AddDays(1);

                btnShowNotes_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки формы: " + ex.Message);
            }
        }

        private void LoadStatusIds()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    using (OleDbCommand cmd = new OleDbCommand("SELECT ID, status FROM statuses", con))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["ID"]);
                            string name = (reader["status"]?.ToString() ?? "").Trim();
                            if (name.Equals("Выполнено", StringComparison.OrdinalIgnoreCase))
                                statusCompletedId = id;
                            else if (name.Equals("В процессе", StringComparison.OrdinalIgnoreCase))
                                statusInProgressId = id;
                            else if (name.Equals("Просрочено", StringComparison.OrdinalIgnoreCase))
                                statusOverdueId = id;
                        }
                    }
                }
            }
            catch
            {
                statusCompletedId = 1;
                statusInProgressId = 2;
                statusOverdueId = 3;
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    DataTable dtCat = new DataTable();
                    new OleDbDataAdapter("SELECT ID, name_categories FROM categories", con).Fill(dtCat);

                    if (cmbNoteCategory != null)
                    {
                        cmbNoteCategory.DataSource = dtCat;
                        cmbNoteCategory.DisplayMember = "name_categories";
                        cmbNoteCategory.ValueMember = "ID";
                        cmbNoteCategory.SelectedIndex = -1;
                    }

                    DataTable dtPrio = new DataTable();
                    new OleDbDataAdapter("SELECT ID, name_prio FROM priorites", con).Fill(dtPrio);

                    if (cmbNotePriority != null)
                    {
                        cmbNotePriority.DataSource = dtPrio;
                        cmbNotePriority.DisplayMember = "name_prio";
                        cmbNotePriority.ValueMember = "ID";
                        cmbNotePriority.SelectedIndex = -1;
                    }

                    if (cmbFilterCategory != null)
                    {
                        cmbFilterCategory.DataSource = null;
                        cmbFilterCategory.DisplayMember = "";
                        cmbFilterCategory.ValueMember = "";
                        cmbFilterCategory.Items.Clear();
                        cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;

                        cmbFilterCategory.Items.Add("Все");
                        foreach (DataRow row in dtCat.Rows)
                            cmbFilterCategory.Items.Add(row["name_categories"].ToString());

                        cmbFilterCategory.SelectedIndex = -1;
                    }

                    if (cmbFilterPriority != null)
                    {
                        cmbFilterPriority.DataSource = null;
                        cmbFilterPriority.DisplayMember = "";
                        cmbFilterPriority.ValueMember = "";
                        cmbFilterPriority.Items.Clear();
                        cmbFilterPriority.DropDownStyle = ComboBoxStyle.DropDownList;

                        cmbFilterPriority.Items.Add("Все");
                        foreach (DataRow row in dtPrio.Rows)
                            cmbFilterPriority.Items.Add(row["name_prio"].ToString());

                        cmbFilterPriority.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списков: " + ex.Message);
            }
        }

        // ===== ПОКАЗАТЬ ВСЕ ЗАПИСИ (БЕЗ ФИЛЬТРОВ) =====
        private void btnShowNotes_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT e.ID_entries, e.title, e.text_entries, 
                                       c.name_categories AS Категория,
                                       p.name_prio AS Приоритет,
                                       s.status AS Статус,
                                       e.date_start AS Начало,
                                       e.date_end AS Конец
                                FROM ((entries e
                                LEFT JOIN categories c ON e.ID_categories = c.ID)
                                LEFT JOIN priorites p ON e.ID_priorites = p.ID)
                                LEFT JOIN statuses s ON e.ID_status = s.ID
                                WHERE e.ID_users = ?";

                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.Integer).Value = currentUserId;

                        DataTable dt = new DataTable();
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }

                        dgvNotes.DataSource = dt;
                        if (dgvNotes.Columns.Contains("ID_entries"))
                            dgvNotes.Columns["ID_entries"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message, "Ошибка");
            }
        }

        // ===== СБРОСИТЬ ФИЛЬТРЫ И ПОКАЗАТЬ ВСЁ =====
        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            if (cmbFilterCategory != null)
            {
                cmbFilterCategory.SelectedIndex = -1;
                cmbFilterCategory.Text = "";
            }
            if (cmbFilterPriority != null)
            {
                cmbFilterPriority.SelectedIndex = -1;
                cmbFilterPriority.Text = "";
            }
            if (chkOverdueOnly != null) chkOverdueOnly.Checked = false;
            if (txtSearch != null) txtSearch.Clear();

            btnShowNotes_Click(sender, e);
        }

        // ===== ПРИМЕНИТЬ ФИЛЬТРЫ =====
        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string category = (cmbFilterCategory != null && cmbFilterCategory.SelectedIndex >= 0)
                ? cmbFilterCategory.Text.Trim() : "";
            string priority = (cmbFilterPriority != null && cmbFilterPriority.SelectedIndex >= 0)
                ? cmbFilterPriority.Text.Trim() : "";
            bool overdue = chkOverdueOnly != null && chkOverdueOnly.Checked;
            string search = txtSearch != null ? txtSearch.Text.Trim() : "";

            string query = @"SELECT e.ID_entries, e.title, e.text_entries, 
                                   c.name_categories AS Категория,
                                   p.name_prio AS Приоритет,
                                   s.status AS Статус,
                                   e.date_start AS Начало,
                                   e.date_end AS Конец
                            FROM ((entries e
                            LEFT JOIN categories c ON e.ID_categories = c.ID)
                            LEFT JOIN priorites p ON e.ID_priorites = p.ID)
                            LEFT JOIN statuses s ON e.ID_status = s.ID
                            WHERE e.ID_users = ?";

            List<string> conditions = new List<string>();

            bool useCat = !string.IsNullOrEmpty(category) && category != "Все";
            bool usePrio = !string.IsNullOrEmpty(priority) && priority != "Все";

            if (useCat) conditions.Add("c.name_categories = ?");
            if (usePrio) conditions.Add("p.name_prio = ?");
            if (overdue) conditions.Add("(e.date_end < ? AND (e.ID_status IS NULL OR e.ID_status <> ?))");
            if (!string.IsNullOrEmpty(search)) conditions.Add("(e.title LIKE ? OR e.text_entries LIKE ?)");

            if (conditions.Count > 0)
                query += " AND " + string.Join(" AND ", conditions);

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.Integer).Value = currentUserId;

                        if (useCat)
                            cmd.Parameters.Add("@p2", OleDbType.VarWChar).Value = category;

                        if (usePrio)
                            cmd.Parameters.Add("@p3", OleDbType.VarWChar).Value = priority;

                        if (overdue)
                        {
                            cmd.Parameters.Add("@p4", OleDbType.Date).Value = DateTime.Now;
                            cmd.Parameters.Add("@p5", OleDbType.Integer).Value = statusCompletedId;
                        }

                        if (!string.IsNullOrEmpty(search))
                        {
                            string s = "%" + search + "%";
                            cmd.Parameters.Add("@p6", OleDbType.VarWChar).Value = s;
                            cmd.Parameters.Add("@p7", OleDbType.VarWChar).Value = s;
                        }

                        DataTable dt = new DataTable();
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }

                        dgvNotes.DataSource = dt;
                        if (dgvNotes.Columns.Contains("ID_entries"))
                            dgvNotes.Columns["ID_entries"].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка фильтрации: " + ex.Message, "Ошибка");
            }
        }

        // ===== ДОБАВЛЕНИЕ / СОХРАНЕНИЕ =====
        private void btnAddNote_Click(object sender, EventArgs e)
        {
            int catId = 0;
            int prioId = 0;
            try { if (cmbNoteCategory?.SelectedValue != null) catId = Convert.ToInt32(cmbNoteCategory.SelectedValue); } catch { }
            try { if (cmbNotePriority?.SelectedValue != null) prioId = Convert.ToInt32(cmbNotePriority.SelectedValue); } catch { }

            if (string.IsNullOrWhiteSpace(textNoteTitle?.Text))
            {
                MessageBox.Show("Введите заголовок!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (catId <= 0 || prioId <= 0)
            {
                MessageBox.Show("Выберите категорию и приоритет!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpNoteDateEnd != null && dtpNoteDate != null && dtpNoteDateEnd.Value < dtpNoteDate.Value)
            {
                MessageBox.Show("Дата окончания не может быть раньше начала!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    if (editingEntryId == 0)
                    {
                        int initialStatusId = dtpNoteDateEnd.Value < DateTime.Now ? statusOverdueId : statusInProgressId;

                        string query = @"INSERT INTO entries 
                            (ID_users, ID_categories, ID_priorites, ID_status, title, text_entries, date_start, date_end) 
                            VALUES (?, ?, ?, ?, ?, ?, ?, ?)";

                        using (OleDbCommand cmd = new OleDbCommand(query, con))
                        {
                            cmd.Parameters.Add("@p1", OleDbType.Integer).Value = currentUserId;
                            cmd.Parameters.Add("@p2", OleDbType.Integer).Value = catId;
                            cmd.Parameters.Add("@p3", OleDbType.Integer).Value = prioId;
                            cmd.Parameters.Add("@p4", OleDbType.Integer).Value = initialStatusId;
                            cmd.Parameters.Add("@p5", OleDbType.VarWChar).Value = textNoteTitle.Text.Trim();
                            cmd.Parameters.Add("@p6", OleDbType.VarWChar).Value = textNoteText != null ? textNoteText.Text : "";
                            cmd.Parameters.Add("@p7", OleDbType.Date).Value = dtpNoteDate.Value;
                            cmd.Parameters.Add("@p8", OleDbType.Date).Value = dtpNoteDateEnd.Value;
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Задача добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        string query = @"UPDATE entries SET 
                            ID_categories = ?, ID_priorites = ?, 
                            title = ?, text_entries = ?, 
                            date_start = ?, date_end = ?
                            WHERE ID_entries = ? AND ID_users = ?";

                        using (OleDbCommand cmd = new OleDbCommand(query, con))
                        {
                            cmd.Parameters.Add("@p1", OleDbType.Integer).Value = catId;
                            cmd.Parameters.Add("@p2", OleDbType.Integer).Value = prioId;
                            cmd.Parameters.Add("@p3", OleDbType.VarWChar).Value = textNoteTitle.Text.Trim();
                            cmd.Parameters.Add("@p4", OleDbType.VarWChar).Value = textNoteText != null ? textNoteText.Text : "";
                            cmd.Parameters.Add("@p5", OleDbType.Date).Value = dtpNoteDate.Value;
                            cmd.Parameters.Add("@p6", OleDbType.Date).Value = dtpNoteDateEnd.Value;
                            cmd.Parameters.Add("@p7", OleDbType.Integer).Value = editingEntryId;
                            cmd.Parameters.Add("@p8", OleDbType.Integer).Value = currentUserId;
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                ResetEditForm();
                btnShowNotes_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== РЕДАКТИРОВАНИЕ =====
        private void btnEditNote_Click(object sender, EventArgs e)
        {
            if (dgvNotes == null || dgvNotes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выберите задачу в таблице!", "Внимание");
                return;
            }

            DataGridViewRow r = dgvNotes.SelectedRows[0];
            editingEntryId = Convert.ToInt32(r.Cells["ID_entries"].Value);

            if (textNoteTitle != null) textNoteTitle.Text = r.Cells["title"].Value?.ToString() ?? "";
            if (textNoteText != null) textNoteText.Text = r.Cells["text_entries"].Value?.ToString() ?? "";

            if (r.Cells["Начало"].Value != null && r.Cells["Начало"].Value != DBNull.Value && dtpNoteDate != null)
                dtpNoteDate.Value = Convert.ToDateTime(r.Cells["Начало"].Value);
            if (r.Cells["Конец"].Value != null && r.Cells["Конец"].Value != DBNull.Value && dtpNoteDateEnd != null)
                dtpNoteDateEnd.Value = Convert.ToDateTime(r.Cells["Конец"].Value);

            string catName = r.Cells["Категория"].Value?.ToString() ?? "";
            string prioName = r.Cells["Приоритет"].Value?.ToString() ?? "";

            if (cmbNoteCategory != null)
            {
                foreach (object item in cmbNoteCategory.Items)
                {
                    DataRowView drv = item as DataRowView;
                    if (drv != null && drv.Row["name_categories"].ToString() == catName)
                    {
                        cmbNoteCategory.SelectedValue = drv.Row["ID"];
                        break;
                    }
                }
            }

            if (cmbNotePriority != null)
            {
                foreach (object item in cmbNotePriority.Items)
                {
                    DataRowView drv = item as DataRowView;
                    if (drv != null && drv.Row["name_prio"].ToString() == prioName)
                    {
                        cmbNotePriority.SelectedValue = drv.Row["ID"];
                        break;
                    }
                }
            }

            if (btnAddNote != null) btnAddNote.Text = "Сохранить изменения";
            if (btnCancelEdit != null) btnCancelEdit.Visible = true;
        }

        private void btnCancelEdit_Click(object sender, EventArgs e) => ResetEditForm();

        private void ResetEditForm()
        {
            editingEntryId = 0;
            if (textNoteTitle != null) textNoteTitle.Clear();
            if (textNoteText != null) textNoteText.Clear();
            if (cmbNoteCategory != null) cmbNoteCategory.SelectedIndex = -1;
            if (cmbNotePriority != null) cmbNotePriority.SelectedIndex = -1;
            if (dtpNoteDate != null) dtpNoteDate.Value = DateTime.Now;
            if (dtpNoteDateEnd != null) dtpNoteDateEnd.Value = DateTime.Now.AddDays(1);
            if (btnAddNote != null) btnAddNote.Text = "Добавить запись";
            if (btnCancelEdit != null) btnCancelEdit.Visible = false;
        }

        // ===== ДВОЙНОЙ КЛИК - СМЕНА СТАТУСА =====
        private void dgvNotes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNotes == null) return;
            int entryId = Convert.ToInt32(dgvNotes.Rows[e.RowIndex].Cells["ID_entries"].Value);
            string currentStatus = dgvNotes.Rows[e.RowIndex].Cells["Статус"].Value?.ToString() ?? "";

            if (currentStatus == "Выполнено")
            {
                MessageBox.Show("Задача уже выполнена!", "Внимание");
                return;
            }

            string msg = currentStatus == "Просрочено"
                ? "Задача просрочена. Отметить как выполненную?"
                : "Отметить задачу как выполненную?";

            if (MessageBox.Show(msg, "Вопрос", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ChangeStatus(entryId, "Выполнено");
                btnShowNotes_Click(sender, e);
            }
        }

        private void ChangeStatus(int entryId, string newStatus)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    int statusId = 0;
                    using (OleDbCommand cmd = new OleDbCommand("SELECT ID FROM statuses WHERE status = ?", con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.VarWChar).Value = newStatus;
                        object r = cmd.ExecuteScalar();
                        if (r != null) statusId = Convert.ToInt32(r);
                    }

                    if (statusId == 0) { MessageBox.Show("Статус не найден!", "Ошибка"); return; }

                    using (OleDbCommand cmd = new OleDbCommand("UPDATE entries SET ID_status = ? WHERE ID_entries = ? AND ID_users = ?", con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.Integer).Value = statusId;
                        cmd.Parameters.Add("@p2", OleDbType.Integer).Value = entryId;
                        cmd.Parameters.Add("@p3", OleDbType.Integer).Value = currentUserId;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка смены статуса: " + ex.Message, "Ошибка");
            }
        }

        // ===== ПОДСВЕТКА ПРОСРОЧЕННЫХ =====
        private void dgvNotes_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvNotes == null) return;

            var row = dgvNotes.Rows[e.RowIndex];
            string status = dgvNotes.Columns.Contains("Статус")
                ? (row.Cells["Статус"].Value?.ToString() ?? "")
                : "";

            if (status.Equals("Выполнено", StringComparison.OrdinalIgnoreCase))
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
                return;
            }

            if (!dgvNotes.Columns.Contains("Конец") || row.Cells["Конец"].Value == null || row.Cells["Конец"].Value == DBNull.Value) return;

            DateTime endDate;
            try
            {
                endDate = Convert.ToDateTime(row.Cells["Конец"].Value);
            }
            catch
            {
                return;
            }

            if (endDate < DateTime.Now)
            {
                row.DefaultCellStyle.BackColor = Color.LightCoral;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        // ===== ЗАЩИТА ОТ АНГЛИЙСКОЙ РАСКЛАДКИ =====
        private void TextBox_KeyPress_Cyrillic(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (char.IsLetter(e.KeyChar))
            {
                int code = e.KeyChar;
                bool isCyrillic = (code >= 0x0410 && code <= 0x044F) ||
                                  (code == 0x0401) ||
                                  (code == 0x0451);

                if (!isCyrillic)
                {
                    e.Handled = true;
                    MessageBox.Show("Пожалуйста, переключите раскладку на РУССКУЮ!\n\n" +
                                    "Латинские буквы вводить нельзя.",
                                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e) => this.Close();
    }
}
