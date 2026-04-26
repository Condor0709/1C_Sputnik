namespace _1С_Спутник
{
    partial class RegistrationForm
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
            this.label2 = new System.Windows.Forms.Label();
            this.Registerbutton = new Guna.UI2.WinForms.Guna2GradientButton();
            this.CompanytextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.INNtextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.GendercomboBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.PasswordtextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.SurnametextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.NametextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.CompanyLabel = new System.Windows.Forms.Label();
            this.INNLabel = new System.Windows.Forms.Label();
            this.GenderLabel = new System.Windows.Forms.Label();
            this.PasswordLabel = new System.Windows.Forms.Label();
            this.SurnameLabel = new System.Windows.Forms.Label();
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
            this.TopPanel.Size = new System.Drawing.Size(749, 32);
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
            this.btnMinimize.Location = new System.Drawing.Point(676, 4);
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
            this.btnClose.Location = new System.Drawing.Point(709, 4);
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
            this.TopTitleLabel.Size = new System.Drawing.Size(105, 21);
            this.TopTitleLabel.TabIndex = 0;
            this.TopTitleLabel.Text = "Регистрация";
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.Transparent;
            this.MainPanel.BorderRadius = 22;
            this.MainPanel.Controls.Add(this.ShowPasswordCheckBox);
            this.MainPanel.Controls.Add(this.label2);
            this.MainPanel.Controls.Add(this.Registerbutton);
            this.MainPanel.Controls.Add(this.CompanytextBox);
            this.MainPanel.Controls.Add(this.INNtextBox);
            this.MainPanel.Controls.Add(this.GendercomboBox);
            this.MainPanel.Controls.Add(this.PasswordtextBox);
            this.MainPanel.Controls.Add(this.SurnametextBox);
            this.MainPanel.Controls.Add(this.NametextBox);
            this.MainPanel.Controls.Add(this.CompanyLabel);
            this.MainPanel.Controls.Add(this.INNLabel);
            this.MainPanel.Controls.Add(this.GenderLabel);
            this.MainPanel.Controls.Add(this.PasswordLabel);
            this.MainPanel.Controls.Add(this.SurnameLabel);
            this.MainPanel.Controls.Add(this.NameLabel);
            this.MainPanel.Controls.Add(this.TitleLabel);
            this.MainPanel.FillColor = System.Drawing.Color.White;
            this.MainPanel.Location = new System.Drawing.Point(131, 50);
            this.MainPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.ShadowDecoration.BorderRadius = 22;
            this.MainPanel.ShadowDecoration.Depth = 18;
            this.MainPanel.ShadowDecoration.Enabled = true;
            this.MainPanel.Size = new System.Drawing.Size(508, 389);
            this.MainPanel.TabIndex = 1;
            this.MainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.MainPanel_Paint);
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
            this.ShowPasswordCheckBox.Location = new System.Drawing.Point(184, 193);
            this.ShowPasswordCheckBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ShowPasswordCheckBox.Name = "ShowPasswordCheckBox";
            this.ShowPasswordCheckBox.Size = new System.Drawing.Size(130, 21);
            this.ShowPasswordCheckBox.TabIndex = 15;
            this.ShowPasswordCheckBox.Text = "Показать пароль";
            this.ShowPasswordCheckBox.UncheckedState.BorderColor = System.Drawing.Color.Gray;
            this.ShowPasswordCheckBox.UncheckedState.BorderRadius = 2;
            this.ShowPasswordCheckBox.UncheckedState.BorderThickness = 1;
            this.ShowPasswordCheckBox.UncheckedState.FillColor = System.Drawing.Color.White;
            this.ShowPasswordCheckBox.CheckedChanged += new System.EventHandler(this.ShowPasswordCheckBox_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(87)))), ((int)(((byte)(222)))));
            this.label2.Location = new System.Drawing.Point(319, 20);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(167, 19);
            this.label2.TabIndex = 14;
            this.label2.Text = "Уже есть аккаунт? Войти";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Registerbutton
            // 
            this.Registerbutton.BorderRadius = 14;
            this.Registerbutton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Registerbutton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Registerbutton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Registerbutton.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Registerbutton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Registerbutton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.Registerbutton.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.Registerbutton.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.Registerbutton.ForeColor = System.Drawing.Color.White;
            this.Registerbutton.Location = new System.Drawing.Point(136, 333);
            this.Registerbutton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Registerbutton.Name = "Registerbutton";
            this.Registerbutton.Size = new System.Drawing.Size(214, 32);
            this.Registerbutton.TabIndex = 13;
            this.Registerbutton.Text = "Зарегистрироваться";
            this.Registerbutton.Click += new System.EventHandler(this.Registerbutton_Click);
            // 
            // CompanytextBox
            // 
            this.CompanytextBox.BorderColor = System.Drawing.Color.Silver;
            this.CompanytextBox.BorderRadius = 10;
            this.CompanytextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.CompanytextBox.DefaultText = "";
            this.CompanytextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.CompanytextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.CompanytextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CompanytextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.CompanytextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.CompanytextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.CompanytextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.CompanytextBox.Location = new System.Drawing.Point(184, 296);
            this.CompanytextBox.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.CompanytextBox.Name = "CompanytextBox";
            this.CompanytextBox.PlaceholderText = "Введите компанию";
            this.CompanytextBox.SelectedText = "";
            this.CompanytextBox.Size = new System.Drawing.Size(184, 24);
            this.CompanytextBox.TabIndex = 12;
            // 
            // INNtextBox
            // 
            this.INNtextBox.BorderColor = System.Drawing.Color.Silver;
            this.INNtextBox.BorderRadius = 10;
            this.INNtextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.INNtextBox.DefaultText = "";
            this.INNtextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.INNtextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.INNtextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.INNtextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.INNtextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.INNtextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.INNtextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.INNtextBox.Location = new System.Drawing.Point(184, 263);
            this.INNtextBox.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.INNtextBox.Name = "INNtextBox";
            this.INNtextBox.PlaceholderText = "Введите ИНН";
            this.INNtextBox.SelectedText = "";
            this.INNtextBox.Size = new System.Drawing.Size(184, 24);
            this.INNtextBox.TabIndex = 11;
            // 
            // GendercomboBox
            // 
            this.GendercomboBox.AutoRoundedCorners = true;
            this.GendercomboBox.BackColor = System.Drawing.Color.Transparent;
            this.GendercomboBox.BorderColor = System.Drawing.Color.Silver;
            this.GendercomboBox.BorderRadius = 17;
            this.GendercomboBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.GendercomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.GendercomboBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.GendercomboBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.GendercomboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.GendercomboBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.GendercomboBox.ItemHeight = 30;
            this.GendercomboBox.Location = new System.Drawing.Point(184, 217);
            this.GendercomboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GendercomboBox.Name = "GendercomboBox";
            this.GendercomboBox.Size = new System.Drawing.Size(185, 36);
            this.GendercomboBox.TabIndex = 10;
            this.GendercomboBox.SelectedIndexChanged += new System.EventHandler(this.GendercomboBox_SelectedIndexChanged);
            // 
            // PasswordtextBox
            // 
            this.PasswordtextBox.BorderColor = System.Drawing.Color.Silver;
            this.PasswordtextBox.BorderRadius = 10;
            this.PasswordtextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.PasswordtextBox.DefaultText = "";
            this.PasswordtextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.PasswordtextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.PasswordtextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PasswordtextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.PasswordtextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.PasswordtextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.PasswordtextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.PasswordtextBox.Location = new System.Drawing.Point(184, 163);
            this.PasswordtextBox.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.PasswordtextBox.Name = "PasswordtextBox";
            this.PasswordtextBox.PlaceholderText = "Введите пароль";
            this.PasswordtextBox.SelectedText = "";
            this.PasswordtextBox.Size = new System.Drawing.Size(184, 24);
            this.PasswordtextBox.TabIndex = 9;
            // 
            // SurnametextBox
            // 
            this.SurnametextBox.BorderColor = System.Drawing.Color.Silver;
            this.SurnametextBox.BorderRadius = 10;
            this.SurnametextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.SurnametextBox.DefaultText = "";
            this.SurnametextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.SurnametextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.SurnametextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SurnametextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.SurnametextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.SurnametextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.SurnametextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.SurnametextBox.Location = new System.Drawing.Point(184, 131);
            this.SurnametextBox.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.SurnametextBox.Name = "SurnametextBox";
            this.SurnametextBox.PlaceholderText = "Введите фамилию";
            this.SurnametextBox.SelectedText = "";
            this.SurnametextBox.Size = new System.Drawing.Size(184, 24);
            this.SurnametextBox.TabIndex = 8;
            // 
            // NametextBox
            // 
            this.NametextBox.BorderColor = System.Drawing.Color.Silver;
            this.NametextBox.BorderRadius = 10;
            this.NametextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.NametextBox.DefaultText = "";
            this.NametextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.NametextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.NametextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.NametextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.NametextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.NametextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.NametextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.NametextBox.Location = new System.Drawing.Point(184, 98);
            this.NametextBox.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.NametextBox.Name = "NametextBox";
            this.NametextBox.PlaceholderText = "Введите имя";
            this.NametextBox.SelectedText = "";
            this.NametextBox.Size = new System.Drawing.Size(184, 24);
            this.NametextBox.TabIndex = 7;
            // 
            // CompanyLabel
            // 
            this.CompanyLabel.AutoSize = true;
            this.CompanyLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.CompanyLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.CompanyLabel.Location = new System.Drawing.Point(100, 296);
            this.CompanyLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.CompanyLabel.Name = "CompanyLabel";
            this.CompanyLabel.Size = new System.Drawing.Size(81, 20);
            this.CompanyLabel.TabIndex = 6;
            this.CompanyLabel.Text = "Компания";
            // 
            // INNLabel
            // 
            this.INNLabel.AutoSize = true;
            this.INNLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.INNLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.INNLabel.Location = new System.Drawing.Point(133, 263);
            this.INNLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.INNLabel.Name = "INNLabel";
            this.INNLabel.Size = new System.Drawing.Size(43, 20);
            this.INNLabel.TabIndex = 5;
            this.INNLabel.Text = "ИНН";
            // 
            // GenderLabel
            // 
            this.GenderLabel.AutoSize = true;
            this.GenderLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.GenderLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.GenderLabel.Location = new System.Drawing.Point(133, 226);
            this.GenderLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.GenderLabel.Name = "GenderLabel";
            this.GenderLabel.Size = new System.Drawing.Size(37, 20);
            this.GenderLabel.TabIndex = 4;
            this.GenderLabel.Text = "Пол";
            // 
            // PasswordLabel
            // 
            this.PasswordLabel.AutoSize = true;
            this.PasswordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.PasswordLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.PasswordLabel.Location = new System.Drawing.Point(112, 167);
            this.PasswordLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PasswordLabel.Name = "PasswordLabel";
            this.PasswordLabel.Size = new System.Drawing.Size(62, 20);
            this.PasswordLabel.TabIndex = 3;
            this.PasswordLabel.Text = "Пароль";
            // 
            // SurnameLabel
            // 
            this.SurnameLabel.AutoSize = true;
            this.SurnameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.SurnameLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.SurnameLabel.Location = new System.Drawing.Point(100, 131);
            this.SurnameLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.SurnameLabel.Name = "SurnameLabel";
            this.SurnameLabel.Size = new System.Drawing.Size(74, 20);
            this.SurnameLabel.TabIndex = 2;
            this.SurnameLabel.Text = "Фамилия";
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.NameLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.NameLabel.Location = new System.Drawing.Point(133, 98);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(40, 20);
            this.NameLabel.TabIndex = 1;
            this.NameLabel.Text = "Имя";
            // 
            // TitleLabel
            // 
            this.TitleLabel.AutoSize = true;
            this.TitleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 20F, System.Drawing.FontStyle.Bold);
            this.TitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.TitleLabel.Location = new System.Drawing.Point(163, 46);
            this.TitleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TitleLabel.Name = "TitleLabel";
            this.TitleLabel.Size = new System.Drawing.Size(175, 37);
            this.TitleLabel.TabIndex = 0;
            this.TitleLabel.Text = "Регистрация";
            // 
            // RegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(749, 468);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.TopPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegistrationForm";
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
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
        private System.Windows.Forms.Label SurnameLabel;
        private System.Windows.Forms.Label PasswordLabel;
        private System.Windows.Forms.Label GenderLabel;
        private System.Windows.Forms.Label INNLabel;
        private System.Windows.Forms.Label CompanyLabel;
        private Guna.UI2.WinForms.Guna2TextBox NametextBox;
        private Guna.UI2.WinForms.Guna2TextBox SurnametextBox;
        private Guna.UI2.WinForms.Guna2TextBox PasswordtextBox;
        private Guna.UI2.WinForms.Guna2ComboBox GendercomboBox;
        private Guna.UI2.WinForms.Guna2TextBox INNtextBox;
        private Guna.UI2.WinForms.Guna2TextBox CompanytextBox;
        private Guna.UI2.WinForms.Guna2GradientButton Registerbutton;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2CheckBox ShowPasswordCheckBox;
    }
}