namespace _1С_Спутник
{
    partial class AutomatizationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutomatizationForm));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.TopPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.TopTitleLabel = new System.Windows.Forms.Label();
            this.MainPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.optimizbtnorder = new Guna.UI2.WinForms.Guna2GradientButton();
            this.dateTimePicker1 = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.optimizpricelabel = new System.Windows.Forms.Label();
            this.InfoPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.InfoLabel = new System.Windows.Forms.Label();
            this.optimizbtnback = new Guna.UI2.WinForms.Guna2GradientButton();
            this.Optimizlabel = new System.Windows.Forms.Label();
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
            this.TopPanel.Size = new System.Drawing.Size(900, 32);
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
            this.btnMinimize.Location = new System.Drawing.Point(826, 4);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(32, 24);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.IconColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(860, 4);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 24);
            this.btnClose.TabIndex = 1;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // TopTitleLabel
            // 
            this.TopTitleLabel.AutoSize = true;
            this.TopTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.TopTitleLabel.ForeColor = System.Drawing.Color.White;
            this.TopTitleLabel.Location = new System.Drawing.Point(11, 7);
            this.TopTitleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TopTitleLabel.Name = "TopTitleLabel";
            this.TopTitleLabel.Size = new System.Drawing.Size(192, 21);
            this.TopTitleLabel.TabIndex = 0;
            this.TopTitleLabel.Text = "Автоматизация бизнеса";
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.Transparent;
            this.MainPanel.BorderRadius = 22;
            this.MainPanel.Controls.Add(this.pictureBox1);
            this.MainPanel.Controls.Add(this.optimizbtnorder);
            this.MainPanel.Controls.Add(this.dateTimePicker1);
            this.MainPanel.Controls.Add(this.optimizpricelabel);
            this.MainPanel.Controls.Add(this.InfoPanel);
            this.MainPanel.Controls.Add(this.optimizbtnback);
            this.MainPanel.Controls.Add(this.Optimizlabel);
            this.MainPanel.FillColor = System.Drawing.Color.White;
            this.MainPanel.Location = new System.Drawing.Point(14, 44);
            this.MainPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.ShadowDecoration.BorderRadius = 22;
            this.MainPanel.ShadowDecoration.Depth = 18;
            this.MainPanel.ShadowDecoration.Enabled = true;
            this.MainPanel.Size = new System.Drawing.Size(873, 403);
            this.MainPanel.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(57, 61);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(346, 301);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            // 
            // optimizbtnorder
            // 
            this.optimizbtnorder.BorderRadius = 16;
            this.optimizbtnorder.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.optimizbtnorder.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.optimizbtnorder.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.optimizbtnorder.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.optimizbtnorder.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.optimizbtnorder.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.optimizbtnorder.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.optimizbtnorder.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.optimizbtnorder.ForeColor = System.Drawing.Color.White;
            this.optimizbtnorder.Location = new System.Drawing.Point(630, 335);
            this.optimizbtnorder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.optimizbtnorder.Name = "optimizbtnorder";
            this.optimizbtnorder.Size = new System.Drawing.Size(210, 34);
            this.optimizbtnorder.TabIndex = 6;
            this.optimizbtnorder.Text = "Заказать";
            this.optimizbtnorder.Click += new System.EventHandler(this.optimizbtnorder_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.BorderRadius = 10;
            this.dateTimePicker1.Checked = true;
            this.dateTimePicker1.FillColor = System.Drawing.Color.White;
            this.dateTimePicker1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dateTimePicker1.Location = new System.Drawing.Point(679, 294);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker1.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateTimePicker1.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(161, 24);
            this.dateTimePicker1.TabIndex = 5;
            this.dateTimePicker1.Value = new System.DateTime(2026, 3, 17, 0, 0, 0, 0);
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // optimizpricelabel
            // 
            this.optimizpricelabel.AutoSize = true;
            this.optimizpricelabel.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.optimizpricelabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.optimizpricelabel.Location = new System.Drawing.Point(677, 255);
            this.optimizpricelabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.optimizpricelabel.Name = "optimizpricelabel";
            this.optimizpricelabel.Size = new System.Drawing.Size(178, 37);
            this.optimizpricelabel.TabIndex = 4;
            this.optimizpricelabel.Text = "Цена: 90 000";
            this.optimizpricelabel.Click += new System.EventHandler(this.optimizpricelabel_Click);
            // 
            // InfoPanel
            // 
            this.InfoPanel.BackColor = System.Drawing.Color.Transparent;
            this.InfoPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(229)))), ((int)(((byte)(199)))));
            this.InfoPanel.BorderRadius = 16;
            this.InfoPanel.BorderThickness = 1;
            this.InfoPanel.Controls.Add(this.InfoLabel);
            this.InfoPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(210)))));
            this.InfoPanel.Location = new System.Drawing.Point(465, 78);
            this.InfoPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.InfoPanel.Name = "InfoPanel";
            this.InfoPanel.Size = new System.Drawing.Size(375, 170);
            this.InfoPanel.TabIndex = 3;
            // 
            // InfoLabel
            // 
            this.InfoLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.InfoLabel.ForeColor = System.Drawing.Color.Black;
            this.InfoLabel.Location = new System.Drawing.Point(14, 11);
            this.InfoLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.InfoLabel.Name = "InfoLabel";
            this.InfoLabel.Size = new System.Drawing.Size(348, 150);
            this.InfoLabel.TabIndex = 0;
            this.InfoLabel.Text = "Мы превращаем хаос в систему: анализируем, упрощаем и автоматизируем вашу работу " +
    "с работаты на ваш бизнес с первого дня.\r\n\r\nРезультат — бизнес работает быстрее, " +
    "дешевле и надёжнее.";
            // 
            // optimizbtnback
            // 
            this.optimizbtnback.BorderRadius = 14;
            this.optimizbtnback.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.optimizbtnback.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.optimizbtnback.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.optimizbtnback.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.optimizbtnback.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.optimizbtnback.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.optimizbtnback.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.optimizbtnback.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.optimizbtnback.ForeColor = System.Drawing.Color.White;
            this.optimizbtnback.Location = new System.Drawing.Point(15, 13);
            this.optimizbtnback.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.optimizbtnback.Name = "optimizbtnback";
            this.optimizbtnback.Size = new System.Drawing.Size(75, 26);
            this.optimizbtnback.TabIndex = 1;
            this.optimizbtnback.Text = "Назад";
            this.optimizbtnback.Click += new System.EventHandler(this.optimizbtnback_Click);
            // 
            // Optimizlabel
            // 
            this.Optimizlabel.AutoSize = true;
            this.Optimizlabel.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.Optimizlabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.Optimizlabel.Location = new System.Drawing.Point(238, 13);
            this.Optimizlabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Optimizlabel.Name = "Optimizlabel";
            this.Optimizlabel.Size = new System.Drawing.Size(383, 45);
            this.Optimizlabel.TabIndex = 0;
            this.Optimizlabel.Text = "Автоматизация бизнеса";
            this.Optimizlabel.Click += new System.EventHandler(this.Optimizlabel_Click);
            // 
            // AutomatizationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(900, 471);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.TopPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AutomatizationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AutomatizationForm";
            this.Load += new System.EventHandler(this.OptimizationForm_Load);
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
        private System.Windows.Forms.Label Optimizlabel;
        private Guna.UI2.WinForms.Guna2GradientButton optimizbtnback;
        private Guna.UI2.WinForms.Guna2Panel InfoPanel;
        private System.Windows.Forms.Label InfoLabel;
        private System.Windows.Forms.Label optimizpricelabel;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateTimePicker1;
        private Guna.UI2.WinForms.Guna2GradientButton optimizbtnorder;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}