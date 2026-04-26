namespace _1С_Спутник
{
    partial class NavigationMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NavigationMenu));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.TopPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.TopTitleLabel = new System.Windows.Forms.Label();
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.pictureLogo = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnback = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnMoiProfil = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnOKompanii = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnRukovodstvo = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnOtzyvy = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnMoiZayavki = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnUslugi = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblLogoText = new System.Windows.Forms.Label();
            this.pnlMainContent = new Guna.UI2.WinForms.Guna2Panel();
            this.contentScrollPanel = new System.Windows.Forms.Panel();
            this.TopPanel.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).BeginInit();
            this.pnlMainContent.SuspendLayout();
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
            this.TopPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TopPanel.Name = "TopPanel";
            this.TopPanel.Size = new System.Drawing.Size(1450, 42);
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
            this.btnMinimize.Location = new System.Drawing.Point(1352, 6);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(42, 30);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.IconColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1398, 6);
            this.btnClose.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(42, 30);
            this.btnClose.TabIndex = 1;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // TopTitleLabel
            // 
            this.TopTitleLabel.AutoSize = true;
            this.TopTitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.TopTitleLabel.ForeColor = System.Drawing.Color.White;
            this.TopTitleLabel.Location = new System.Drawing.Point(15, 9);
            this.TopTitleLabel.Name = "TopTitleLabel";
            this.TopTitleLabel.Size = new System.Drawing.Size(221, 28);
            this.TopTitleLabel.TabIndex = 0;
            this.TopTitleLabel.Text = "Навигационное меню";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.Transparent;
            this.pnlSidebar.BorderRadius = 24;
            this.pnlSidebar.Controls.Add(this.pictureLogo);
            this.pnlSidebar.Controls.Add(this.btnback);
            this.pnlSidebar.Controls.Add(this.btnMoiProfil);
            this.pnlSidebar.Controls.Add(this.btnOKompanii);
            this.pnlSidebar.Controls.Add(this.btnRukovodstvo);
            this.pnlSidebar.Controls.Add(this.btnOtzyvy);
            this.pnlSidebar.Controls.Add(this.btnMoiZayavki);
            this.pnlSidebar.Controls.Add(this.btnUslugi);
            this.pnlSidebar.Controls.Add(this.lblLogoText);
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(247)))));
            this.pnlSidebar.Location = new System.Drawing.Point(18, 58);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.ShadowDecoration.BorderRadius = 24;
            this.pnlSidebar.ShadowDecoration.Depth = 16;
            this.pnlSidebar.ShadowDecoration.Enabled = true;
            this.pnlSidebar.Size = new System.Drawing.Size(285, 690);
            this.pnlSidebar.TabIndex = 1;
            // 
            // pictureLogo
            // 
            this.pictureLogo.BackColor = System.Drawing.Color.Transparent;
            this.pictureLogo.Image = ((System.Drawing.Image)(resources.GetObject("pictureLogo.Image")));
            this.pictureLogo.ImageRotate = 0F;
            this.pictureLogo.Location = new System.Drawing.Point(45, 52);
            this.pictureLogo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureLogo.Name = "pictureLogo";
            this.pictureLogo.Size = new System.Drawing.Size(190, 145);
            this.pictureLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureLogo.TabIndex = 3;
            this.pictureLogo.TabStop = false;
            // 
            // btnback
            // 
            this.btnback.BorderRadius = 14;
            this.btnback.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnback.DisabledState.
            CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnback.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnback.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnback.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnback.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.btnback.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnback.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnback.ForeColor = System.Drawing.Color.White;
            this.btnback.Location = new System.Drawing.Point(25, 628);
            this.btnback.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(235, 40);
            this.btnback.TabIndex = 8;
            this.btnback.Text = "Назад";
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // btnMoiProfil
            // 
            this.btnMoiProfil.BorderRadius = 14;
            this.btnMoiProfil.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMoiProfil.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMoiProfil.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMoiProfil.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMoiProfil.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMoiProfil.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.btnMoiProfil.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnMoiProfil.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnMoiProfil.ForeColor = System.Drawing.Color.White;
            this.btnMoiProfil.Location = new System.Drawing.Point(25, 576);
            this.btnMoiProfil.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMoiProfil.Name = "btnMoiProfil";
            this.btnMoiProfil.Size = new System.Drawing.Size(235, 40);
            this.btnMoiProfil.TabIndex = 7;
            this.btnMoiProfil.Text = "Мой профиль";
            this.btnMoiProfil.Click += new System.EventHandler(this.btnMoiProfil_Click);
            // 
            // btnOKompanii
            // 
            this.btnOKompanii.BorderRadius = 14;
            this.btnOKompanii.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOKompanii.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOKompanii.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOKompanii.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOKompanii.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOKompanii.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.btnOKompanii.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnOKompanii.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnOKompanii.ForeColor = System.Drawing.Color.White;
            this.btnOKompanii.Location = new System.Drawing.Point(25, 524);
            this.btnOKompanii.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOKompanii.Name = "btnOKompanii";
            this.btnOKompanii.Size = new System.Drawing.Size(235, 40);
            this.btnOKompanii.TabIndex = 6;
            this.btnOKompanii.Text = "О компании";
            this.btnOKompanii.Click += new System.EventHandler(this.btnOKompanii_Click);
            // 
            // btnRukovodstvo
            // 
            this.btnRukovodstvo.BorderRadius = 14;
            this.btnRukovodstvo.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRukovodstvo.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnRukovodstvo.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRukovodstvo.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRukovodstvo.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRukovodstvo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.btnRukovodstvo.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnRukovodstvo.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRukovodstvo.ForeColor = System.Drawing.Color.White;
            this.btnRukovodstvo.Location = new System.Drawing.Point(25, 472);
            this.btnRukovodstvo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRukovodstvo.Name = "btnRukovodstvo";
            this.btnRukovodstvo.Size = new System.Drawing.Size(235, 40);
            this.btnRukovodstvo.TabIndex = 5;
            this.btnRukovodstvo.Text = "Руководство";
            this.btnRukovodstvo.Click += new System.EventHandler(this.btnRukovodstvo_Click);
            // 
            // btnOtzyvy
            // 
            this.btnOtzyvy.BorderRadius = 14;
            this.btnOtzyvy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnOtzyvy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnOtzyvy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOtzyvy.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnOtzyvy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnOtzyvy.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.btnOtzyvy.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnOtzyvy.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnOtzyvy.ForeColor = System.Drawing.Color.White;
            this.btnOtzyvy.Location = new System.Drawing.Point(25, 420);
            this.btnOtzyvy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnOtzyvy.Name = "btnOtzyvy";
            this.btnOtzyvy.Size = new System.Drawing.Size(235, 40);
            this.btnOtzyvy.TabIndex = 4;
            this.btnOtzyvy.Text = "Отзывы";
            this.btnOtzyvy.Click += new System.EventHandler(this.btnOtzyvy_Click);
            // 
            // btnMoiZayavki
            // 
            this.btnMoiZayavki.BorderRadius = 14;
            this.btnMoiZayavki.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMoiZayavki.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMoiZayavki.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMoiZayavki.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMoiZayavki.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMoiZayavki.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.btnMoiZayavki.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnMoiZayavki.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnMoiZayavki.ForeColor = System.Drawing.Color.White;
            this.btnMoiZayavki.Location = new System.Drawing.Point(25, 368);
            this.btnMoiZayavki.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnMoiZayavki.Name = "btnMoiZayavki";
            this.btnMoiZayavki.Size = new System.Drawing.Size(235, 40);
            this.btnMoiZayavki.TabIndex = 3;
            this.btnMoiZayavki.Text = "Мои заявки";
            this.btnMoiZayavki.Click += new System.EventHandler(this.btnMoiZayavki_Click);
            // 
            // btnUslugi
            // 
            this.btnUslugi.BorderRadius = 14;
            this.btnUslugi.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnUslugi.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnUslugi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUslugi.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnUslugi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnUslugi.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.btnUslugi.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnUslugi.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnUslugi.ForeColor = System.Drawing.Color.White;
            this.btnUslugi.Location = new System.Drawing.Point(25, 316);
            this.btnUslugi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUslugi.Name = "btnUslugi";
            this.btnUslugi.Size = new System.Drawing.Size(235, 40);
            this.btnUslugi.TabIndex = 2;
            this.btnUslugi.Text = "Услуги";
            this.btnUslugi.Click += new System.EventHandler(this.btnUslugi_Click);
            // 
            // lblLogoText
            // 
            this.lblLogoText.AutoSize = true;
            this.lblLogoText.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblLogoText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblLogoText.Location = new System.Drawing.Point(52, 14);
            this.lblLogoText.Name = "lblLogoText";
            this.lblLogoText.Size = new System.Drawing.Size(169, 37);
            this.lblLogoText.TabIndex = 0;
            this.lblLogoText.Text = "1С Спутник";
            // 
            // pnlMainContent
            // 
            this.pnlMainContent.BackColor = System.Drawing.Color.Transparent;
            this.pnlMainContent.BorderRadius = 24;
            this.pnlMainContent.Controls.Add(this.contentScrollPanel);
            this.pnlMainContent.FillColor = System.Drawing.Color.White;
            this.pnlMainContent.Location = new System.Drawing.Point(320, 58);
            this.pnlMainContent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnlMainContent.Name = "pnlMainContent";
            this.pnlMainContent.ShadowDecoration.BorderRadius = 24;
            this.pnlMainContent.ShadowDecoration.Depth = 18;
            this.pnlMainContent.ShadowDecoration.Enabled = true;
            this.pnlMainContent.Size = new System.Drawing.Size(1110, 690);
            this.pnlMainContent.TabIndex = 2;
            // 
            // contentScrollPanel
            // 
            this.contentScrollPanel.AutoScroll = true;
            this.contentScrollPanel.BackColor = System.Drawing.Color.White;
            this.contentScrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentScrollPanel.Location = new System.Drawing.Point(0, 0);
            this.contentScrollPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.contentScrollPanel.Name = "contentScrollPanel";
            this.contentScrollPanel.Size = new System.Drawing.Size(1110, 690);
            this.contentScrollPanel.TabIndex = 0;
            // 
            // NavigationMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1450, 770);
            this.Controls.Add(this.pnlMainContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.TopPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "NavigationMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NavigationMenu";
            this.Load += new System.EventHandler(this.NavigationMenu_Load);
            this.TopPanel.ResumeLayout(false);
            this.TopPanel.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureLogo)).EndInit();
            this.pnlMainContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel TopPanel;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimize;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
        private System.Windows.Forms.Label TopTitleLabel;
        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogoText;
        private Guna.UI2.WinForms.Guna2GradientButton btnUslugi;
        private Guna.UI2.WinForms.Guna2GradientButton btnMoiZayavki;
        private Guna.UI2.WinForms.Guna2GradientButton btnOtzyvy;
        private Guna.UI2.WinForms.Guna2GradientButton btnRukovodstvo;
        private Guna.UI2.WinForms.Guna2GradientButton btnOKompanii;
        private Guna.UI2.WinForms.Guna2GradientButton btnMoiProfil;
        private Guna.UI2.WinForms.Guna2GradientButton btnback;
        private Guna.UI2.WinForms.Guna2Panel pnlMainContent;
        private Guna.UI2.WinForms.Guna2PictureBox pictureLogo;
        private System.Windows.Forms.Panel contentScrollPanel;
    }
}

