namespace _1С_Спутник
{
    partial class IntegrationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IntegrationForm));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.TopPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.TopTitleLabel = new System.Windows.Forms.Label();
            this.MainPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.integratbtnorder = new Guna.UI2.WinForms.Guna2GradientButton();
            this.dateTimePicker1 = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.integratpricelabel = new System.Windows.Forms.Label();
            this.InfoPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.InfoLabel = new System.Windows.Forms.Label();
            this.integratbtnback = new Guna.UI2.WinForms.Guna2GradientButton();
            this.label3 = new System.Windows.Forms.Label();
            this.TopPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.InfoPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 18;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 18;
            this.guna2Elipse1.TargetControl = this;
            // 
            // TopPanel
            // 
            this.TopPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(104)))), ((int)(((byte)(63)))));
            this.TopPanel.Controls.Add(this.btnMinimize);
            this.TopPanel.Controls.Add(this.btnClose);
            this.TopPanel.Controls.Add(this.TopTitleLabel);
            this.TopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.TopPanel.Location = new System.Drawing.Point(0, 0);
            this.TopPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.TopPanel.Name = "TopPanel";
            this.TopPanel.Size = new System.Drawing.Size(900, 41);
            this.TopPanel.TabIndex = 0;
            this.TopPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.TopPanel_Paint);
            this.TopPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TopPanel_MouseDown);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.btnMinimize.FillColor = System.Drawing.Color.Transparent;
            this.btnMinimize.IconColor = System.Drawing.Color.White;
            this.btnMinimize.Location = new System.Drawing.Point(826, 5);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(32, 31);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.IconColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(860, 5);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 31);
            this.btnClose.TabIndex = 1;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // TopTitleLabel
            // 
            this.TopTitleLabel.AutoSize = true;
            this.TopTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.TopTitleLabel.ForeColor = System.Drawing.Color.White;
            this.TopTitleLabel.Location = new System.Drawing.Point(11, 9);
            this.TopTitleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TopTitleLabel.Name = "TopTitleLabel";
            this.TopTitleLabel.Size = new System.Drawing.Size(245, 21);
            this.TopTitleLabel.TabIndex = 0;
            this.TopTitleLabel.Text = "Интеграция с маркетплейсами";
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.Transparent;
            this.MainPanel.BorderRadius = 22;
            this.MainPanel.Controls.Add(this.pictureBox1);
            this.MainPanel.Controls.Add(this.integratbtnorder);
            this.MainPanel.Controls.Add(this.dateTimePicker1);
            this.MainPanel.Controls.Add(this.integratpricelabel);
            this.MainPanel.Controls.Add(this.InfoPanel);
            this.MainPanel.Controls.Add(this.integratbtnback);
            this.MainPanel.Controls.Add(this.label3);
            this.MainPanel.FillColor = System.Drawing.Color.White;
            this.MainPanel.Location = new System.Drawing.Point(14, 54);
            this.MainPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.ShadowDecoration.BorderRadius = 22;
            this.MainPanel.ShadowDecoration.Depth = 18;
            this.MainPanel.ShadowDecoration.Enabled = true;
            this.MainPanel.Size = new System.Drawing.Size(873, 462);
            this.MainPanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(52, 84);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(378, 339);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // integratbtnorder
            // 
            this.integratbtnorder.BorderRadius = 16;
            this.integratbtnorder.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.integratbtnorder.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.integratbtnorder.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.integratbtnorder.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.integratbtnorder.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.integratbtnorder.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.integratbtnorder.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.integratbtnorder.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.integratbtnorder.ForeColor = System.Drawing.Color.White;
            this.integratbtnorder.Location = new System.Drawing.Point(614, 374);
            this.integratbtnorder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.integratbtnorder.Name = "integratbtnorder";
            this.integratbtnorder.Size = new System.Drawing.Size(231, 37);
            this.integratbtnorder.TabIndex = 6;
            this.integratbtnorder.Text = "Заказать";
            this.integratbtnorder.Click += new System.EventHandler(this.integratbtnorder_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.BorderRadius = 10;
            this.dateTimePicker1.Checked = true;
            this.dateTimePicker1.FillColor = System.Drawing.Color.White;
            this.dateTimePicker1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dateTimePicker1.Location = new System.Drawing.Point(679, 328);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker1.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTimePicker1.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(161, 29);
            this.dateTimePicker1.TabIndex = 5;
            this.dateTimePicker1.Value = new System.DateTime(2026, 3, 17, 0, 0, 0, 0);
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // integratpricelabel
            // 
            this.integratpricelabel.AutoSize = true;
            this.integratpricelabel.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.integratpricelabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.integratpricelabel.Location = new System.Drawing.Point(674, 288);
            this.integratpricelabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.integratpricelabel.Name = "integratpricelabel";
            this.integratpricelabel.Size = new System.Drawing.Size(177, 37);
            this.integratpricelabel.TabIndex = 4;
            this.integratpricelabel.Text = "Цена: 70 000";
            this.integratpricelabel.Click += new System.EventHandler(this.integratpricelabel_Click);
            // 
            // InfoPanel
            // 
            this.InfoPanel.BackColor = System.Drawing.Color.Transparent;
            this.InfoPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(229)))), ((int)(((byte)(199)))));
            this.InfoPanel.BorderRadius = 16;
            this.InfoPanel.BorderThickness = 1;
            this.InfoPanel.Controls.Add(this.InfoLabel);
            this.InfoPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(210)))));
            this.InfoPanel.Location = new System.Drawing.Point(465, 98);
            this.InfoPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.InfoPanel.Name = "InfoPanel";
            this.InfoPanel.Size = new System.Drawing.Size(375, 171);
            this.InfoPanel.TabIndex = 3;
            // 
            // InfoLabel
            // 
            this.InfoLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.InfoLabel.ForeColor = System.Drawing.Color.Black;
            this.InfoLabel.Location = new System.Drawing.Point(14, 15);
            this.InfoLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.InfoLabel.Name = "InfoLabel";
            this.InfoLabel.Size = new System.Drawing.Size(348, 141);
            this.InfoLabel.TabIndex = 0;
            this.InfoLabel.Text = "Подключите вашу 1С с Wildberries, Ozon, Avito\r\nЯндекс.Маркет и другим популярным\r" +
    "\nплощадкам за считанные дни.\r\n\r\nРаботаете быстрее, ошибаетесь реже, продаёте\r\nбо" +
    "льше. Готовы подключить?";
            // 
            // integratbtnback
            // 
            this.integratbtnback.BorderRadius = 14;
            this.integratbtnback.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.integratbtnback.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.integratbtnback.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.integratbtnback.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.integratbtnback.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.integratbtnback.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.integratbtnback.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.integratbtnback.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.integratbtnback.ForeColor = System.Drawing.Color.White;
            this.integratbtnback.Location = new System.Drawing.Point(15, 16);
            this.integratbtnback.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.integratbtnback.Name = "integratbtnback";
            this.integratbtnback.Size = new System.Drawing.Size(75, 32);
            this.integratbtnback.TabIndex = 1;
            this.integratbtnback.Text = "Назад";
            this.integratbtnback.Click += new System.EventHandler(this.integratbtnback_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.label3.Location = new System.Drawing.Point(278, 16);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(487, 45);
            this.label3.TabIndex = 0;
            this.label3.Text = "Интеграция с маркетплейсами";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // IntegrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(900, 538);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.TopPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "IntegrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IntegrationForm";
            this.Load += new System.EventHandler(this.IntegrationForm_Load);
            this.TopPanel.ResumeLayout(false);
            this.TopPanel.PerformLayout();
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.InfoPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel TopPanel;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimize;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
        private System.Windows.Forms.Label TopTitleLabel;
        private Guna.UI2.WinForms.Guna2Panel MainPanel;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2GradientButton integratbtnback;
        private Guna.UI2.WinForms.Guna2Panel InfoPanel;
        private System.Windows.Forms.Label InfoLabel;
        private System.Windows.Forms.Label integratpricelabel;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateTimePicker1;
        private Guna.UI2.WinForms.Guna2GradientButton integratbtnorder;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}