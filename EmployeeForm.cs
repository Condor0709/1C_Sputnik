using Npgsql;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class EmployeeForm : Form
    {
        public EmployeeForm()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            salebtnback.BorderRadius = 14;
            employeebtn.BorderRadius = 16;

            ConfigureGradientButton(salebtnback);
            ConfigureGradientButton(employeebtn);

            MainPanel.ShadowDecoration.Enabled = true;
            MainPanel.ShadowDecoration.Depth = 18;
            MainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);
        }

        private void ConfigureGradientButton(Guna.UI2.WinForms.Guna2GradientButton button)
        {
            button.FillColor = Color.FromArgb(255, 140, 40);
            button.FillColor2 = Color.FromArgb(220, 53, 69);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            button.Animated = true;
            button.HoverState.FillColor = Color.FromArgb(255, 115, 20);
            button.HoverState.FillColor2 = Color.FromArgb(200, 35, 55);
            button.ShadowDecoration.Enabled = true;
            button.ShadowDecoration.Depth = 10;
        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
        }

        private void salebtnback_Click(object sender, EventArgs e)
        {
            Adminpanel adminpanel = new Adminpanel();
            adminpanel.Show();
            this.Close();
        }

        private void employeebtn_Click(object sender, EventArgs e)
        {
            string login = logtextBox.Text.Trim();
            string password = passtextBox.Text.Trim();
            string fio = fiotextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fio))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO employee
                                     (login, password, fio)
                                     VALUES (@login, @password, @fio)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("login", login);
                        cmd.Parameters.AddWithValue("password", password);
                        cmd.Parameters.AddWithValue("fio", fio);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Сотрудник успешно добавлен!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                logtextBox.Clear();
                passtextBox.Clear();
                fiotextBox.Clear();
                logtextBox.Focus();
            }
            catch (NpgsqlException sqlEx)
            {
                MessageBox.Show($"Ошибка базы данных: {sqlEx.Message}",
                    "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void TopPanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(Handle, 0x112, 0xf012, 0);
        }

        private void TopPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}