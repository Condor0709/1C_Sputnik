using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class AssignEmployeeForm : Form
    {
        private readonly int _serviceId;

        public AssignEmployeeForm(int serviceId)
        {
            InitializeComponent();
            _serviceId = serviceId;
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            btnBack.BorderRadius = 14;
            btnAssign.BorderRadius = 16;

            ConfigureGradientButton(btnBack);
            ConfigureGradientButton(btnAssign);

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

        private void AssignEmployeeForm_Load(object sender, EventArgs e)
        {
            serviceIdTextBox.Text = _serviceId.ToString();
            LoadEmployees();
            LoadStatuses();
            LoadServiceInfo();
        }

        private void LoadStatuses()
        {
            statusComboBox.Items.Clear();
            statusComboBox.Items.Add("Новая");
            statusComboBox.Items.Add("Назначена");
            statusComboBox.Items.Add("В работе");
            statusComboBox.Items.Add("Выполнена");
            statusComboBox.Items.Add("Отменена");
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LoadEmployees()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT employee_id, fio
                                     FROM employee
                                     ORDER BY fio";

                    using (var adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        employeeComboBox.DataSource = dt;
                        employeeComboBox.DisplayMember = "fio";
                        employeeComboBox.ValueMember = "employee_id";
                        employeeComboBox.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadServiceInfo()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT service_name, status, employee_id
                                     FROM service
                                     WHERE service_id = @serviceId";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("serviceId", _serviceId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                serviceNameTextBox.Text = reader["service_name"].ToString();

                                string currentStatus = reader["status"] == DBNull.Value
                                    ? "Новая"
                                    : reader["status"].ToString();

                                statusComboBox.SelectedItem = currentStatus;

                                if (!reader.IsDBNull(reader.GetOrdinal("employee_id")))
                                {
                                    employeeComboBox.SelectedValue = Convert.ToInt32(reader["employee_id"]);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Услуга не найдена.", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                this.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки услуги: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            if (employeeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите сотрудника.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (statusComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите статус.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int employeeId = Convert.ToInt32(employeeComboBox.SelectedValue);
                string selectedStatus = statusComboBox.Text;

                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE service
                                     SET employee_id = @employeeId,
                                         status = @status
                                     WHERE service_id = @serviceId";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("employeeId", employeeId);
                        cmd.Parameters.AddWithValue("status", selectedStatus);
                        cmd.Parameters.AddWithValue("serviceId", _serviceId);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Статус и сотрудник успешно сохранены!", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            Adminpanel adminpanel = new Adminpanel();
                            adminpanel.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось сохранить изменения.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Adminpanel adminpanel = new Adminpanel();
            adminpanel.Show();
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