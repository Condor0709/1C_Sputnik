    using Npgsql;
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using static System.Collections.Specialized.BitVector32;

    namespace _1С_Спутник
    {
        public partial class AutomatizationForm : Form
        {
            private readonly int servicePrice = 90000;

            public AutomatizationForm()
            {
                InitializeComponent();
                ApplyStyle();
            }

            private void ApplyStyle()
            {
                optimizbtnback.BorderRadius = 14;
                optimizbtnorder.BorderRadius = 16;

                ConfigureGradientButton(optimizbtnback);
                ConfigureGradientButton(optimizbtnorder);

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

            private void OptimizationForm_Load(object sender, EventArgs e)
            {
                optimizpricelabel.Text = $"Цена: {servicePrice:N0}";
            }

            private void optimizpricelabel_Click(object sender, EventArgs e)
            {
            }

            private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
            {
            }

            private void Optimizlabel_Click(object sender, EventArgs e)
            {
            }

            private void optimizbtnorder_Click(object sender, EventArgs e)
            {
                try
                {
                    using (var conn = Database.GetConnection())
                    {
                        conn.Open();

                        string query = @"INSERT INTO Service
                                        (service_name, price, date_order, users_id)
                                        VALUES (@name, @price, @date, @user)";

                        using (var cmd = new NpgsqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("name", "Оптимизация бизнес-процессов");
                            cmd.Parameters.AddWithValue("price", servicePrice);
                            cmd.Parameters.AddWithValue("date", dateTimePicker1.Value);
                            cmd.Parameters.AddWithValue("user", Session.UserId);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Заказ на оптимизацию бизнес-процессов оформлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void optimizbtnback_Click(object sender, EventArgs e)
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