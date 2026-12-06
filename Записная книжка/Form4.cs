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

        HashSet<string> protectedTables = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "users", "entries", "categories", "priorites", "statuses"
        };

        HashSet<string> protectedEntriesColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ID_entries", "ID_users", "ID_categories", "ID_priorites", "ID_status",
            "title", "text_entries", "date_start", "date_end", "count_days"
        };

        public Form4()
        {
            connectionString = $@"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={dbPath};";
            InitializeComponent();
            if (cmbNewColumnType != null && cmbNewColumnType.Items.Count > 0)
                cmbNewColumnType.SelectedIndex = 0;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadEntries();
            LoadTables();
            LoadStats();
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
            }
            catch
            {
                MessageBox.Show("Нельзя удалить — категория используется в записях!", "Ошибка");
            }
        }

        // ===== ТАБЛИЦА ENTRIES И УПРАВЛЕНИЕ КОЛОНКАМИ =====
        private void LoadEntries()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    DataTable dt = new DataTable();
                    new OleDbDataAdapter("SELECT * FROM entries", con).Fill(dt);
                    dgvEntries.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки таблицы entries: " + ex.Message, "Ошибка");
            }
        }

        private void btnRefreshEntries_Click(object sender, EventArgs e)
        {
            LoadEntries();
        }

        private void dgvEntries_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex >= 0 && e.ColumnIndex < dgvEntries.Columns.Count)
            {
                string colName = dgvEntries.Columns[e.ColumnIndex].Name;
                if (!protectedEntriesColumns.Contains(colName))
                    txtNewColumnName.Text = colName;
            }
        }

        private void btnEditColumn_Click(object sender, EventArgs e)
        {
            if (dgvEntries.CurrentCell == null)
            {
                MessageBox.Show("Выберите ячейку в колонке, которую хотите изменить!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string oldColName = dgvEntries.Columns[dgvEntries.CurrentCell.ColumnIndex].Name;
            if (protectedEntriesColumns.Contains(oldColName))
            {
                MessageBox.Show($"Колонка '{oldColName}' является системной — её нельзя изменять!",
                    "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newColName = txtNewColumnName.Text.Trim();
            string newColType = cmbNewColumnType.Text;

            if (string.IsNullOrWhiteSpace(newColType))
            {
                MessageBox.Show("Выберите новый тип данных колонки!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(newColName))
                newColName = oldColName;

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    if (oldColName.Equals(newColName, StringComparison.OrdinalIgnoreCase))
                    {
                        // Меняем тип существующей колонки через SQL
                        string sql = $"ALTER TABLE [entries] ALTER COLUMN [{oldColName}] {newColType}";
                        using (OleDbCommand cmd = new OleDbCommand(sql, con))
                            cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        // Переименование + смена типа через SQL (в Access нет RENAME COLUMN)
                        using (OleDbCommand addCmd = new OleDbCommand($"ALTER TABLE [entries] ADD COLUMN [{newColName}] {newColType}", con))
                            addCmd.ExecuteNonQuery();

                        try
                        {
                            using (OleDbCommand copyCmd = new OleDbCommand($"UPDATE [entries] SET [{newColName}] = [{oldColName}]", con))
                                copyCmd.ExecuteNonQuery();
                        }
                        catch
                        {
                            // Если типы несовместимы при копировании данных — оставляем новую колонку пустой
                        }

                        DropIndexesOnColumn(con, "entries", oldColName);
                        using (OleDbCommand dropCmd = new OleDbCommand($"ALTER TABLE [entries] DROP COLUMN [{oldColName}]", con))
                            dropCmd.ExecuteNonQuery();
                    }
                }

                OleDbConnection.ReleaseObjectPool();
                txtNewColumnName.Clear();
                LoadEntries();
                MessageBox.Show($"Колонка '{oldColName}' успешно изменена ({newColName}, {newColType})!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения колонки:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddColumn_Click(object sender, EventArgs e)
        {
            string colName = txtNewColumnName.Text.Trim();
            string colType = cmbNewColumnType.Text;

            if (string.IsNullOrWhiteSpace(colName))
            {
                MessageBox.Show("Введите имя новой колонки!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(colType))
            {
                MessageBox.Show("Выберите тип данных колонки!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    string sql = $"ALTER TABLE [entries] ADD COLUMN [{colName}] {colType}";
                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                OleDbConnection.ReleaseObjectPool();
                txtNewColumnName.Clear();
                LoadEntries();
                MessageBox.Show($"Колонка '{colName}' ({colType}) успешно добавлена в таблицу entries!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления колонки:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDropColumn_Click(object sender, EventArgs e)
        {
            if (dgvEntries.CurrentCell == null)
            {
                MessageBox.Show("Выберите ячейку в колонке, которую хотите удалить!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string colName = dgvEntries.Columns[dgvEntries.CurrentCell.ColumnIndex].Name;

            if (protectedEntriesColumns.Contains(colName))
            {
                MessageBox.Show($"Колонка '{colName}' является системной для таблицы entries — её нельзя удалить!",
                    "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить колонку '{colName}' из таблицы entries?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    DropIndexesOnColumn(con, "entries", colName);
                    string sql = $"ALTER TABLE [entries] DROP COLUMN [{colName}]";
                    using (OleDbCommand cmd = new OleDbCommand(sql, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                OleDbConnection.ReleaseObjectPool();
                LoadEntries();
                MessageBox.Show($"Колонка '{colName}' удалена из таблицы entries!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления колонки:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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

        // ===== СТАТИСТИКА, ГРАФИКИ И ЭКСПОРТ В EXCEL =====
        private class StatsSnapshot
        {
            public int TotalUsers { get; set; }
            public int TotalNotes { get; set; }
            public int Completed { get; set; }
            public int Overdue { get; set; }
            public int InProgress { get; set; }
            public List<KeyValuePair<string, int>> ByCategory { get; set; } = new List<KeyValuePair<string, int>>();
            public List<KeyValuePair<string, int>> ByPriority { get; set; } = new List<KeyValuePair<string, int>>();
        }

        private StatsSnapshot CollectStats()
        {
            StatsSnapshot s = new StatsSnapshot();
            using (OleDbConnection con = new OleDbConnection(connectionString))
            {
                con.Open();

                using (OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM users", con))
                    s.TotalUsers = Convert.ToInt32(cmd.ExecuteScalar());

                using (OleDbCommand cmd = new OleDbCommand("SELECT COUNT(*) FROM entries", con))
                    s.TotalNotes = Convert.ToInt32(cmd.ExecuteScalar());

                using (OleDbCommand cmd = new OleDbCommand(
                    "SELECT COUNT(*) FROM entries e INNER JOIN statuses st ON e.ID_status = st.ID WHERE st.status = 'Выполнено'", con))
                    s.Completed = Convert.ToInt32(cmd.ExecuteScalar());

                using (OleDbCommand cmd = new OleDbCommand(
                    "SELECT COUNT(*) FROM entries e LEFT JOIN statuses st ON e.ID_status = st.ID WHERE st.status = 'Просрочено' OR ((st.status IS NULL OR st.status <> 'Выполнено') AND e.date_end < ?)", con))
                {
                    cmd.Parameters.Add("@p1", OleDbType.Date).Value = DateTime.Now;
                    s.Overdue = Convert.ToInt32(cmd.ExecuteScalar());
                }

                s.InProgress = Math.Max(0, s.TotalNotes - s.Completed - s.Overdue);

                using (OleDbCommand cmd = new OleDbCommand(
                    @"SELECT c.name_categories, COUNT(e.ID_entries) AS cnt
                      FROM categories c
                      LEFT JOIN entries e ON c.ID = e.ID_categories
                      GROUP BY c.name_categories", con))
                using (OleDbDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string name = r[0]?.ToString() ?? "Без категории";
                        int cnt = r[1] != DBNull.Value ? Convert.ToInt32(r[1]) : 0;
                        s.ByCategory.Add(new KeyValuePair<string, int>(name, cnt));
                    }
                }

                using (OleDbCommand cmd = new OleDbCommand(
                    @"SELECT p.name_prio, COUNT(e.ID_entries) AS cnt
                      FROM priorites p
                      LEFT JOIN entries e ON p.ID = e.ID_priorites
                      GROUP BY p.name_prio", con))
                using (OleDbDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string name = r[0]?.ToString() ?? "Без приоритета";
                        int cnt = r[1] != DBNull.Value ? Convert.ToInt32(r[1]) : 0;
                        s.ByPriority.Add(new KeyValuePair<string, int>(name, cnt));
                    }
                }
            }
            return s;
        }

        private void LoadStats()
        {
            try
            {
                StatsSnapshot s = CollectStats();
                lblStatUsers.Text = "Всего пользователей: " + s.TotalUsers;
                lblStatNotes.Text = "Всего записей: " + s.TotalNotes;
                lblStatCompleted.Text = "Выполнено: " + s.Completed;
                lblStatOverdue.Text = "Просрочено: " + s.Overdue;

                if (chartStats != null && chartStats.Visible)
                    RenderChart(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки статистики: " + ex.Message, "Ошибка");
            }
        }

        private void RenderChart(StatsSnapshot s)
        {
            chartStats.Series.Clear();
            chartStats.ChartAreas.Clear();
            chartStats.Legends.Clear();
            chartStats.Titles.Clear();

            chartStats.BackColor = Color.White;

            // Левая область: столбчатая диаграмма по статусам
            ChartArea areaStatus = new ChartArea("StatusArea");
            areaStatus.Position = new ElementPosition(2, 14, 48, 82);
            areaStatus.AxisX.MajorGrid.Enabled = false;
            areaStatus.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            areaStatus.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            areaStatus.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            areaStatus.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartStats.ChartAreas.Add(areaStatus);

            Title titleStatus = new Title("По статусам", Docking.Top, new Font("Segoe UI", 10.5f, FontStyle.Bold), Color.FromArgb(31, 78, 120));
            titleStatus.DockedToChartArea = "StatusArea";
            titleStatus.IsDockedInsideChartArea = false;
            chartStats.Titles.Add(titleStatus);

            Series seriesStatus = new Series("Статусы");
            seriesStatus.ChartArea = "StatusArea";
            seriesStatus.ChartType = SeriesChartType.Column;
            seriesStatus.IsValueShownAsLabel = true;
            seriesStatus.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            seriesStatus["PointWidth"] = "0.55";

            int p1 = seriesStatus.Points.AddXY("Выполнено", s.Completed);
            seriesStatus.Points[p1].Color = Color.FromArgb(76, 175, 80);

            int p2 = seriesStatus.Points.AddXY("В процессе", s.InProgress);
            seriesStatus.Points[p2].Color = Color.FromArgb(33, 150, 243);

            int p3 = seriesStatus.Points.AddXY("Просрочено", s.Overdue);
            seriesStatus.Points[p3].Color = Color.FromArgb(244, 67, 54);

            chartStats.Series.Add(seriesStatus);

            // Правая область: круговая диаграмма по категориям
            ChartArea areaCat = new ChartArea("CategoryArea");
            areaCat.Position = new ElementPosition(52, 14, 46, 62);
            chartStats.ChartAreas.Add(areaCat);

            Title titleCat = new Title("По категориям", Docking.Top, new Font("Segoe UI", 10.5f, FontStyle.Bold), Color.FromArgb(31, 78, 120));
            titleCat.DockedToChartArea = "CategoryArea";
            titleCat.IsDockedInsideChartArea = false;
            chartStats.Titles.Add(titleCat);

            Legend legendCat = new Legend("CatLegend");
            legendCat.Docking = Docking.Bottom;
            legendCat.Alignment = StringAlignment.Center;
            legendCat.Position = new ElementPosition(52, 78, 46, 20);
            legendCat.Font = new Font("Segoe UI", 8.5f);
            chartStats.Legends.Add(legendCat);

            Series seriesCat = new Series("Категории");
            seriesCat.ChartArea = "CategoryArea";
            seriesCat.Legend = "CatLegend";
            seriesCat.ChartType = SeriesChartType.Doughnut;
            seriesCat["PieLabelStyle"] = "Outside";
            seriesCat.Label = "#PERCENT{P0}";
            seriesCat.LegendText = "#VALX (#VAL)";
            seriesCat.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            Color[] palette =
            {
                Color.FromArgb(63, 81, 181),
                Color.FromArgb(0, 150, 136),
                Color.FromArgb(255, 152, 0),
                Color.FromArgb(156, 39, 176),
                Color.FromArgb(121, 85, 72)
            };

            int colorIdx = 0;
            foreach (var item in s.ByCategory)
            {
                int idx = seriesCat.Points.AddXY(item.Key, item.Value);
                seriesCat.Points[idx].Color = palette[colorIdx % palette.Length];
                colorIdx++;
            }

            chartStats.Series.Add(seriesCat);
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            try
            {
                StatsSnapshot s = CollectStats();
                lblStatUsers.Text = "Всего пользователей: " + s.TotalUsers;
                lblStatNotes.Text = "Всего записей: " + s.TotalNotes;
                lblStatCompleted.Text = "Выполнено: " + s.Completed;
                lblStatOverdue.Text = "Просрочено: " + s.Overdue;

                chartStats.Visible = true;
                RenderChart(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка построения графика: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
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

                    // Простой заголовок
                    sheet.Cells[1, 1] = "Отчет по системе «Записная книжка»";
                    sheet.Cells[1, 1].Font.Bold = true;
                    sheet.Cells[1, 1].Font.Size = 13;
                    sheet.Cells[2, 1] = "Дата: " + DateTime.Now.ToString("dd.MM.yyyy");

                    // Таблица 1: общая статистика
                    sheet.Cells[4, 1] = "Показатель";
                    sheet.Cells[4, 2] = "Количество";
                    sheet.Range["A4:B4"].Font.Bold = true;
                    sheet.Range["A4:B4"].Interior.Color = ColorTranslator.ToOle(Color.LightGray);

                    sheet.Cells[5, 1] = "Всего пользователей";
                    sheet.Cells[5, 2] = s.TotalUsers;
                    sheet.Cells[6, 1] = "Всего записей";
                    sheet.Cells[6, 2] = s.TotalNotes;
                    sheet.Cells[7, 1] = "Выполнено";
                    sheet.Cells[7, 2] = s.Completed;
                    sheet.Cells[8, 1] = "В процессе";
                    sheet.Cells[8, 2] = s.InProgress;
                    sheet.Cells[9, 1] = "Просрочено";
                    sheet.Cells[9, 2] = s.Overdue;
                    sheet.Range["A4:B9"].Borders.LineStyle = 1;

                    // Таблица 2: записи по категориям
                    sheet.Cells[11, 1] = "Категория";
                    sheet.Cells[11, 2] = "Количество";
                    sheet.Range["A11:B11"].Font.Bold = true;
                    sheet.Range["A11:B11"].Interior.Color = ColorTranslator.ToOle(Color.LightGray);

                    int row = 12;
                    foreach (var item in s.ByCategory)
                    {
                        sheet.Cells[row, 1] = item.Key;
                        sheet.Cells[row, 2] = item.Value;
                        row++;
                    }
                    if (row > 12)
                        sheet.Range[$"A11:B{row - 1}"].Borders.LineStyle = 1;

                    sheet.Columns["A:B"].AutoFit();

                    // Диаграммы (такие же, как в форме: по статусам и по категориям)
                    dynamic charts = sheet.ChartObjects();

                    // 1. Столбчатая диаграмма по статусам
                    dynamic chartStatusObj = charts.Add(220, 40, 340, 210);
                    dynamic chartStatus = chartStatusObj.Chart;
                    chartStatus.ChartType = 51; // столбчатая (xlColumnClustered)
                    chartStatus.SetSourceData(sheet.Range["A7:B9"]);
                    chartStatus.HasTitle = true;
                    chartStatus.ChartTitle.Text = "По статусам";
                    chartStatus.HasLegend = false;

                    // 2. Кольцевая диаграмма по категориям
                    if (row > 12)
                    {
                        dynamic chartCatObj = charts.Add(220, 265, 340, 210);
                        dynamic chartCat = chartCatObj.Chart;
                        chartCat.ChartType = -4120; // кольцевая (xlDoughnut), как в форме
                        chartCat.SetSourceData(sheet.Range[$"A11:B{row - 1}"]);
                        chartCat.HasTitle = true;
                        chartCat.ChartTitle.Text = "По категориям";
                        chartCat.HasLegend = true;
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
