namespace _1С_Спутник
{
    partial class AuthForm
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
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.TopPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2ControlBox();
            this.btnClose = new Guna.UI2.WinForms.Guna2ControlBox();
            this.TopTitleLabel = new System.Windows.Forms.Label();
            this.MainPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.ShowPasswordCheckBox = new Guna.UI2.WinForms.Guna2CheckBox();
            this.Authbutton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.authbuttonback = new Guna.UI2.WinForms.Guna2GradientButton();
            this.passwordtextBox2 = new Guna.UI2.WinForms.Guna2TextBox();
            this.nametextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.NameLabel = new System.Windows.Forms.Label();
            this.TitleLabel = new System.Windows.Forms.Label();
            this.TopPanel.SuspendLayout();
            this.MainPanel.SuspendLayout();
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
            this.TopPanel.Size = new System.Drawing.Size(735, 32);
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
            this.btnMinimize.Location = new System.Drawing.Point(662, 4);
            this.btnMinimize.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(32, 25);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FillColor = System.Drawing.Color.Transparent;
            this.btnClose.IconColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(694, 4);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 25);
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
            this.TopTitleLabel.Size = new System.Drawing.Size(111, 21);
            this.TopTitleLabel.TabIndex = 0;
            this.TopTitleLabel.Text = "Авторизация";
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.Transparent;
            this.MainPanel.BorderRadius = 22;
            this.MainPanel.Controls.Add(this.ShowPasswordCheckBox);
            this.MainPanel.Controls.Add(this.Authbutton);
            this.MainPanel.Controls.Add(this.authbuttonback);
            this.MainPanel.Controls.Add(this.passwordtextBox2);
            this.MainPanel.Controls.Add(this.nametextBox1);
            this.MainPanel.Controls.Add(this.PasswordLabel);
            this.MainPanel.Controls.Add(this.NameLabel);
            this.MainPanel.Controls.Add(this.TitleLabel);
            this.MainPanel.FillColor = System.Drawing.Color.White;
            this.MainPanel.Location = new System.Drawing.Point(131, 57);
            this.MainPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.ShadowDecoration.BorderRadius = 22;
            this.MainPanel.ShadowDecoration.Depth = 18;
            this.MainPanel.ShadowDecoration.Enabled = true;
            this.MainPanel.Size = new System.Drawing.Size(472, 325);
            this.MainPanel.TabIndex = 1;
            // 
            // ShowPasswordCheckBox
            // 
            this.ShowPasswordCheckBox.AutoSize = true;
            this.ShowPasswordCheckBox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.ShowPasswordCheckBox.CheckedState.BorderRadius = 2;
            this.ShowPasswordCheckBox.CheckedState.BorderThickness = 0;
            this.ShowPasswordCheckBox.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.ShowPasswordCheckBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.ShowPasswordCheckBox.ForeColor = System.Drawing.Color.DimGray;
            this.ShowPasswordCheckBox.Location = new System.Drawing.Point(166, 180);
            this.ShowPasswordCheckBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ShowPasswordCheckBox.Name = "ShowPasswordCheckBox";
            this.ShowPasswordCheckBox.Size = new System.Drawing.Size(130, 21);
            this.ShowPasswordCheckBox.TabIndex = 7;
            this.ShowPasswordCheckBox.Text = "Показать пароль";
            this.ShowPasswordCheckBox.UncheckedState.BorderColor = System.Drawing.Color.Gray;
            this.ShowPasswordCheckBox.UncheckedState.BorderRadius = 2;
            this.ShowPasswordCheckBox.UncheckedState.BorderThickness = 1;
            this.ShowPasswordCheckBox.UncheckedState.FillColor = System.Drawing.Color.White;
            this.ShowPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            // 
            // Authbutton
            // 
            this.Authbutton.BorderRadius = 14;
            this.Authbutton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Authbutton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Authbutton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Authbutton.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Authbutton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Authbutton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.Authbutton.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.Authbutton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.Authbutton.ForeColor = System.Drawing.Color.White;
            this.Authbutton.Location = new System.Drawing.Point(133, 221);
            this.Authbutton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Authbutton.Name = "Authbutton";
            this.Authbutton.Size = new System.Drawing.Size(206, 32);
            this.Authbutton.TabIndex = 6;
            this.Authbutton.Text = "Войти";
            this.Authbutton.Click += new System.EventHandler(this.Authbutton_Click);
            // 
            // authbuttonback
            // 
            this.authbuttonback.BorderRadius = 14;
            this.authbuttonback.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.authbuttonback.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.authbuttonback.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.authbuttonback.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.authbuttonback.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.authbuttonback.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.authbuttonback.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.authbuttonback.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.authbuttonback.ForeColor = System.Drawing.Color.White;
            this.authbuttonback.Location = new System.Drawing.Point(21, 16);
            this.authbuttonback.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.authbuttonback.Name = "authbuttonback";
            this.authbuttonback.Size = new System.Drawing.Size(78, 26);
            this.authbuttonback.TabIndex = 5;
            this.authbuttonback.Text = "Назад";
            this.authbuttonback.Click += new System.EventHandler(this.authbuttonback_Click);
            // 
            // passwordtextBox2
            // 
            this.passwordtextBox2.BorderColor = System.Drawing.Color.Silver;
            this.passwordtextBox2.BorderRadius = 10;
            this.passwordtextBox2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passwordtextBox2.DefaultText = "";
            this.passwordtextBox2.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.passwordtextBox2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.passwordtextBox2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passwordtextBox2.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passwordtextBox2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.passwordtextBox2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.passwordtextBox2.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.passwordtextBox2.Location = new System.Drawing.Point(166, 143);
            this.passwordtextBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.passwordtextBox2.Name = "passwordtextBox2";
            this.passwordtextBox2.PlaceholderText = "Введите пароль";
            this.passwordtextBox2.SelectedText = "";
            this.passwordtextBox2.Size = new System.Drawing.Size(188, 26);
            this.passwordtextBox2.TabIndex = 4;
            // 
            // nametextBox1
            // 
            this.nametextBox1.BorderColor = System.Drawing.Color.Silver;
            this.nametextBox1.BorderRadius = 10;
            this.nametextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nametextBox1.DefaultText = "";
            this.nametextBox1.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.nametextBox1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.nametextBox1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.nametextBox1.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.nametextBox1.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.nametextBox1.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.nametextBox1.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.nametextBox1.Location = new System.Drawing.Point(166, 98);
            this.nametextBox1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.nametextBox1.Name = "nametextBox1";
            this.nametextBox1.PlaceholderText = "Введите имя или логин";
            this.nametextBox1.SelectedText = "";
            this.nametextBox1.Size = new System.Drawing.Size(188, 26);
            this.nametextBox1.TabIndex = 3;
            // 
            // PasswordLabel
            // 
            this.PasswordLabel.AutoSize = true;
            this.PasswordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.PasswordLabel.ForeColor = System.Drawing.Color.Black;
            this.PasswordLabel.Location = new System.Drawing.Point(90, 148);
            this.PasswordLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Size = new System.Drawing.Size(62, 20);
            this.PasswordLabel.TabIndex = 2;
            this.PasswordLabel.Text = "Пароль";
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.NameLabel.ForeColor = System.Drawing.Color.Black;
            this.NameLabel.Location = new System.Drawing.Point(77, 103);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(89, 20);
            this.NameLabel.TabIndex = 1;
            this.NameLabel.Text = "Логин/Имя";
            // 
            // TitleLabel
            // 
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 22F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.TitleLabel.Location = new System.Drawing.Point(138, 38);
            this.TitleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(205, 41);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.Text = "Авторизация";
            // 
            // AuthForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(735, 442);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.TopPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AuthForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AuthForm";
            this.Load += new System.EventHandler(this.AuthForm_Load);
            this.TopPanel.ResumeLayout(false);
            this.TopPanel.PerformLayout();
            this.MainPanel.ResumeLayout(false);
            this.MainPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
        private Guna.UI2.WinForms.Guna2Panel TopPanel;
        private Guna.UI2.WinForms.Guna2ControlBox btnMinimize;
        private Guna.UI2.WinForms.Guna2ControlBox btnClose;
        private System.Windows.Forms.Label TopTitleLabel;
        private Guna.UI2.WinForms.Guna2Panel MainPanel;
        private System.Windows.Forms.Label TitleLabel;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.Label PasswordLabel;
        private Guna.UI2.WinForms.Guna2TextBox nametextBox1;
        private Guna.UI2.WinForms.Guna2TextBox passwordtextBox2;
        private Guna.UI2.WinForms.Guna2GradientButton authbuttonback;
        private Guna.UI2.WinForms.Guna2GradientButton Authbutton;
        private Guna.UI2.WinForms.Guna2CheckBox ShowPasswordCheckBox;
    }
}