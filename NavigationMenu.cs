using Guna.UI2.WinForms;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace _1С_Спутник
{
    public partial class NavigationMenu : Form
    {
        private readonly string reviewsFilePath =
            Path.Combine(Application.StartupPath, "reviews.xml");

        public NavigationMenu()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            ConfigureGradientButton(btnUslugi);
            ConfigureGradientButton(btnMoiZayavki);
            ConfigureGradientButton(btnRukovodstvo);
            ConfigureGradientButton(btnOKompanii);
            ConfigureGradientButton(btnMoiProfil);
            ConfigureGradientButton(btnOtzyvy);
            ConfigureGradientButton(btnback);

            contentScrollPanel.AutoScroll = true;
        }

        private void ConfigureGradientButton(Guna2GradientButton button)
        {
            if (button == null) return;

            button.FillColor = Color.FromArgb(255, 140, 40);
            button.FillColor2 = Color.FromArgb(220, 53, 69);
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            button.Animated = true;
            button.BorderRadius = 14;
            button.HoverState.FillColor = Color.FromArgb(255, 115, 20);
            button.HoverState.FillColor2 = Color.FromArgb(200, 35, 55);
            button.ShadowDecoration.Enabled = true;
            button.ShadowDecoration.Depth = 10;
        }

        private void btnUslugi_Click(object sender, EventArgs e)
        {
            ShowSection("Услуги");
        }

        private void btnMoiZayavki_Click(object sender, EventArgs e)
        {
            ShowSection("Мои заявки");
        }

        private void btnRukovodstvo_Click(object sender, EventArgs e)
        {
            ShowSection("Руководство");
        }

        private void btnOKompanii_Click(object sender, EventArgs e)
        {
            ShowSection("О компании");
        }

        private void btnMoiProfil_Click(object sender, EventArgs e)
        {
            ShowSection("Мой профиль");
        }

        private void btnOtzyvy_Click(object sender, EventArgs e)
        {
            ShowSection("Отзывы");
        }

        private void ShowSection(string sectionName)
        {
            contentScrollPanel.SuspendLayout();
            contentScrollPanel.Controls.Clear();
            contentScrollPanel.AutoScrollPosition = new Point(0, 0);

            Label title = new Label();
            title.Text = sectionName;
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(220, 53, 69);
            title.Location = new Point(40, 30);
            title.AutoSize = true;
            contentScrollPanel.Controls.Add(title);

            if (sectionName == "Мои заявки")
            {
                LoadMyRequests();
                contentScrollPanel.ResumeLayout();
                return;
            }

            if (sectionName == "Отзывы")
            {
                ShowReviewsSection();
                contentScrollPanel.ResumeLayout();
                return;
            }

            Label text = new Label();
            text.Location = new Point(40, 90);
            text.AutoSize = true;
            text.MaximumSize = new Size(750, 0);
            text.Font = new Font("Segoe UI", 12);
            text.ForeColor = Color.FromArgb(74, 44, 42);

            if (sectionName == "Мой профиль")
            {
                text.Text =
                    $"Имя: {Session.Name}\n" +
                    $"Фамилия: {Session.Surname}\n" +
                    $"ИНН: {Session.INN}\n" +
                    $"Компания: {Session.Company}";
            }
            else if (sectionName == "Услуги")
            {
                text.Text =
                    "Мы предоставляем следующие услуги:\n\n" +
                    "1) Продажа программ 1С\n" +
                    "2) Сопровождение (обновление, доработка и т.д.)\n" +
                    "3) Интеграция с маркетплейсами\n" +
                    "4) Оптимизация бизнес-процессов компаний\n\n" +
                    "Нажмите кнопку ниже, чтобы перейти к оформлению заявки.";
            }
            else if (sectionName == "О компании")
            {
                text.Text =
                    "ООО «Ставаналит» занимается автоматизацией бизнес-процессов на платформе 1С.\n\n" +
                    "Основные направления деятельности:\n" +
                    "- внедрение программных продуктов 1С;\n" +
                    "- сопровождение и обновление систем;\n" +
                    "- доработка конфигураций;\n" +
                    "- интеграция с внешними сервисами;\n" +
                    "- оптимизация бизнес-процессов.\n\n" +
                    "Контакты:\n" +
                    "Телефон: +7 920 580 40 26\n" +
                    "E-mail: erkenovrasid241@gmail.com";
            }
            else if (sectionName == "Руководство")
            {
                text.Text =
                    "Руководство пользователя\n\n" +
                    "1. Авторизуйтесь в системе.\n" +
                    "2. Перейдите в нужный раздел через боковое меню.\n" +
                    "3. Для оформления заявки откройте раздел «Услуги».\n" +
                    "4. Для просмотра своих заявок используйте раздел «Мои заявки».\n" +
                    "5. Для просмотра личных данных откройте «Мой профиль».\n" +
                    "6. В разделе «Отзывы» можно оставить мнение о работе системы и компании.";
            }
            else
            {
                text.Text = "Раздел находится в разработке или уже реализован.";
            }

            contentScrollPanel.Controls.Add(text);

            if (sectionName == "Услуги")
            {
                Guna2GradientButton btnMore = new Guna2GradientButton();
                ConfigureGradientButton(btnMore);
                btnMore.Text = "Подробнее об услугах";
                btnMore.Size = new Size(240, 45);
                btnMore.Location = new Point(40, text.Location.Y + text.Height + 30);

                btnMore.Click += (s, ev) =>
                {
                    ServicesForm servicesForm = new ServicesForm();
                    servicesForm.Show();
                    this.Close();
                };

                contentScrollPanel.Controls.Add(btnMore);
            }

            if (sectionName == "Руководство")
            {
                Guna2GradientButton btnStartServices = new Guna2GradientButton();
                ConfigureGradientButton(btnStartServices);
                btnStartServices.Text = "Перейти к услугам";
                btnStartServices.Size = new Size(220, 45);
                btnStartServices.Location = new Point(40, text.Location.Y + text.Height + 30);

                btnStartServices.Click += (s, ev) =>
                {
                    ServicesForm servicesForm = new ServicesForm();
                    servicesForm.Show();
                    this.Close();
                };

                contentScrollPanel.Controls.Add(btnStartServices);
            }

            contentScrollPanel.ResumeLayout();
        }

        private void ShowReviewsSection()
        {
            Label infoLabel = new Label();
            infoLabel.Text = "Здесь вы можете оставить отзыв от имени текущего пользователя.";
            infoLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            infoLabel.ForeColor = Color.FromArgb(74, 44, 42);
            infoLabel.Location = new Point(40, 90);
            infoLabel.AutoSize = true;
            contentScrollPanel.Controls.Add(infoLabel);

            Guna2Panel formPanel = new Guna2Panel();
            formPanel.Location = new Point(40, 130);
            formPanel.Size = new Size(780, 220);
            formPanel.FillColor = Color.FromArgb(255, 251, 247);
            formPanel.BorderRadius = 22;
            formPanel.ShadowDecoration.Enabled = true;
            formPanel.ShadowDecoration.Depth = 16;
            contentScrollPanel.Controls.Add(formPanel);

            Label authorLabel = new Label();
            authorLabel.Text = $"Автор: {Session.Name} {Session.Surname}";
            authorLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            authorLabel.ForeColor = Color.FromArgb(220, 53, 69);
            authorLabel.Location = new Point(25, 20);
            authorLabel.AutoSize = true;
            formPanel.Controls.Add(authorLabel);

            Label ratingLabel = new Label();
            ratingLabel.Text = "Оценка:";
            ratingLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            ratingLabel.Location = new Point(25, 60);
            ratingLabel.AutoSize = true;
            formPanel.Controls.Add(ratingLabel);

            Guna2ComboBox ratingCombo = new Guna2ComboBox();
            ratingCombo.Location = new Point(95, 55);
            ratingCombo.Size = new Size(120, 36);
            ratingCombo.BorderRadius = 10;
            ratingCombo.DrawMode = DrawMode.OwnerDrawFixed;
            ratingCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            ratingCombo.Font = new Font("Segoe UI", 10F);
            ratingCombo.ItemHeight = 30;
            ratingCombo.Items.AddRange(new object[]
            {
                "5 - Отлично",
                "4 - Хорошо",
                "3 - Нормально",
                "2 - Плохо",
                "1 - Ужасно"
            });
            ratingCombo.SelectedIndex = 0;
            formPanel.Controls.Add(ratingCombo);

            Label reviewLabel = new Label();
            reviewLabel.Text = "Текст отзыва:";
            reviewLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            reviewLabel.Location = new Point(25, 105);
            reviewLabel.AutoSize = true;
            formPanel.Controls.Add(reviewLabel);

            Guna2TextBox reviewTextBox = new Guna2TextBox();
            reviewTextBox.Location = new Point(25, 135);
            reviewTextBox.Size = new Size(570, 60);
            reviewTextBox.BorderRadius = 12;
            reviewTextBox.Multiline = true;
            reviewTextBox.PlaceholderText = "Напишите ваш отзыв...";
            reviewTextBox.Font = new Font("Segoe UI", 10F);
            formPanel.Controls.Add(reviewTextBox);

            Guna2GradientButton saveButton = new Guna2GradientButton();
            ConfigureGradientButton(saveButton);
            saveButton.Text = "Сохранить отзыв";
            saveButton.Size = new Size(150, 45);
            saveButton.Location = new Point(615, 150);
            formPanel.Controls.Add(saveButton);

            FlowLayoutPanel reviewsContainer = new FlowLayoutPanel();
            reviewsContainer.Location = new Point(40, 370);
            reviewsContainer.Size = new Size(800, 600);
            reviewsContainer.FlowDirection = FlowDirection.TopDown;
            reviewsContainer.WrapContents = false;
            reviewsContainer.AutoScroll = false;
            contentScrollPanel.Controls.Add(reviewsContainer);

            Action refreshReviews = () =>
            {
                reviewsContainer.Controls.Clear();
                List<ReviewItem> reviews = LoadReviews();

                if (reviews.Count == 0)
                {
                    Label emptyLabel = new Label();
                    emptyLabel.Text = "Пока отзывов нет. Будьте первым!";
                    emptyLabel.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
                    emptyLabel.ForeColor = Color.Gray;
                    emptyLabel.AutoSize = true;
                    reviewsContainer.Controls.Add(emptyLabel);
                    return;
                }

                reviews.Sort((a, b) => b.CreatedAt.CompareTo(a.CreatedAt));

                foreach (ReviewItem review in reviews)
                {
                    Guna2Panel reviewCard = new Guna2Panel();
                    reviewCard.Size = new Size(760, 135);
                    reviewCard.FillColor = Color.White;
                    reviewCard.BorderRadius = 18;
                    reviewCard.Margin = new Padding(0, 0, 0, 15);
                    reviewCard.ShadowDecoration.Enabled = true;
                    reviewCard.ShadowDecoration.Depth = 12;

                    Label nameLabel = new Label();
                    nameLabel.Text = review.AuthorName;
                    nameLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
                    nameLabel.ForeColor = Color.FromArgb(220, 53, 69);
                    nameLabel.Location = new Point(20, 15);
                    nameLabel.AutoSize = true;
                    reviewCard.Controls.Add(nameLabel);

                    Label dateLabel = new Label();
                    dateLabel.Text = review.CreatedAt.ToString("dd.MM.yyyy HH:mm");
                    dateLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
                    dateLabel.ForeColor = Color.Gray;
                    dateLabel.Location = new Point(580, 17);
                    dateLabel.AutoSize = true;
                    reviewCard.Controls.Add(dateLabel);

                    Label ratingView = new Label();
                    ratingView.Text = $"Оценка: {review.Rating}/5";
                    ratingView.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    ratingView.ForeColor = Color.FromArgb(255, 140, 40);
                    ratingView.Location = new Point(20, 42);
                    ratingView.AutoSize = true;
                    reviewCard.Controls.Add(ratingView);

                    Label textLabel = new Label();
                    textLabel.Text = review.Text;
                    textLabel.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
                    textLabel.ForeColor = Color.FromArgb(74, 44, 42);
                    textLabel.Location = new Point(20, 70);
                    textLabel.MaximumSize = new Size(710, 0);
                    textLabel.AutoSize = true;
                    reviewCard.Controls.Add(textLabel);

                    reviewsContainer.Controls.Add(reviewCard);
                }
            };

            saveButton.Click += (s, e) =>
            {
                string reviewText = reviewTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(reviewText))
                {
                    MessageBox.Show("Введите текст отзыва.", "Внимание",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int rating = 5;
                if (ratingCombo.SelectedItem != null)
                {
                    string selected = ratingCombo.SelectedItem.ToString();
                    rating = Convert.ToInt32(selected.Substring(0, 1));
                }

                List<ReviewItem> reviews = LoadReviews();
                reviews.Add(new ReviewItem
                {
                    AuthorUserId = Session.UserId,
                    AuthorName = $"{Session.Name} {Session.Surname}",
                    Company = Session.Company,
                    Rating = rating,
                    Text = reviewText,
                    CreatedAt = DateTime.Now
                });

                SaveReviews(reviews);
                reviewTextBox.Text = string.Empty;
                ratingCombo.SelectedIndex = 0;

                MessageBox.Show("Отзыв успешно сохранён!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                refreshReviews();
            };

            refreshReviews();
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

        private void LoadMyRequests()
        {
            DataGridView dgv = new DataGridView();
            dgv.Location = new Point(40, 100);
            dgv.Size = new Size(780, 300);
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 220, 200);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            contentScrollPanel.Controls.Add(dgv);

            try
            {
                using (var conn = Database.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            s.service_id AS ""ID"",
                            s.service_name AS ""Услуга"",
                            s.price AS ""Цена"",
                            s.date_order AS ""Дата"",
                            s.status AS ""Статус"",
                            COALESCE(e.fio, 'Не назначен') AS ""Сотрудник""
                        FROM service s
                        LEFT JOIN employee e ON s.employee_id = e.employee_id
                        WHERE s.users_id = @userId
                        ORDER BY s.service_id DESC";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("userId", Session.UserId);

                        using (var adapter = new NpgsqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgv.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}");
            }
        }

        private void NavigationMenu_Load(object sender, EventArgs e)
        {
            ShowSection("О компании");
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            AuthForm auth = new AuthForm();
            auth.Show();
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