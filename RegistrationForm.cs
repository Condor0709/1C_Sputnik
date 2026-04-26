using Npgsql;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            NametextBox.BorderRadius = 10;
            SurnametextBox.BorderRadius = 10;
            PasswordtextBox.BorderRadius = 10;
            INNtextBox.BorderRadius = 10;
            CompanytextBox.BorderRadius = 10;
            GendercomboBox.BorderRadius = 10;

            Registerbutton.BorderRadius = 14;
            Registerbutton.FillColor = Color.FromArgb(255, 140, 40);
            Registerbutton.FillColor2 = Color.FromArgb(220, 53, 69);
            Registerbutton.ForeColor = Color.White;
            Registerbutton.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            Registerbutton.Animated = true;
            Registerbutton.HoverState.FillColor = Color.FromArgb(255, 115, 20);
            Registerbutton.HoverState.FillColor2 = Color.FromArgb(200, 35, 55);
            Registerbutton.ShadowDecoration.Enabled = true;
            Registerbutton.ShadowDecoration.Depth = 10;

            MainPanel.ShadowDecoration.Enabled = true;
            MainPanel.ShadowDecoration.Depth = 18;
            MainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            GendercomboBox.Items.Clear();
            GendercomboBox.Items.Add("Не указывать");
            GendercomboBox.Items.Add("Мужской");
            GendercomboBox.Items.Add("Женский");

            GendercomboBox.SelectedIndex = 0;
            GendercomboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            PasswordtextBox.UseSystemPasswordChar = true;
        }

        private void Registerbutton_Click(object sender, EventArgs e)
        {
            string name = NametextBox.Text.Trim();
            string surname = SurnametextBox.Text.Trim();
            string password = PasswordtextBox.Text.Trim();
            string inn = INNtextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(surname) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(inn))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO Users
                            (Name, Surname, Password, Gender, INN, Company)
                            VALUES (@name, @surname, @password, @gender, @inn, @company)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("name", name);
                        cmd.Parameters.AddWithValue("surname", surname);
                        cmd.Parameters.AddWithValue("password", password);
                        cmd.Parameters.AddWithValue("gender", GendercomboBox.Text);
                        cmd.Parameters.AddWithValue("inn", inn);
                        cmd.Parameters.AddWithValue("company", CompanytextBox.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AuthForm authForm = new AuthForm();
                authForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            AuthForm authForm = new AuthForm();
            authForm.Show();
            this.Close();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            PasswordtextBox.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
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

        private void GendercomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TopPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}