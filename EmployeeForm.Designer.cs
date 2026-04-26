namespace _1С_Спутник
{
    partial class EmployeeForm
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
            this.employeebtn = new Guna.UI2.WinForms.Guna2GradientButton();
            this.fiotextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.passtextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.logtextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.labelFio = new System.Windows.Forms.Label();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelLogin = new System.Windows.Forms.Label();
            this.labelTitle = new System.Windows.Forms.Label();
            this.salebtnback = new Guna.UI2.WinForms.Guna2GradientButton();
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
            this.TopPanel.Size = new System.Drawing.Size(750, 41);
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
            this.btnMinimize.Location = new System.Drawing.Point(676, 5);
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
            this.btnClose.Location = new System.Drawing.Point(710, 5);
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
            this.TopTitleLabel.Size = new System.Drawing.Size(194, 21);
            this.TopTitleLabel.TabIndex = 0;
            this.TopTitleLabel.Text = "Добавление сотрудника";
            // 
            // MainPanel
            // 
            this.MainPanel.BackColor = System.Drawing.Color.Transparent;
            this.MainPanel.BorderRadius = 22;
            this.MainPanel.Controls.Add(this.employeebtn);
            this.MainPanel.Controls.Add(this.fiotextBox);
            this.MainPanel.Controls.Add(this.passtextBox);
            this.MainPanel.Controls.Add(this.logtextBox);
            this.MainPanel.Controls.Add(this.labelFio);
            this.MainPanel.Controls.Add(this.labelPassword);
            this.MainPanel.Controls.Add(this.labelLogin);
            this.MainPanel.Controls.Add(this.labelTitle);
            this.MainPanel.Controls.Add(this.salebtnback);
            this.MainPanel.FillColor = System.Drawing.Color.White;
            this.MainPanel.Location = new System.Drawing.Point(68, 68);
            this.MainPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.ShadowDecoration.BorderRadius = 22;
            this.MainPanel.ShadowDecoration.Depth = 18;
            this.MainPanel.ShadowDecoration.Enabled = true;
            this.MainPanel.Size = new System.Drawing.Size(615, 422);
            this.MainPanel.TabIndex = 1;
            // 
            // employeebtn
            // 
            this.employeebtn.BorderRadius = 16;
            this.employeebtn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.employeebtn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.employeebtn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.employeebtn.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.employeebtn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.employeebtn.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.employeebtn.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.employeebtn.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.employeebtn.ForeColor = System.Drawing.Color.White;
            this.employeebtn.Location = new System.Drawing.Point(210, 310);
            this.employeebtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.employeebtn.Name = "employeebtn";
            this.employeebtn.Size = new System.Drawing.Size(195, 41);
            this.employeebtn.TabIndex = 8;
            this.employeebtn.Text = "Добавить";
            this.employeebtn.Click += new System.EventHandler(this.employeebtn_Click);
            // 
            // fiotextBox
            // 
            this.fiotextBox.BorderColor = System.Drawing.Color.Silver;
            this.fiotextBox.BorderRadius = 10;
            this.fiotextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fiotextBox.DefaultText = "";
            this.fiotextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.fiotextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.fiotextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.fiotextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.fiotextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.fiotextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.fiotextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.fiotextBox.Location = new System.Drawing.Point(253, 228);
            this.fiotextBox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.fiotextBox.Name = "fiotextBox";
            this.fiotextBox.PlaceholderText = "";
            this.fiotextBox.SelectedText = "";
            this.fiotextBox.Size = new System.Drawing.Size(191, 32);
            this.fiotextBox.TabIndex = 7;
            // 
            // passtextBox
            // 
            this.passtextBox.BorderColor = System.Drawing.Color.Silver;
            this.passtextBox.BorderRadius = 10;
            this.passtextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passtextBox.DefaultText = "";
            this.passtextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.passtextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.passtextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passtextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.passtextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.passtextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.passtextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.passtextBox.Location = new System.Drawing.Point(253, 181);
            this.passtextBox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.passtextBox.Name = "passtextBox";
            this.passtextBox.PlaceholderText = "";
            this.passtextBox.SelectedText = "";
            this.passtextBox.Size = new System.Drawing.Size(191, 32);
            this.passtextBox.TabIndex = 6;
            this.passtextBox.UseSystemPasswordChar = true;
            // 
            // logtextBox
            // 
            this.logtextBox.BorderColor = System.Drawing.Color.Silver;
            this.logtextBox.BorderRadius = 10;
            this.logtextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.logtextBox.DefaultText = "";
            this.logtextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.logtextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.logtextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.logtextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.logtextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.logtextBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.logtextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.logtextBox.Location = new System.Drawing.Point(253, 135);
            this.logtextBox.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.logtextBox.Name = "logtextBox";
            this.logtextBox.PlaceholderText = "";
            this.logtextBox.SelectedText = "";
            this.logtextBox.Size = new System.Drawing.Size(191, 32);
            this.logtextBox.TabIndex = 5;
            // 
            // labelFio
            // 
            this.labelFio.AutoSize = true;
            this.labelFio.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.labelFio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.labelFio.Location = new System.Drawing.Point(157, 228);
            this.labelFio.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelFio.Name = "labelFio";
            this.labelFio.Size = new System.Drawing.Size(64, 30);
            this.labelFio.TabIndex = 4;
            this.labelFio.Text = "ФИО";
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.labelPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.labelPassword.Location = new System.Drawing.Point(128, 181);
            this.labelPassword.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(90, 30);
            this.labelPassword.TabIndex = 3;
            this.labelPassword.Text = "Пароль";
            // 
            // labelLogin
            // 
            this.labelLogin.AutoSize = true;
            this.labelLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Bold);
            this.labelLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.labelLogin.Location = new System.Drawing.Point(142, 135);
            this.labelLogin.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelLogin.Name = "labelLogin";
            this.labelLogin.Size = new System.Drawing.Size(76, 30);
            this.labelLogin.TabIndex = 2;
            this.labelLogin.Text = "Логин";
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 24F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.labelTitle.Location = new System.Drawing.Point(120, 58);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(386, 45);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Добавление сотрудника";
            // 
            // salebtnback
            // 
            this.salebtnback.BorderRadius = 14;
            this.salebtnback.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.salebtnback.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.salebtnback.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.salebtnback.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.salebtnback.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.salebtnback.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(40)))));
            this.salebtnback.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.salebtnback.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.salebtnback.ForeColor = System.Drawing.Color.White;
            this.salebtnback.Location = new System.Drawing.Point(16, 16);
            this.salebtnback.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.salebtnback.Name = "salebtnback";
            this.salebtnback.Size = new System.Drawing.Size(75, 32);
            this.salebtnback.TabIndex = 0;
            this.salebtnback.Text = "Назад";
            this.salebtnback.Click += new System.EventHandler(this.salebtnback_Click);
            // 
            // EmployeeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(750, 552);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.TopPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "EmployeeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EmployeeForm";
            this.Load += new System.EventHandler(this.EmployeeForm_Load);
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
        private Guna.UI2.WinForms.Guna2GradientButton salebtnback;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelLogin;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelFio;
        private Guna.UI2.WinForms.Guna2TextBox logtextBox;
        private Guna.UI2.WinForms.Guna2TextBox passtextBox;
        private Guna.UI2.WinForms.Guna2TextBox fiotextBox;
        private Guna.UI2.WinForms.Guna2GradientButton employeebtn;
    }
}