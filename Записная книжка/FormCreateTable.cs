using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace notesbook
{
    public class FormCreateTable : Form
    {
        private string connectionString;
        private TextBox txtTableName;
        private DataGridView dgvFields;
        private DataTable fieldsTable;
        private TextBox txtFieldName;
        private ComboBox cmbFieldType;
        private Button btnAddField;
        private Button btnRemoveField;
        private Button btnCreate;
        private Button btnCancel;
        private ComboBox cmbRelatedTable;

        public FormCreateTable(string connStr, string initialTableName = "")
        {
            connectionString = connStr;
            Text = "Создание новой таблицы";
            Size = new Size(720, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            InitControls();
            InitFieldsTable();
            LoadExistingTables();

            if (!string.IsNullOrWhiteSpace(initialTableName))
                txtTableName.Text = initialTableName.Trim();
        }

        private void InitControls()
        {
            Controls.Add(new Label { Text = "Имя новой таблицы:", Location = new Point(10, 10), AutoSize = true });
            txtTableName = new TextBox { Location = new Point(140, 7), Size = new Size(200, 20) };
            Controls.Add(txtTableName);

            Controls.Add(new Label { Text = "Имя поля:", Location = new Point(10, 40), AutoSize = true });
            txtFieldName = new TextBox { Location = new Point(80, 37), Size = new Size(150, 20) };
            Controls.Add(txtFieldName);

            Controls.Add(new Label { Text = "Тип:", Location = new Point(240, 40), AutoSize = true });
            cmbFieldType = new ComboBox
            {
                Location = new Point(280, 37),
                Size = new Size(130, 20),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFieldType.Items.AddRange(new object[]
            {
                "TEXT(50)", "TEXT(100)", "TEXT(255)",
                "INTEGER", "LONG", "DOUBLE",
                "DATETIME", "AUTOINCREMENT", "YESNO", "MEMO"
            });
            Controls.Add(cmbFieldType);

            btnAddField = new Button { Text = "Добавить поле", Location = new Point(420, 35), Size = new Size(130, 25) };
            btnAddField.Click += btnAddField_Click;
            Controls.Add(btnAddField);

            btnRemoveField = new Button { Text = "Удалить поле", Location = new Point(560, 35), Size = new Size(130, 25) };
            btnRemoveField.Click += btnRemoveField_Click;
            Controls.Add(btnRemoveField);

            dgvFields = new DataGridView
            {
                Location = new Point(10, 70),
                Size = new Size(680, 160),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            Controls.Add(dgvFields);

            Controls.Add(new Label { Text = "Связать с таблицей (подчинённая):", Location = new Point(10, 245), AutoSize = true });
            cmbRelatedTable = new ComboBox
            {
                Location = new Point(10, 268),
                Size = new Size(280, 24),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            Controls.Add(cmbRelatedTable);

            Label lblInfo = new Label
            {
                Text = "Новая таблица является ГЛАВНОЙ (сторона «1»), выбранная таблица — ПОДЧИНЁННОЙ (сторона «∞»).\n" +
                       "Отметьте одно поле галочкой 'Ключевое' — оно станет PRIMARY KEY новой таблицы.\n" +
                       "В выбранную подчинённую таблицу автоматически добавится столбец связи с тем же именем и типом.",
                Location = new Point(10, 305),
                AutoSize = true,
                ForeColor = Color.DarkBlue
            };
            Controls.Add(lblInfo);

            btnCreate = new Button { Text = "Создать таблицу", Location = new Point(450, 395), Size = new Size(120, 30) };
            btnCreate.Click += btnCreate_Click;
            Controls.Add(btnCreate);

            btnCancel = new Button { Text = "Отмена", Location = new Point(580, 395), Size = new Size(110, 30) };
            btnCancel.Click += (s, ev) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnCancel);
        }

        private void InitFieldsTable()
        {
            fieldsTable = new DataTable();
            fieldsTable.Columns.Add("Имя поля", typeof(string));
            fieldsTable.Columns.Add("Тип", typeof(string));
            fieldsTable.Columns.Add("Ключевое", typeof(bool));
            dgvFields.DataSource = fieldsTable;
        }

        private void LoadExistingTables()
        {
            cmbRelatedTable.Items.Clear();
            cmbRelatedTable.Items.Add("-- Нет связи --");

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    DataTable schema = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
                    if (schema != null)
                    {
                        foreach (DataRow row in schema.Rows)
                        {
                            string name = row["TABLE_NAME"].ToString();
                            if (!name.StartsWith("MSys", StringComparison.OrdinalIgnoreCase))
                                cmbRelatedTable.Items.Add(name);
                        }
                    }
                }
            }
            catch { }
            cmbRelatedTable.SelectedIndex = 0;
        }

        private void btnAddField_Click(object sender, EventArgs e)
        {
            string fieldName = txtFieldName.Text.Trim();
            string fieldType = cmbFieldType.Text;

            if (string.IsNullOrEmpty(fieldName))
            {
                MessageBox.Show("Введите имя поля!", "Внимание");
                return;
            }
            if (string.IsNullOrEmpty(fieldType))
            {
                MessageBox.Show("Выберите тип поля!", "Внимание");
                return;
            }

            foreach (DataRow row in fieldsTable.Rows)
            {
                if (row["Имя поля"].ToString().Equals(fieldName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"Поле '{fieldName}' уже добавлено!", "Внимание");
                    return;
                }
            }

            fieldsTable.Rows.Add(fieldName, fieldType, fieldsTable.Rows.Count == 0);
            txtFieldName.Clear();
        }

        private void btnRemoveField_Click(object sender, EventArgs e)
        {
            if (dgvFields.CurrentRow != null && dgvFields.CurrentRow.Index >= 0)
            {
                fieldsTable.Rows.RemoveAt(dgvFields.CurrentRow.Index);
            }
        }

        private string GetCompatibleFkSqlType(string pkFieldType)
        {
            if (pkFieldType.Equals("AUTOINCREMENT", StringComparison.OrdinalIgnoreCase))
                return "LONG";
            return pkFieldType;
        }

        private bool ColumnExists(OleDbConnection con, string tableName, string columnName)
        {
            DataTable cols = con.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, new object[] { null, null, tableName, null });
            if (cols == null) return false;
            foreach (DataRow r in cols.Rows)
            {
                if (r["COLUMN_NAME"].ToString().Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            dgvFields.CommitEdit(DataGridViewDataErrorContexts.Commit);
            dgvFields.EndEdit();
            BindingContext[fieldsTable].EndCurrentEdit();

            string tableName = txtTableName.Text.Trim();
            if (string.IsNullOrEmpty(tableName))
            {
                MessageBox.Show("Введите имя таблицы!", "Внимание");
                return;
            }
            if (fieldsTable.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы одно поле!", "Внимание");
                return;
            }

            List<string> keyFields = new List<string>();
            Dictionary<string, string> fieldTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in fieldsTable.Rows)
            {
                string name = row["Имя поля"].ToString();
                string type = row["Тип"].ToString();
                fieldTypes[name] = type;

                if (row["Ключевое"] != DBNull.Value && Convert.ToBoolean(row["Ключевое"]))
                    keyFields.Add(name);
            }

            if (keyFields.Count != 1)
            {
                MessageBox.Show("Отметьте ровно одно поле галочкой 'Ключевое' (PRIMARY KEY)!", "Внимание");
                return;
            }

            string pkFieldName = keyFields[0];
            string pkFieldType = fieldTypes[pkFieldName];

            if (pkFieldType.Equals("MEMO", StringComparison.OrdinalIgnoreCase) ||
                pkFieldType.Equals("YESNO", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"Тип '{pkFieldType}' нельзя использовать в качестве PRIMARY KEY!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool hasRelation = cmbRelatedTable.SelectedIndex > 0;
            string childTable = hasRelation ? cmbRelatedTable.Text.Trim() : "";
            string childFkField = pkFieldName;

            bool tableCreated = false;
            bool columnAdded = false;

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    // 1. SQL: Создаём новую (ГЛАВНУЮ) таблицу с PRIMARY KEY
                    List<string> fields = new List<string>();
                    foreach (DataRow row in fieldsTable.Rows)
                    {
                        string name = row["Имя поля"].ToString();
                        string type = row["Тип"].ToString();
                        bool isKey = row["Ключевое"] != DBNull.Value && Convert.ToBoolean(row["Ключевое"]);

                        if (isKey)
                            fields.Add($"[{name}] {type} PRIMARY KEY");
                        else
                            fields.Add($"[{name}] {type}");
                    }

                    string createSql = $"CREATE TABLE [{tableName}] ({string.Join(", ", fields)})";
                    using (OleDbCommand cmd = new OleDbCommand(createSql, con))
                    {
                        cmd.ExecuteNonQuery();
                        tableCreated = true;
                    }

                    // 2. SQL: Если выбрана подчинённая таблица — добавляем столбец с именем и типом PK новой таблицы и создаём связь 1 -> ∞
                    if (hasRelation)
                    {
                        // Если столбец с таким же именем уже существует в подчинённой таблице (например, "ID"), избегаем конфликта
                        if (ColumnExists(con, childTable, childFkField))
                            childFkField = $"{pkFieldName}_{tableName}";

                        string fkSqlType = GetCompatibleFkSqlType(pkFieldType);

                        string addColSql = $"ALTER TABLE [{childTable}] ADD COLUMN [{childFkField}] {fkSqlType}";
                        using (OleDbCommand cmd = new OleDbCommand(addColSql, con))
                        {
                            cmd.ExecuteNonQuery();
                            columnAdded = true;
                        }

                        string fkName = $"FK_{childTable}_{tableName}";
                        string fkSql = $"ALTER TABLE [{childTable}] ADD CONSTRAINT [{fkName}] " +
                                       $"FOREIGN KEY ([{childFkField}]) REFERENCES [{tableName}]([{pkFieldName}])";

                        using (OleDbCommand cmd = new OleDbCommand(fkSql, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                OleDbConnection.ReleaseObjectPool();
                MessageBox.Show($"Таблица '{tableName}' успешно создана в базе данных!", "Успех");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // Откат при ошибке
                try
                {
                    using (OleDbConnection con = new OleDbConnection(connectionString))
                    {
                        con.Open();
                        if (columnAdded)
                        {
                            using (OleDbCommand cmd = new OleDbCommand($"ALTER TABLE [{childTable}] DROP COLUMN [{childFkField}]", con))
                                cmd.ExecuteNonQuery();
                        }
                        if (tableCreated)
                        {
                            using (OleDbCommand cmd = new OleDbCommand($"DROP TABLE [{tableName}]", con))
                                cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch { }

                MessageBox.Show("Ошибка создания таблицы:\n\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
