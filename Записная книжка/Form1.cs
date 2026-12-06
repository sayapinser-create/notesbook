using System;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace notesbook
{
    public partial class Form1 : Form
    {
        string dbPath = @"C:\Users\sayap\.gemini\antigravity\scratch\notesbook\NewNotesBook.accdb";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = textLogin.Text.Trim();
            string password = textPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = $@"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={dbPath};";

            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT ID, hash_passw, role FROM users WHERE login = ?";

                    using (OleDbCommand cmd = new OleDbCommand(query, connection))
                    {
                        cmd.Parameters.Add("@p1", OleDbType.VarWChar).Value = login;

                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbHash = reader["hash_passw"].ToString();
                                string dbRole = reader["role"].ToString().Trim();
                                int userId = Convert.ToInt32(reader["ID"]);

                                string inputHash = ComputeSha256Hash(password);

                                if (string.Equals(inputHash, dbHash, StringComparison.OrdinalIgnoreCase))
                                {
                                    MessageBox.Show("Вы успешно вошли!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    this.Hide();

                                    if (dbRole.Equals("admin", StringComparison.OrdinalIgnoreCase) ||
                                        dbRole.Equals("администратор", StringComparison.OrdinalIgnoreCase))
                                    {
                                        Form4 adminForm = new Form4();
                                        adminForm.ShowDialog();
                                    }
                                    else
                                    {
                                        Form3 userForm = new Form3(userId);
                                        userForm.ShowDialog();
                                    }

                                    this.Show();
                                    textLogin.Clear();
                                    textPassword.Clear();
                                }
                                else
                                {
                                    MessageBox.Show("Неверный пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Пользователь не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка базы данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGoToRegister_Click(object sender, EventArgs e)
        {
            Form2 registerForm = new Form2();
            registerForm.ShowDialog();
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
