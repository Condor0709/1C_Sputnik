using Npgsql;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            nametextBox1.BorderRadius = 10;
            passwordtextBox2.BorderRadius = 10;

            Authbutton.BorderRadius = 14;
            authbuttonback.BorderRadius = 14;

            Authbutton.FillColor = Color.FromArgb(255, 140, 40);
            Authbutton.FillColor2 = Color.FromArgb(220, 53, 69);
            Authbutton.ForeColor = Color.White;
            Authbutton.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            Authbutton.Animated = true;
            Authbutton.HoverState.FillColor = Color.FromArgb(255, 115, 20);
            Authbutton.HoverState.FillColor2 = Color.FromArgb(200, 35, 55);
            Authbutton.ShadowDecoration.Enabled = true;
            Authbutton.ShadowDecoration.Depth = 10;

            authbuttonback.FillColor = Color.FromArgb(255, 140, 40);
            authbuttonback.FillColor2 = Color.FromArgb(220, 53, 69);
            authbuttonback.ForeColor = Color.White;
            authbuttonback.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            authbuttonback.Animated = true;
            authbuttonback.HoverState.FillColor = Color.FromArgb(255, 115, 20);
            authbuttonback.HoverState.FillColor2 = Color.FromArgb(200, 35, 55);
            authbuttonback.ShadowDecoration.Enabled = true;
            authbuttonback.ShadowDecoration.Depth = 10;

            MainPanel.ShadowDecoration.Enabled = true;
            MainPanel.ShadowDecoration.Depth = 18;
            MainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);
        }

        private void AuthForm_Load(object sender, EventArgs e)
        {
            nametextBox1.Focus();
            passwordtextBox2.UseSystemPasswordChar = true;
        }

        private void Authbutton_Click(object sender, EventArgs e)
        {
            string inputName = nametextBox1.Text.Trim();
            string inputPassword = passwordtextBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(inputName) || string.IsNullOrWhiteSpace(inputPassword))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Session.Clear();

            // Вход администратора
            if (inputName == "111" && inputPassword == "111")
            {
                Session.Role = "Admin";
                Session.Name = "Администратор";
                Session.Company = "СтавАналит";

                MessageBox.Show("Вход выполнен как администратор!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Adminpanel adminPanel = new Adminpanel();
                adminPanel.Show();
                this.Hide();
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    // 1. Проверка обычного пользователя
                    string userQuery = @"SELECT users_id, name, surname, company, gender, inn 
                                         FROM users 
                                         WHERE name ILIKE @name AND password = @password";

                    using (var cmd = new NpgsqlCommand(userQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("name", inputName);
                        cmd.Parameters.AddWithValue("password", inputPassword);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session.Role = "User";
                                Session.UserId = reader.GetInt32(0);
                                Session.Name = reader.GetString(1);
                                Session.Surname = reader.GetString(2);
                                Session.Company = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                Session.Gender = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                Session.INN = reader.IsDBNull(5) ? "" : reader.GetString(5);

                                MessageBox.Show("Вход выполнен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                NavigationMenu navigationMenu = new NavigationMenu();
                                navigationMenu.Show();
                                this.Hide();
                                return;
                            }
                        }
                    }

                    // 2. Проверка сотрудника
                    string employeeQuery = @"SELECT employee_id, fio
                                             FROM employee
                                             WHERE login = @login AND password = @password";

                    using (var cmd = new NpgsqlCommand(employeeQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("login", inputName);
                        cmd.Parameters.AddWithValue("password", inputPassword);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Session.Role = "Employee";
                                Session.EmployeeId = reader.GetInt32(0);
                                Session.EmployeeFio = reader.GetString(1);
                                Session.Name = reader.GetString(1);

                                MessageBox.Show("Вход выполнен как сотрудник!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                EmployeeCabinetForm employeeCabinet = new EmployeeCabinetForm();
                                employeeCabinet.Show();
                                this.Hide();
                                return;
                            }
                        }
                    }

                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void authbuttonback_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.Show();
            this.Close();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordtextBox2.UseSystemPasswordChar = !ShowPasswordCheckBox.Checked;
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