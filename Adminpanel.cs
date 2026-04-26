using ClosedXML.Excel;
using Guna.UI2.WinForms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace _1С_Спутник
{
    public partial class Adminpanel : Form
    {
        private readonly string reviewsFilePath =
            Path.Combine(Application.StartupPath, "reviews.xml");

        public Adminpanel()
        {
            InitializeComponent();
            ConfigureAllDataGridViews();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            StyleButton(btnBack);
            StyleButton(btnAdd);
            StyleButton(btnDelete);
            StyleButton(btnSearch);
            StyleButton(btnExport);
            StyleButton(btnAssignEmployee);
            StyleButton(btnLoadReviews);
            StyleButton(btnDeleteReview);

            MainPanel.ShadowDecoration.Enabled = true;
            MainPanel.ShadowDecoration.Depth = 18;
            MainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);

            UsersPanel.ShadowDecoration.Enabled = true;
            UsersPanel.ShadowDecoration.Depth = 10;

            EmployeePanel.ShadowDecoration.Enabled = true;
            EmployeePanel.ShadowDecoration.Depth = 10;

            ServicePanel.ShadowDecoration.Enabled = true;
            ServicePanel.ShadowDecoration.Depth = 10;

            ReviewsPanel.ShadowDecoration.Enabled = true;
            ReviewsPanel.ShadowDecoration.Depth = 10;
        }

        private void StyleButton(Guna2GradientButton button)
        {
            if (button == null) return;

            button.BorderRadius = 12;
            button.FillColor = Color.FromArgb(255, 140, 40);
            button.FillColor2 = Color.FromArgb(220, 53, 69);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.Animated = true;

            button.HoverState.FillColor = Color.FromArgb(255, 120, 30);
            button.HoverState.FillColor2 = Color.FromArgb(200, 40, 60);

            button.ShadowDecoration.Enabled = true;
            button.ShadowDecoration.Depth = 10;
        }

        private async void Adminpanel_Load(object sender, EventArgs e)
        {
            await LoadAllTablesAsync();
            LoadReviewsTable();
        }

        private async Task LoadAllTablesAsync()
        {
            Cursor = Cursors.WaitCursor;

            try
            {
                await Task.WhenAll(
                    LoadUsersTableAsync(),
                    LoadEmployeeTableAsync(),
                    LoadServiceTableAsync()
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private async Task LoadUsersTableAsync()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"SELECT * FROM users ORDER BY users_id DESC";

                    using (var adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dataTable = new DataTable();
                        await Task.Run(() => adapter.Fill(dataTable));

                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = dataTable;
                    }
                }

                FormatUsersColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки Users: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadEmployeeTableAsync()
{
            try
            {
                using (var conn = Database.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"SELECT * FROM employee ORDER BY employee_id DESC";

                    using (var adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dataTable = new DataTable();
                        await Task.Run(() => adapter.Fill(dataTable));

                        dataGridView2.DataSource = null;
                        dataGridView2.DataSource = dataTable;
                    }
                }

                if (dataGridView2.Columns.Count > 0)
                {
                    dataGridView2.Columns[0].HeaderText = "ID";
                    dataGridView2.Columns[0].Width = 60;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки Employee: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadServiceTableAsync()
        {
            try
            {
                using (var conn = Database.GetConnection())
                {
                    await conn.OpenAsync();

                    string query = @"SELECT * FROM service ORDER BY service_id DESC";

                    using (var adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dataTable = new DataTable();
                        await Task.Run(() => adapter.Fill(dataTable));

                        dataGridView3.DataSource = null;
                        dataGridView3.DataSource = dataTable;
                    }
                }

                if (dataGridView3.Columns.Count > 0)
                {
                    dataGridView3.Columns[0].HeaderText = "ID";
                    dataGridView3.Columns[0].Width = 60;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки Service: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadReviewsTable()
        {
            try
            {
                List<ReviewItem> reviews = LoadReviews();

                DataTable dt = new DataTable();
                dt.Columns.Add("ID");
                dt.Columns.Add("ID пользователя");
                dt.Columns.Add("Автор");
                dt.Columns.Add("Компания");
                dt.Columns.Add("Оценка");
                dt.Columns.Add("Текст");
                dt.Columns.Add("Дата");

                for (int i = 0; i < reviews.Count; i++)
                {
                    dt.Rows.Add(
                        i,
                        reviews[i].AuthorUserId,
                        reviews[i].AuthorName,
                        string.IsNullOrWhiteSpace(reviews[i].Company) ? "Не указана" : reviews[i].Company,
                        reviews[i].Rating,
                        reviews[i].Text,
                        reviews[i].CreatedAt.ToString("dd.MM.yyyy HH:mm")
                    );
                }

                dataGridView4.DataSource = null;
                dataGridView4.DataSource = dt;

                if (dataGridView4.Columns.Count > 0)
                {
                    dataGridView4.Columns["ID"].Width = 50;
                    dataGridView4.Columns["ID пользователя"].Width = 110;
                    dataGridView4.Columns["Оценка"].Width = 70;
                    dataGridView4.Columns["Дата"].Width = 130;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отзывов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private List<ReviewItem> LoadReviews()
        {
            try
            {
                if (!File.Exists(reviewsFilePath))
                 return new List<ReviewItem>();
                XmlSerializer serializer = new XmlSerializer(typeof(List<ReviewItem>));
                using (FileStream fs = new FileStream(reviewsFilePath, FileMode.Open))
                {
                    return (List<ReviewItem>)serializer.Deserialize(fs);
                }
            }
            catch
            {
                return new List<ReviewItem>();
            }
        }

        private void SaveReviews(List<ReviewItem> reviews)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<ReviewItem>));
            using (FileStream fs = new FileStream(reviewsFilePath, FileMode.Create))
            {
                serializer.Serialize(fs, reviews);
            }
        }

        private void ConfigureAllDataGridViews()
        {
            ConfigureDataGridView(dataGridView1);
            ConfigureDataGridView(dataGridView2);
            ConfigureDataGridView(dataGridView3);
            ConfigureDataGridView(dataGridView4);
        }

        private void ConfigureDataGridView(DataGridView dgv)
        {
            if (dgv == null) return;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 220, 200);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        }

        private void FormatUsersColumns()
        {
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "ID";
                dataGridView1.Columns[0].Width = 50;
            }

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col.Name.ToLower().Contains("inn"))
                {
                    col.DefaultCellStyle.Format = "000000000000";
                }
            }
        }

        private string GetActiveTableName()
        {
            if (dataGridView1.Focused || dataGridView1.ContainsFocus) return "users";
            if (dataGridView2.Focused || dataGridView2.ContainsFocus) return "employee";
            if (dataGridView3.Focused || dataGridView3.ContainsFocus) return "service";

            if (dataGridView1.SelectedRows.Count > 0) return "users";
            if (dataGridView2.SelectedRows.Count > 0) return "employee";
            if (dataGridView3.SelectedRows.Count > 0) return "service";

            return "users";
        }

        private DataGridView GetActiveDataGridView()
        {
            if (dataGridView1.Focused || dataGridView1.ContainsFocus) return dataGridView1;
            if (dataGridView2.Focused || dataGridView2.ContainsFocus) return dataGridView2;
            if (dataGridView3.Focused || dataGridView3.ContainsFocus) return dataGridView3;

            if (dataGridView1.SelectedRows.Count > 0) return dataGridView1;
            if (dataGridView2.SelectedRows.Count > 0) return dataGridView2;
            if (dataGridView3.SelectedRows.Count > 0) return dataGridView3;

            return dataGridView1;
        }

        private string GetIdColumnName(string tableName)
        {
            switch (tableName.ToLower())
            {
                case "users":
                    return "users_id";
                case "employee":
                    return "employee_id";
                case "service":
                    return "service_id";
                default:
                    return "id";
            }
        }
    private void btnBack_Click(object sender, EventArgs e)
        {
            AuthForm authForm = new AuthForm();
            authForm.Show();
            Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EmployeeForm employeeForm = new EmployeeForm();
            employeeForm.Show();
            Close();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            DataGridView dgv = GetActiveDataGridView();

            if (dgv == null || dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите удалить запись?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dgv.SelectedRows[0].Cells[0].Value);
                string tableName = GetActiveTableName();
                string idColumn = GetIdColumnName(tableName);

                using (var conn = Database.GetConnection())
                {
                    await conn.OpenAsync();
                    string query = $"DELETE FROM {tableName} WHERE {idColumn} = @id";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("id", id);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                MessageBox.Show("Запись удалена", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadAllTablesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (var form = new Form())
            {
                form.Text = "Поиск";
                form.Size = new Size(300, 150);
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;
                form.StartPosition = FormStartPosition.CenterParent;

                var label = new Label
                {
                    Text = "Введите текст для поиска:",
                    Location = new Point(10, 10),
                    AutoSize = true
                };

                var textBox = new TextBox
                {
                    Location = new Point(10, 40),
                    Size = new Size(260, 22),
                    Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                };

                var btnOK = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new Point(90, 70),
                    Size = new Size(75, 30)
                };

                var btnCancel = new Button
                {
                    Text = "Отмена",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(175, 70),
                    Size = new Size(75, 30)
                };

                form.Controls.Add(label);
                form.Controls.Add(textBox);
                form.Controls.Add(btnOK);
                form.Controls.Add(btnCancel);
                form.AcceptButton = btnOK;
                form.CancelButton = btnCancel;

                if (form.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(textBox.Text))
                {
                    string searchText = textBox.Text.Trim().ToLower();
                    DataGridView dgv = GetActiveDataGridView();
                    if (dgv == null) return;

                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.Value != null &&
                                cell.Value.ToString().ToLower().Contains(searchText))
                            {
                                dgv.ClearSelection();
                                row.Selected = true;
                                dgv.CurrentCell = row.Cells[0];

                                if (row.Index >= 0)
                                    dgv.FirstDisplayedScrollingRowIndex = row.Index;

                                return;
                            }
                        }
                    }

                    MessageBox.Show("Ничего не найдено", "Поиск",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel файл (*.xlsx)|*.xlsx",
                Title = "Сохранить отчёт",
                FileName = $"Отчет_Ставаналит_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            s.service_id AS ""ID услуги"",
                            s.service_name AS ""Услуга"",
                            s.price AS ""Цена"",
                            s.date_order AS ""Дата заказа"",
                            s.status AS ""Статус"",
                            u.users_id AS ""ID пользователя"",
                            u.name AS ""Имя"",
                            u.surname AS ""Фамилия"",
                            u.company AS ""Компания"",
                            u.inn AS ""ИНН"",
                            e.employee_id AS ""ID сотрудника"",
                            e.fio AS ""ФИО сотрудника""
                        FROM service s
                        LEFT JOIN users u ON s.users_id = u.users_id
                        LEFT JOIN employee e ON s.employee_id = e.employee_id
                        ORDER BY s.service_id DESC;";

                    using (var adapter = new NpgsqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("Отчёт");

                            ws.Range("A1:L1").Merge();
                            ws.Cell("A1").Value = "Отчёт по заявкам и услугам ООО \"Ставаналит\"";
                            ws.Cell("A1").Style.Font.Bold = true;
                            ws.Cell("A1").Style.Font.FontSize = 18;
                            ws.Cell("A1").Style.Font.FontColor = XLColor.White;
                            ws.Cell("A1").Style.Fill.BackgroundColor = XLColor.FromHtml("#DC3545");
                            ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            ws.Row(1).Height = 28;

                            ws.Range("A2:L2").Merge();
                            ws.Cell("A2").Value = $"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}";
                            ws.Cell("A2").Style.Font.Italic = true;
                            ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            ws.Cell("A2").Style.Font.FontColor = XLColor.DarkGray;
                            int headerRow = 4;
                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                ws.Cell(headerRow, i + 1).Value = dt.Columns[i].ColumnName;
                            }

                            var headerRange = ws.Range(headerRow, 1, headerRow, dt.Columns.Count);
                            headerRange.Style.Font.Bold = true;
                            headerRange.Style.Font.FontColor = XLColor.White;
                            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#F5683F");
                            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            headerRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                            int dataStartRow = 5;
                            for (int r = 0; r < dt.Rows.Count; r++)
                            {
                                for (int c = 0; c < dt.Columns.Count; c++)
                                {
                                    var value = dt.Rows[r][c];
                                    ws.Cell(dataStartRow + r, c + 1).Value = value == DBNull.Value ? "" : value.ToString();
                                }
                            }

                            var dataRange = ws.Range(dataStartRow, 1, dataStartRow + dt.Rows.Count - 1, dt.Columns.Count);
                            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                            dataRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                            int priceColumn = 3;
                            ws.Column(priceColumn).Style.NumberFormat.Format = "#,##0 \"₽\"";

                            headerRange.SetAutoFilter();
                            ws.SheetView.FreezeRows(4);
                            ws.Columns().AdjustToContents();

                            workbook.SaveAs(saveFileDialog.FileName);
                        }
                    }
                }

                MessageBox.Show("Excel-отчёт успешно сформирован!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании отчёта: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAssignEmployee_Click(object sender, EventArgs e)
        {
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите услугу из таблицы service.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int serviceId = Convert.ToInt32(dataGridView3.SelectedRows[0].Cells[0].Value);

            AssignEmployeeForm form = new AssignEmployeeForm(serviceId);
            form.Show();
            Close();
        }

        private void btnLoadReviews_Click(object sender, EventArgs e)
        {
            LoadReviewsTable();
        }

        private void btnDeleteReview_Click(object sender, EventArgs e)
        {
            if (dataGridView4.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите отзыв для удаления.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить выбранный отзыв?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                int reviewIndex = Convert.
                ToInt32(dataGridView4.SelectedRows[0].Cells["ID"].Value);
                List<ReviewItem> reviews = LoadReviews();

                if (reviewIndex >= 0 && reviewIndex < reviews.Count)
                {
                    reviews.RemoveAt(reviewIndex);
                    SaveReviews(reviews);
                    LoadReviewsTable();

                    MessageBox.Show("Отзыв успешно удалён.", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления отзыва: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TopPanel_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}