using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace notesbook
{
    public partial class Form4 : Form
    {
        string dbPath = @"C:\Users\sayap\.gemini\antigravity\scratch\notesbook\NewNotesBook.accdb";
        string connectionString;
        int selectedEntryId = 0;

        HashSet<string> protectedTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "users", "entries", "categories", "priorites", "statuses"
        };

        public Form4()
        {
            connectionString = $@"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={dbPath};";
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            dtpEntryStart.Value = DateTime.Now;
            dtpEntryEnd.Value = DateTime.Now.AddDays(1);
            dtpStatFrom.Value = DateTime.Now.AddMonths(-1);
            dtpStatTo.Value = DateTime.Now.AddMonths(1);
            if (cmbStatChartMode.Items.Count > 0)
                cmbStatChartMode.SelectedIndex = 0;

            LoadCategories();
            LoadEntries();
            LoadTables();
            LoadStatFilterLists();
            LoadStats();
        }

        private void tabControlAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(connectionString)) return;
            if (tabControlAdmin.SelectedTab == tabPage4)
            {
                LoadStatFilterLists();
                LoadStats();
            }
            else if (tabControlAdmin.SelectedTab == tabPage2)
            {
                LoadEntries();
            }
        }

        // ===== КАТЕГОРИИ =====
        private void LoadCategories()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    DataTable dt = new DataTable();
                    new OleDbDataAdapter("SELECT ID, name_categories FROM categories", con).Fill(dt);
                    dgvCategories.DataSource = dt;
                    if (dgvCategories.Columns["ID"] != null)
                        dgvCategories.Columns["ID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCategories.Rows[e.RowIndex].Cells["name_categories"].Value != null)
                txtCategoryName.Text = dgvCategories.Rows[e.RowIndex].Cells["name_categories"].Value.ToString();
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Введите название категории!", "Внимание");
                return;
            }
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    using (OleDbCommand cmd = new OleDbCommand("INSERT INTO categories (name_categories) VALUES (?)", con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.VarWChar).Value = txtCategoryName.Text.Trim();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Категория добавлена!", "Успех");
                txtCategoryName.Clear();
                LoadCategories();
                LoadStatFilterLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null || string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show("Выберите категорию для изменения!", "Внимание");
                return;
            }
            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["ID"].Value);
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    using (OleDbCommand cmd = new OleDbCommand("UPDATE categories SET name_categories = ? WHERE ID = ?", con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.VarWChar).Value = txtCategoryName.Text.Trim();
                        cmd.Parameters.Add("@p2", OleDbType.Integer).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Категория изменена!", "Успех");
                txtCategoryName.Clear();
                LoadCategories();
                LoadStatFilterLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Выберите категорию для удаления!", "Внимание");
                return;
            }
            if (MessageBox.Show("Удалить эту категорию?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            int id = Convert.ToInt32(dgvCategories.CurrentRow.Cells["ID"].Value);
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    using (OleDbCommand cmd = new OleDbCommand("DELETE FROM categories WHERE ID = ?", con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.Integer).Value = id;
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Категория удалена!", "Успех");
                    }
                }
                txtCategoryName.Clear();
                LoadCategories();
                LoadStatFilterLists();
            }
            catch
            {
                MessageBox.Show("Нельзя удалить — категория используется в записях!", "Ошибка");
            }
        }

        // ===== ТАБЛИЦА ENTRIES: ДОБАВЛЕНИЕ, РЕДАКТИРОВАНИЕ, УДАЛЕНИЕ СТРОК С ВАЛИДАЦИЕЙ =====
        private void LoadEntries()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    DataTable dt = new DataTable();
                    new OleDbDataAdapter("SELECT * FROM entries ORDER BY ID_entries", con).Fill(dt);
                    dgvEntries.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки записей: " + ex.Message, "Ошибка");
            }
        }

        private void dgvEntries_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvEntries.Rows.Count) return;

            DataGridViewRow r = dgvEntries.Rows[e.RowIndex];
            if (r.Cells["ID_entries"].Value == null || r.Cells["ID_entries"].Value == DBNull.Value) return;

            selectedEntryId = Convert.ToInt32(r.Cells["ID_entries"].Value);
            txtEntryUserId.Text = r.Cells["ID_users"].Value?.ToString() ?? "";
            txtEntryCategoryId.Text = r.Cells["ID_categories"].Value?.ToString() ?? "";
            txtEntryPriorityId.Text = r.Cells["ID_priorites"].Value?.ToString() ?? "";
            txtEntryStatusId.Text = r.Cells["ID_status"].Value?.ToString() ?? "";
            txtEntryTitle.Text = r.Cells["title"].Value?.ToString() ?? "";
            txtEntryText.Text = r.Cells["text_entries"].Value?.ToString() ?? "";

            if (r.Cells["date_start"].Value != null && r.Cells["date_start"].Value != DBNull.Value)
                dtpEntryStart.Value = Convert.ToDateTime(r.Cells["date_start"].Value);
            if (r.Cells["date_end"].Value != null && r.Cells["date_end"].Value != DBNull.Value)
                dtpEntryEnd.Value = Convert.ToDateTime(r.Cells["date_end"].Value);
        }

        private void ClearEntryFields()
        {
            selectedEntryId = 0;
            txtEntryUserId.Clear();
            txtEntryCategoryId.Clear();
            txtEntryPriorityId.Clear();
            txtEntryStatusId.Clear();
            txtEntryTitle.Clear();
            txtEntryText.Clear();
            dtpEntryStart.Value = DateTime.Now;
            dtpEntryEnd.Value = DateTime.Now.AddDays(1);
        }

        private bool IdExistsInTable(OleDbConnection con, string tableName, int id, out string availableIds)
        {
            List<string> ids = new List<string>();
            bool found = false;
            using (OleDbCommand cmd = new OleDbCommand($"SELECT ID FROM [{tableName}] ORDER BY ID", con))
            using (OleDbDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    int cur = Convert.ToInt32(r[0]);
                    ids.Add(cur.ToString());
                    if (cur == id) found = true;
                }
            }
            availableIds = ids.Count > 0 ? string.Join(", ", ids) : "нет записей";
            return found;
        }

        private bool ValidateEntryInputs(OleDbConnection con, out int userId, out int catId, out int prioId, out int statusId)
        {
            userId = catId = prioId = statusId = 0;

            if (!int.TryParse(txtEntryUserId.Text.Trim(), out userId) || userId <= 0)
            {
                MessageBox.Show("Некорректный ID пользователя! Введите целое положительное число.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEntryUserId.Focus();
                return false;
            }
            if (!int.TryParse(txtEntryCategoryId.Text.Trim(), out catId) || catId <= 0)
            {
                MessageBox.Show("Некорректный ID категории! Введите целое положительное число.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEntryCategoryId.Focus();
                return false;
            }
            if (!int.TryParse(txtEntryPriorityId.Text.Trim(), out prioId) || prioId <= 0)
            {
                MessageBox.Show("Некорректный ID приоритета! Введите целое положительное число.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEntryPriorityId.Focus();
                return false;
            }
            if (!int.TryParse(txtEntryStatusId.Text.Trim(), out statusId) || statusId <= 0)
            {
                MessageBox.Show("Некорректный ID статуса! Введите целое положительное число.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEntryStatusId.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEntryTitle.Text))
            {
                MessageBox.Show("Введите заголовок записи!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEntryTitle.Focus();
                return false;
            }

            if (dtpEntryEnd.Value.Date < dtpEntryStart.Value.Date)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала!", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Проверка существования всех внешних ключей в связанных таблицах
            if (!IdExistsInTable(con, "users", userId, out string availUsers))
            {
                MessageBox.Show($"Пользователь с ID = {userId} не существует!\nДоступные ID пользователей: {availUsers}",
                    "Ошибка целостности данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEntryUserId.Focus();
                return false;
            }
            if (!IdExistsInTable(con, "categories", catId, out string availCats))
            {
                MessageBox.Show($"Категория с ID = {catId} не существует!\nДоступные ID категорий: {availCats}",
                    "Ошибка целостности данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEntryCategoryId.Focus();
                return false;
            }
            if (!IdExistsInTable(con, "priorites", prioId, out string availPrios))
            {
                MessageBox.Show($"Приоритет с ID = {prioId} не существует!\nДоступные ID приоритетов: {availPrios}",
                    "Ошибка целостности данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEntryPriorityId.Focus();
                return false;
            }
            if (!IdExistsInTable(con, "statuses", statusId, out string availStatuses))
            {
                MessageBox.Show($"Статус с ID = {statusId} не существует!\nДоступные ID статусов: {availStatuses}",
                    "Ошибка целостности данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEntryStatusId.Focus();
                return false;
            }

            return true;
        }

        private void btnAddEntry_Click(object sender, EventArgs e)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    if (!ValidateEntryInputs(con, out int userId, out int catId, out int prioId, out int statusId))
                        return;

                    string sql = @"INSERT INTO entries
                                   (ID_users, ID_categories, ID_priorites, ID_status, title, text_entries, date_start, date_end)
                                   VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.Integer).Value = userId;
                        cmd.Parameters.Add("@p2", OleDbType.Integer).Value = catId;
                        cmd.Parameters.Add("@p3", OleDbType.Integer).Value = prioId;
                        cmd.Parameters.Add("@p4", OleDbType.Integer).Value = statusId;
                        cmd.Parameters.Add("@p5", OleDbType.VarWChar).Value = txtEntryTitle.Text.Trim();
                        cmd.Parameters.Add("@p6", OleDbType.VarWChar).Value = txtEntryText.Text;
                        cmd.Parameters.Add("@p7", OleDbType.Date).Value = dtpEntryStart.Value;
                        cmd.Parameters.Add("@p8", OleDbType.Date).Value = dtpEntryEnd.Value;
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearEntryFields();
                LoadEntries();
                LoadStats();
                MessageBox.Show("Запись успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления записи:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditEntry_Click(object sender, EventArgs e)
        {
            if (selectedEntryId <= 0)
            {
                MessageBox.Show("Сначала выберите запись в таблице для редактирования!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    if (!ValidateEntryInputs(con, out int userId, out int catId, out int prioId, out int statusId))
                        return;

                    string sql = @"UPDATE entries SET
                                   ID_users = ?, ID_categories = ?, ID_priorites = ?, ID_status = ?,
                                   title = ?, text_entries = ?, date_start = ?, date_end = ?
                                   WHERE ID_entries = ?";
                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.Integer).Value = userId;
                        cmd.Parameters.Add("@p2", OleDbType.Integer).Value = catId;
                        cmd.Parameters.Add("@p3", OleDbType.Integer).Value = prioId;
                        cmd.Parameters.Add("@p4", OleDbType.Integer).Value = statusId;
                        cmd.Parameters.Add("@p5", OleDbType.VarWChar).Value = txtEntryTitle.Text.Trim();
                        cmd.Parameters.Add("@p6", OleDbType.VarWChar).Value = txtEntryText.Text;
                        cmd.Parameters.Add("@p7", OleDbType.Date).Value = dtpEntryStart.Value;
                        cmd.Parameters.Add("@p8", OleDbType.Date).Value = dtpEntryEnd.Value;
                        cmd.Parameters.Add("@p9", OleDbType.Integer).Value = selectedEntryId;
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearEntryFields();
                LoadEntries();
                LoadStats();
                MessageBox.Show("Запись успешно изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования записи:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteEntry_Click(object sender, EventArgs e)
        {
            if (selectedEntryId <= 0)
            {
                MessageBox.Show("Сначала выберите запись в таблице для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить запись с ID = {selectedEntryId}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    using (OleDbCommand cmd = new OleDbCommand("DELETE FROM entries WHERE ID_entries = ?", con))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.Integer).Value = selectedEntryId;
                        cmd.ExecuteNonQuery();
                    }
                }

                ClearEntryFields();
                LoadEntries();
                LoadStats();
                MessageBox.Show("Запись удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления записи:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearEntry_Click(object sender, EventArgs e) => ClearEntryFields();

        private void btnRefreshEntries_Click(object sender, EventArgs e) => LoadEntries();

        // ===== ТАБЛИЦЫ =====
        private void LoadTables()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    DataTable schema = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Таблица", typeof(string));
                    dt.Columns.Add("Тип", typeof(string));

                    if (schema != null)
                    {
                        foreach (DataRow row in schema.Rows)
                        {
                            string name = row["TABLE_NAME"].ToString();
                            if (name.StartsWith("MSys", StringComparison.OrdinalIgnoreCase))
                                continue;

                            string label = protectedTables.Contains(name) ? "системная (защита)" : "пользовательская";
                            dt.Rows.Add(name, label);
                        }
                    }

                    dgvTables.DataSource = dt;
                    if (dgvTables.Columns.Count > 0)
                    {
                        dgvTables.Columns[0].Width = 250;
                        dgvTables.Columns[1].Width = 180;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка таблиц: " + ex.Message);
            }
        }

        private void btnCreateTable_Click(object sender, EventArgs e)
        {
            string initialName = txtNewTableName != null ? txtNewTableName.Text.Trim() : "";
            FormCreateTable form = new FormCreateTable(connectionString, initialName);
            if (form.ShowDialog() == DialogResult.OK)
            {
                if (txtNewTableName != null) txtNewTableName.Clear();
                LoadTables();
                LoadEntries();
            }
        }

        private void btnDeleteTable_Click(object sender, EventArgs e)
        {
            if (dgvTables.CurrentRow == null)
            {
                MessageBox.Show("Выберите таблицу для удаления!", "Внимание");
                return;
            }

            string tableName = dgvTables.CurrentRow.Cells["Таблица"].Value.ToString();

            if (protectedTables.Contains(tableName))
            {
                MessageBox.Show($"Таблица '{tableName}' является системной — её нельзя удалить!", "Запрещено");
                return;
            }

            if (MessageBox.Show($"Удалить таблицу '{tableName}'?\n\nБудут разорваны все связи, удалён лишний столбец внешнего ключа в связанной таблице и затем удалена сама таблица.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    DataTable fkSchema = con.GetOleDbSchemaTable(OleDbSchemaGuid.Foreign_Keys, null);

                    List<Tuple<string, string>> columnsToDrop = new List<Tuple<string, string>>();
                    HashSet<string> droppedConstraints = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    if (fkSchema != null)
                    {
                        foreach (DataRow row in fkSchema.Rows)
                        {
                            string pkTable = row["PK_TABLE_NAME"]?.ToString() ?? "";
                            string fkTable = row["FK_TABLE_NAME"]?.ToString() ?? "";
                            string fkColumn = row["FK_COLUMN_NAME"]?.ToString() ?? "";
                            string fkName = row["FK_NAME"]?.ToString() ?? "";

                            if (string.IsNullOrEmpty(fkTable) || string.IsNullOrEmpty(fkName))
                                continue;

                            bool isChildOfDeleted = pkTable.Equals(tableName, StringComparison.OrdinalIgnoreCase);
                            bool isParentOfDeleted = fkTable.Equals(tableName, StringComparison.OrdinalIgnoreCase);

                            if (isChildOfDeleted || isParentOfDeleted)
                            {
                                string constraintKey = $"{fkTable}|{fkName}";
                                if (droppedConstraints.Add(constraintKey))
                                {
                                    string dropFkSql = $"ALTER TABLE [{fkTable}] DROP CONSTRAINT [{fkName}]";
                                    using (OleDbCommand cmd = new OleDbCommand(dropFkSql, con))
                                    {
                                        cmd.ExecuteNonQuery();
                                    }
                                }

                                if (isChildOfDeleted && !fkTable.Equals(tableName, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(fkColumn))
                                {
                                    columnsToDrop.Add(Tuple.Create(fkTable, fkColumn));
                                }
                            }
                        }
                    }

                    HashSet<string> droppedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var item in columnsToDrop)
                    {
                        string colKey = $"{item.Item1}|{item.Item2}";
                        if (droppedColumns.Add(colKey))
                        {
                            DropIndexesOnColumn(con, item.Item1, item.Item2);

                            string dropColSql = $"ALTER TABLE [{item.Item1}] DROP COLUMN [{item.Item2}]";
                            using (OleDbCommand cmd = new OleDbCommand(dropColSql, con))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    string dropTableSql = $"DROP TABLE [{tableName}]";
                    using (OleDbCommand cmd = new OleDbCommand(dropTableSql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                OleDbConnection.ReleaseObjectPool();
                MessageBox.Show($"Таблица '{tableName}', её связи и лишний столбец успешно удалены!", "Успех");
                LoadTables();
                LoadEntries();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка");
            }
        }

        private void DropIndexesOnColumn(OleDbConnection con, string tableName, string columnName)
        {
            try
            {
                DataTable indexes = con.GetOleDbSchemaTable(OleDbSchemaGuid.Indexes, new object[] { null, null, null, null, tableName });
                if (indexes == null) return;

                HashSet<string> droppedIdx = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in indexes.Rows)
                {
                    string col = row["COLUMN_NAME"]?.ToString() ?? "";
                    string idxName = row["INDEX_NAME"]?.ToString() ?? "";
                    bool isPrimary = row["PRIMARY_KEY"] != DBNull.Value && Convert.ToBoolean(row["PRIMARY_KEY"]);

                    if (!isPrimary && col.Equals(columnName, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(idxName))
                    {
                        if (droppedIdx.Add(idxName))
                        {
                            using (OleDbCommand cmd = new OleDbCommand($"DROP INDEX [{idxName}] ON [{tableName}]", con))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        // ===== СТАТИСТИКА ПО ПАРАМЕТРАМ ВЫБОРКИ, ГРАФИКИ И EXCEL =====
        private class StatsSnapshot
        {
            public int TotalUsers { get; set; }
            public int TotalNotes { get; set; }
            public int Completed { get; set; }
            public int Overdue { get; set; }
            public int InProgress { get; set; }
            public string FilterDescription { get; set; } = "Все данные";
            public string ChartMode { get; set; } = "По статусам и категориям";
            public List<KeyValuePair<string, int>> ByCategory { get; set; } = new List<KeyValuePair<string, int>>();
            public List<KeyValuePair<string, int>> ByPriority { get; set; } = new List<KeyValuePair<string, int>>();
            public List<KeyValuePair<string, int>> ByUser { get; set; } = new List<KeyValuePair<string, int>>();
        }

        private void LoadStatFilterLists()
        {
            try
            {
                string prevUser = cmbStatUser.Text;
                string prevCat = cmbStatCategory.Text;

                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    cmbStatUser.Items.Clear();
                    cmbStatUser.Items.Add("Все");
                    using (OleDbCommand cmd = new OleDbCommand("SELECT login FROM users ORDER BY login", con))
                    using (OleDbDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            cmbStatUser.Items.Add(r[0].ToString());
                    }
                    cmbStatUser.SelectedIndex = cmbStatUser.Items.Contains(prevUser) ? cmbStatUser.Items.IndexOf(prevUser) : 0;

                    cmbStatCategory.Items.Clear();
                    cmbStatCategory.Items.Add("Все");
                    using (OleDbCommand cmd = new OleDbCommand("SELECT name_categories FROM categories ORDER BY name_categories", con))
                    using (OleDbDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                            cmbStatCategory.Items.Add(r[0].ToString());
                    }
                    cmbStatCategory.SelectedIndex = cmbStatCategory.Items.Contains(prevCat) ? cmbStatCategory.Items.IndexOf(prevCat) : 0;
                }
            }
            catch
            {
            }
        }

        private void BuildWhereClause(out string whereSql, out List<Tuple<OleDbType, object>> parameters, out string filterDesc)
        {
            List<string> conds = new List<string>();
            parameters = new List<Tuple<OleDbType, object>>();
            List<string> descParts = new List<string>();

            if (chkStatDateFilter != null && chkStatDateFilter.Checked)
            {
                DateTime from = dtpStatFrom.Value.Date;
                DateTime to = dtpStatTo.Value.Date.AddDays(1).AddSeconds(-1);
                conds.Add("(e.date_start >= ? AND e.date_start <= ?)");
                parameters.Add(Tuple.Create(OleDbType.Date, (object)from));
                parameters.Add(Tuple.Create(OleDbType.Date, (object)to));
                descParts.Add($"период {from:dd.MM.yyyy} — {dtpStatTo.Value:dd.MM.yyyy}");
            }

            string userFilter = cmbStatUser != null ? cmbStatUser.Text.Trim() : "";
            if (!string.IsNullOrEmpty(userFilter) && userFilter != "Все")
            {
                conds.Add("u.login = ?");
                parameters.Add(Tuple.Create(OleDbType.VarWChar, (object)userFilter));
                descParts.Add($"пользователь: {userFilter}");
            }

            string catFilter = cmbStatCategory != null ? cmbStatCategory.Text.Trim() : "";
            if (!string.IsNullOrEmpty(catFilter) && catFilter != "Все")
            {
                conds.Add("c.name_categories = ?");
                parameters.Add(Tuple.Create(OleDbType.VarWChar, (object)catFilter));
                descParts.Add($"категория: {catFilter}");
            }

            whereSql = conds.Count > 0 ? " WHERE " + string.Join(" AND ", conds) : "";
            filterDesc = descParts.Count > 0 ? string.Join("; ", descParts) : "Все данные (без ограничений)";
        }

        private void AddParams(OleDbCommand cmd, List<Tuple<OleDbType, object>> parameters)
        {
            int i = 1;
            foreach (var p in parameters)
                cmd.Parameters.Add("@p" + (i++), p.Item1).Value = p.Item2;
        }

        private StatsSnapshot CollectStats()
        {
            StatsSnapshot s = new StatsSnapshot();
            s.ChartMode = (cmbStatChartMode != null && !string.IsNullOrEmpty(cmbStatChartMode.Text))
                ? cmbStatChartMode.Text
                : "По статусам и категориям";

            BuildWhereClause(out string whereSql, out List<Tuple<OleDbType, object>> parameters, out string filterDesc);
            s.FilterDescription = filterDesc;

            string baseJoin = @"FROM (((entries e
                                LEFT JOIN users u ON e.ID_users = u.ID)
                                LEFT JOIN categories c ON e.ID_categories = c.ID)
                                LEFT JOIN priorites p ON e.ID_priorites = p.ID)
                                LEFT JOIN statuses st ON e.ID_status = st.ID";

            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                con.Open();

                using (OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM users", con))
                    s.TotalUsers = Convert.ToInt32(cmd.ExecuteScalar());

                using (OleDbCommand cmd = new OleDbCommand($"SELECT COUNT(*) {baseJoin} {whereSql}", con))
                {
                    AddParams(cmd, parameters);
                    s.TotalNotes = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string completedCond = string.IsNullOrEmpty(whereSql)
                    ? " WHERE st.status = 'Выполнено'"
                    : whereSql + " AND st.status = 'Выполнено'";
                using (OleDbCommand cmd = new OleDbCommand($"SELECT COUNT(*) {baseJoin} {completedCond}", con))
                {
                    AddParams(cmd, parameters);
                    s.Completed = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string overdueCond = string.IsNullOrEmpty(whereSql)
                    ? " WHERE (st.status = 'Просрочено' OR ((st.status IS NULL OR st.status <> 'Выполнено') AND e.date_end < ?))"
                    : whereSql + " AND (st.status = 'Просрочено' OR ((st.status IS NULL OR st.status <> 'Выполнено') AND e.date_end < ?))";
                using (OleDbCommand cmd = new OleDbCommand($"SELECT COUNT(*) {baseJoin} {overdueCond}", con))
                {
                    AddParams(cmd, parameters);
                    cmd.Parameters.Add("@pNow", OleDbType.Date).Value = DateTime.Now;
                    s.Overdue = Convert.ToInt32(cmd.ExecuteScalar());
                }

                s.InProgress = Math.Max(0, s.TotalNotes - s.Completed - s.Overdue);

                // Группировка по категориям (по выборке)
                using (OleDbCommand cmd = new OleDbCommand($"SELECT c.name_categories, COUNT(e.ID_entries) {baseJoin} {whereSql} GROUP BY c.name_categories", con))
                {
                    AddParams(cmd, parameters);
                    using (OleDbDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string name = (r[0] != DBNull.Value && !string.IsNullOrEmpty(r[0].ToString())) ? r[0].ToString() : "Без категории";
                            s.ByCategory.Add(new KeyValuePair<string, int>(name, Convert.ToInt32(r[1])));
                        }
                    }
                }

                // Группировка по приоритетам (по выборке)
                using (OleDbCommand cmd = new OleDbCommand($"SELECT p.name_prio, COUNT(e.ID_entries) {baseJoin} {whereSql} GROUP BY p.name_prio", con))
                {
                    AddParams(cmd, parameters);
                    using (OleDbDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string name = (r[0] != DBNull.Value && !string.IsNullOrEmpty(r[0].ToString())) ? r[0].ToString() : "Без приоритета";
                            s.ByPriority.Add(new KeyValuePair<string, int>(name, Convert.ToInt32(r[1])));
                        }
                    }
                }

                // Группировка по пользователям (по выборке)
                using (OleDbCommand cmd = new OleDbCommand($"SELECT u.login, COUNT(e.ID_entries) {baseJoin} {whereSql} GROUP BY u.login", con))
                {
                    AddParams(cmd, parameters);
                    using (OleDbDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string name = (r[0] != DBNull.Value && !string.IsNullOrEmpty(r[0].ToString())) ? r[0].ToString() : "Неизвестный";
                            s.ByUser.Add(new KeyValuePair<string, int>(name, Convert.ToInt32(r[1])));
                        }
                    }
                }
            }
            return s;
        }

        private void LoadStats()
        {
            try
            {
                if (chkStatDateFilter != null && chkStatDateFilter.Checked && dtpStatTo.Value.Date < dtpStatFrom.Value.Date)
                {
                    MessageBox.Show("Дата «по» не может быть раньше даты «с»!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                StatsSnapshot s = CollectStats();
                lblStatUsers.Text = "Всего пользователей: " + s.TotalUsers;
                lblStatNotes.Text = "Записей в выборке: " + s.TotalNotes;
                lblStatCompleted.Text = "Выполнено: " + s.Completed;
                lblStatInProgress.Text = "В процессе: " + s.InProgress;
                lblStatOverdue.Text = "Просрочено: " + s.Overdue;

                if (chartStats != null && chartStats.Visible)
                    RenderChart(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки статистики: " + ex.Message, "Ошибка");
            }
        }

        private void AddColumnChartArea(string areaName, string titleText, ElementPosition pos, List<KeyValuePair<string, int>> data, Color[] colors)
        {
            ChartArea area = new ChartArea(areaName);
            area.Position = pos;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            area.AxisX.Interval = 1;
            chartStats.ChartAreas.Add(area);

            Title title = new Title(titleText, Docking.Top, new Font("Segoe UI", 10f, FontStyle.Bold), Color.FromArgb(31, 78, 120));
            title.DockedToChartArea = areaName;
            title.IsDockedInsideChartArea = false;
            chartStats.Titles.Add(title);

            Series series = new Series(areaName + "_Series");
            series.ChartArea = areaName;
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            series["PointWidth"] = "0.55";

            int idxColor = 0;
            foreach (var item in data)
            {
                int p = series.Points.AddXY(item.Key, item.Value);
                series.Points[p].Color = colors[idxColor % colors.Length];
                idxColor++;
            }
            chartStats.Series.Add(series);
        }

        private void AddDoughnutChartArea(string areaName, string titleText, ElementPosition areaPos, ElementPosition legendPos, List<KeyValuePair<string, int>> data, Color[] colors)
        {
            ChartArea area = new ChartArea(areaName);
            area.Position = areaPos;
            chartStats.ChartAreas.Add(area);

            Title title = new Title(titleText, Docking.Top, new Font("Segoe UI", 10f, FontStyle.Bold), Color.FromArgb(31, 78, 120));
            title.DockedToChartArea = areaName;
            title.IsDockedInsideChartArea = false;
            chartStats.Titles.Add(title);

            Legend legend = new Legend(areaName + "_Legend");
            legend.Docking = Docking.Bottom;
            legend.Alignment = StringAlignment.Center;
            legend.Position = legendPos;
            legend.Font = new Font("Segoe UI", 8.5f);
            chartStats.Legends.Add(legend);

            Series series = new Series(areaName + "_Series");
            series.ChartArea = areaName;
            series.Legend = legend.Name;
            series.ChartType = SeriesChartType.Doughnut;
            series["PieLabelStyle"] = "Outside";
            series.Label = "#PERCENT{P0}";
            series.LegendText = "#VALX (#VAL)";
            series.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            int idxColor = 0;
            foreach (var item in data)
            {
                int p = series.Points.AddXY(item.Key, item.Value);
                series.Points[p].Color = colors[idxColor % colors.Length];
                idxColor++;
            }
            chartStats.Series.Add(series);
        }

        private void RenderChart(StatsSnapshot s)
        {
            chartStats.Series.Clear();
            chartStats.ChartAreas.Clear();
            chartStats.Legends.Clear();
            chartStats.Titles.Clear();
            chartStats.BackColor = Color.White;

            Color[] statusColors = { Color.FromArgb(76, 175, 80), Color.FromArgb(33, 150, 243), Color.FromArgb(244, 67, 54) };
            Color[] palette =
            {
                Color.FromArgb(63, 81, 181),
                Color.FromArgb(0, 150, 136),
                Color.FromArgb(255, 152, 0),
                Color.FromArgb(156, 39, 176),
                Color.FromArgb(121, 85, 72)
            };

            List<KeyValuePair<string, int>> statusData = new List<KeyValuePair<string, int>>
            {
                new KeyValuePair<string, int>("Выполнено", s.Completed),
                new KeyValuePair<string, int>("В процессе", s.InProgress),
                new KeyValuePair<string, int>("Просрочено", s.Overdue)
            };

            if (s.ChartMode == "По статусам")
            {
                AddColumnChartArea("StatusArea", "Записи по статусам", new ElementPosition(4, 14, 92, 82), statusData, statusColors);
            }
            else if (s.ChartMode == "По категориям")
            {
                AddDoughnutChartArea("CatArea", "Записи по категориям", new ElementPosition(15, 14, 70, 62), new ElementPosition(10, 78, 80, 20), s.ByCategory, palette);
            }
            else if (s.ChartMode == "По приоритетам")
            {
                AddColumnChartArea("PrioArea", "Записи по приоритетам", new ElementPosition(4, 14, 92, 82), s.ByPriority, palette);
            }
            else if (s.ChartMode == "По пользователям")
            {
                AddColumnChartArea("UserArea", "Записи по пользователям", new ElementPosition(4, 14, 92, 82), s.ByUser, palette);
            }
            else
            {
                AddColumnChartArea("StatusArea", "По статусам", new ElementPosition(2, 14, 48, 82), statusData, statusColors);
                AddDoughnutChartArea("CatArea", "По категориям", new ElementPosition(52, 14, 46, 62), new ElementPosition(52, 78, 46, 20), s.ByCategory, palette);
            }
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            chartStats.Visible = true;
            LoadStats();
        }

        private void btnResetStatFilter_Click(object sender, EventArgs e)
        {
            chkStatDateFilter.Checked = false;
            if (cmbStatUser.Items.Count > 0) cmbStatUser.SelectedIndex = 0;
            if (cmbStatCategory.Items.Count > 0) cmbStatCategory.SelectedIndex = 0;
            if (cmbStatChartMode.Items.Count > 0) cmbStatChartMode.SelectedIndex = 0;
            LoadStats();
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (chkStatDateFilter != null && chkStatDateFilter.Checked && dtpStatTo.Value.Date < dtpStatFrom.Value.Date)
            {
                MessageBox.Show("Дата «по» не может быть раньше даты «с»!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Сохранить отчет в Excel";
                sfd.Filter = "Книга Excel (*.xlsx)|*.xlsx";
                sfd.FileName = $"Статистика_{DateTime.Now:yyyy-MM-dd}.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                string filePath = sfd.FileName;
                dynamic excelApp = null;
                dynamic workbook = null;
                dynamic sheet = null;

                try
                {
                    Type excelType = Type.GetTypeFromProgID("Excel.Application");
                    if (excelType == null)
                    {
                        MessageBox.Show("Microsoft Excel не установлен на этом компьютере!", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    StatsSnapshot s = CollectStats();

                    excelApp = Activator.CreateInstance(excelType);
                    excelApp.Visible = false;
                    excelApp.DisplayAlerts = false;

                    workbook = excelApp.Workbooks.Add();
                    sheet = workbook.ActiveSheet;
                    sheet.Name = "Статистика";

                    // Простой заголовок + условия выборки
                    sheet.Cells[1, 1] = "Отчет по системе «Записная книжка»";
                    sheet.Cells[1, 1].Font.Bold = true;
                    sheet.Cells[1, 1].Font.Size = 13;
                    sheet.Cells[2, 1] = "Дата: " + DateTime.Now.ToString("dd.MM.yyyy") + " | Выборка: " + s.FilterDescription;

                    // Таблица 1: сводка по выборке
                    sheet.Cells[4, 1] = "Показатель";
                    sheet.Cells[4, 2] = "Количество";
                    sheet.Range["A4:B4"].Font.Bold = true;
                    sheet.Range["A4:B4"].Interior.Color = ColorTranslator.ToOle(Color.LightGray);

                    sheet.Cells[5, 1] = "Всего пользователей"; sheet.Cells[5, 2] = s.TotalUsers;
                    sheet.Cells[6, 1] = "Записей в выборке"; sheet.Cells[6, 2] = s.TotalNotes;
                    sheet.Cells[7, 1] = "Выполнено"; sheet.Cells[7, 2] = s.Completed;
                    sheet.Cells[8, 1] = "В процессе"; sheet.Cells[8, 2] = s.InProgress;
                    sheet.Cells[9, 1] = "Просрочено"; sheet.Cells[9, 2] = s.Overdue;
                    sheet.Range["A4:B9"].Borders.LineStyle = 1;

                    // Таблица 2: выбранная группировка
                    string groupHeader = "Категория";
                    List<KeyValuePair<string, int>> groupData = s.ByCategory;
                    int groupChartType = -4120; // xlDoughnut

                    if (s.ChartMode == "По приоритетам")
                    {
                        groupHeader = "Приоритет";
                        groupData = s.ByPriority;
                        groupChartType = 51; // xlColumnClustered
                    }
                    else if (s.ChartMode == "По пользователям")
                    {
                        groupHeader = "Пользователь";
                        groupData = s.ByUser;
                        groupChartType = 51; // xlColumnClustered
                    }

                    sheet.Cells[11, 1] = groupHeader;
                    sheet.Cells[11, 2] = "Количество";
                    sheet.Range["A11:B11"].Font.Bold = true;
                    sheet.Range["A11:B11"].Interior.Color = ColorTranslator.ToOle(Color.LightGray);

                    int row = 12;
                    foreach (var item in groupData)
                    {
                        sheet.Cells[row, 1] = item.Key;
                        sheet.Cells[row, 2] = item.Value;
                        row++;
                    }
                    if (row > 12)
                        sheet.Range[$"A11:B{row - 1}"].Borders.LineStyle = 1;

                    sheet.Columns["A:B"].AutoFit();

                    // Диаграммы — точно соответствуют выбранному режиму в форме
                    dynamic charts = sheet.ChartObjects();

                    if (s.ChartMode == "По статусам")
                    {
                        dynamic chObj = charts.Add(220, 40, 360, 220);
                        dynamic ch = chObj.Chart;
                        ch.ChartType = 51;
                        ch.SetSourceData(sheet.Range["A7:B9"]);
                        ch.HasTitle = true;
                        ch.ChartTitle.Text = "По статусам";
                        ch.HasLegend = false;
                    }
                    else if (s.ChartMode == "По категориям" || s.ChartMode == "По приоритетам" || s.ChartMode == "По пользователям")
                    {
                        if (row > 12)
                        {
                            dynamic chObj = charts.Add(220, 40, 360, 220);
                            dynamic ch = chObj.Chart;
                            ch.ChartType = groupChartType;
                            ch.SetSourceData(sheet.Range[$"A11:B{row - 1}"]);
                            ch.HasTitle = true;
                            ch.ChartTitle.Text = s.ChartMode;
                            ch.HasLegend = (groupChartType == -4120);
                        }
                    }
                    else
                    {
                        dynamic chartStatusObj = charts.Add(220, 40, 340, 210);
                        dynamic chartStatus = chartStatusObj.Chart;
                        chartStatus.ChartType = 51;
                        chartStatus.SetSourceData(sheet.Range["A7:B9"]);
                        chartStatus.HasTitle = true;
                        chartStatus.ChartTitle.Text = "По статусам";
                        chartStatus.HasLegend = false;

                        if (row > 12)
                        {
                            dynamic chartCatObj = charts.Add(220, 265, 340, 210);
                            dynamic chartCat = chartCatObj.Chart;
                            chartCat.ChartType = -4120;
                            chartCat.SetSourceData(sheet.Range[$"A11:B{row - 1}"]);
                            chartCat.HasTitle = true;
                            chartCat.ChartTitle.Text = "По категориям";
                            chartCat.HasLegend = true;
                        }
                    }

                    workbook.SaveAs(filePath, 51);
                    workbook.Close(false);
                    excelApp.Quit();

                    if (MessageBox.Show($"Отчет сохранен:\n{filePath}\n\nОткрыть файл?",
                        "Готово", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    try { if (workbook != null) workbook.Close(false); } catch { }
                    try { if (excelApp != null) excelApp.Quit(); } catch { }
                    MessageBox.Show("Ошибка экспорта в Excel:\n" + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    try { if (sheet != null) Marshal.ReleaseComObject(sheet); } catch { }
                    try { if (workbook != null) Marshal.ReleaseComObject(workbook); } catch { }
                    try { if (excelApp != null) Marshal.ReleaseComObject(excelApp); } catch { }
                }
            }
        }

        private void btnRefreshStats_Click(object sender, EventArgs e) { LoadStats(); }

        private void btnAdminLogout_Click(object sender, EventArgs e) { this.Close(); }
    }
}
