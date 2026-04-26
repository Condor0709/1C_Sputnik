using Npgsql;
using System;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class EmployeeCabinetForm : Form
    {
        public EmployeeCabinetForm()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            btnBack.BorderRadius = 14;
            btnRefresh.BorderRadius = 14;
            btnChangeStatus.BorderRadius = 14;

            StyleButton(btnBack);
            StyleButton(btnRefresh);
            StyleButton(btnChangeStatus);

            MainPanel.ShadowDecoration.Enabled = true;
            MainPanel.ShadowDecoration.Depth = 18;
            MainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);

            GridPanel.ShadowDecoration.Enabled = true;
            GridPanel.ShadowDecoration.Depth = 10;
        }

        private void StyleButton(Guna.UI2.WinForms.Guna2GradientButton button)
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

        private async void EmployeeCabinetForm_Load(object sender, EventArgs e)
        {
            lblEmployeeName.Text = $"Сотрудник: {Session.EmployeeFio}";
            await LoadOrdersAsync();
        }

        private async System.Threading.Tasks.Task LoadOrdersAsync()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"
                        SELECT 
                            s.service_id AS ""ID"",
                            s.service_name AS ""Услуга"",
                            s.price AS ""Цена"",
                            s.date_order AS ""Дата заказа"",
                            s.status AS ""Статус"",
                            u.name AS ""Имя клиента"",
                            u.surname AS ""Фамилия клиента"",
                            u.company AS ""Компания"",
                            u.inn AS ""ИНН""
                        FROM service s
                        LEFT JOIN users u ON s.users_id = u.users_id
                        WHERE s.employee_id = @employeeId
                        ORDER BY s.service_id DESC";

                    using (var adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("employeeId", Session.EmployeeId);

                        DataTable dt = new DataTable();
                        await System.Threading.Tasks.Task.Run(() => adapter.Fill(dt));

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dt;
                    }
                }

                ConfigureGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 220, 200);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadOrdersAsync();
        }

        private async void btnChangeStatus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int serviceId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);

            using (Form form = new Form())
            {
                form.Text = "Изменение статуса";
                form.Size = new Size(320, 180);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                Label lbl = new Label();
                lbl.Text = "Выберите новый статус:";
                lbl.Location = new Point(20, 20);
                lbl.AutoSize = true;

                ComboBox combo = new ComboBox();
                combo.Location = new Point(20, 55);
                combo.Size = new Size(250, 25);
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
                combo.Items.Add("Назначена");
                combo.Items.Add("В работе");
                combo.Items.Add("Выполнена");
                combo.Items.Add("Отменена");
                combo.SelectedIndex = 0;

                Button btnOk = new Button();
                btnOk.Text = "Сохранить";
                btnOk.Location = new Point(110, 95);
                btnOk.Size = new Size(100, 30);
                btnOk.DialogResult = DialogResult.OK;

                form.Controls.Add(lbl);
                form.Controls.Add(combo);
                form.Controls.Add(btnOk);
                form.AcceptButton = btnOk;

                if (form.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var conn = Database.GetConnection())
                        {
                            await conn.OpenAsync();

                            string query = @"UPDATE service
                                             SET status = @status
                                             WHERE service_id = @serviceId
                                               AND employee_id = @employeeId";

                            using (var cmd = new NpgsqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("status", combo.Text);
                                cmd.Parameters.AddWithValue("serviceId", serviceId);
                                cmd.Parameters.AddWithValue("employeeId", Session.EmployeeId);

                                await cmd.ExecuteNonQueryAsync();
                            }
                        }

                        MessageBox.Show("Статус успешно изменён!", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        await LoadOrdersAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка изменения статуса: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Session.Clear();
            AuthForm authForm = new AuthForm();
            authForm.Show();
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
    }
}