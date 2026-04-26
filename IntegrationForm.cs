using Npgsql;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class IntegrationForm : Form
    {
        private readonly int servicePrice = 70000;

        public IntegrationForm()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            integratbtnback.BorderRadius = 14;
            integratbtnorder.BorderRadius = 16;

            ConfigureGradientButton(integratbtnback);
            ConfigureGradientButton(integratbtnorder);

            MainPanel.ShadowDecoration.Enabled = true;
            MainPanel.ShadowDecoration.Depth = 18;
            MainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);

            InfoPanel.ShadowDecoration.Enabled = true;
            InfoPanel.ShadowDecoration.Depth = 10;



            dateTimePicker1.BorderRadius = 10;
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

        private void IntegrationForm_Load(object sender, EventArgs e)
        {
            integratpricelabel.Text = $"Цена: {servicePrice:N0}";
        }

        private void integratpricelabel_Click(object sender, EventArgs e)
        {
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void integratbtnorder_Click(object sender, EventArgs e)
        {
            if (!Session.IsAuthorized)
            {
                MessageBox.Show("Сначала выполните вход в систему.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO service
                                    (service_name, price, date_order, users_id)
                                    VALUES (@name, @price, @date, @user)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("name", "Интеграция с маркетплейсами");
                        cmd.Parameters.AddWithValue("price", servicePrice);
                        cmd.Parameters.AddWithValue("date", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("user", Session.UserId);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Заказ на интеграцию с маркетплейсами оформлен!",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (NpgsqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка БД",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void integratbtnback_Click(object sender, EventArgs e)
        {
            ServicesForm servicesForm = new ServicesForm();
            servicesForm.Show();
            this.Close();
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