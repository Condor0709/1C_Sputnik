using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class ServicesForm : Form
    {
        public ServicesForm()
        {
            InitializeComponent();
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            btnback.BorderRadius = 14;
            btnSale.BorderRadius = 16;
            btnAccompaniment.BorderRadius = 16;
            integrationbutton.BorderRadius = 16;
            btnOptimization.BorderRadius = 16;

            ConfigureGradientButton(btnback);
            ConfigureGradientButton(btnSale);
            ConfigureGradientButton(btnAccompaniment);
            ConfigureGradientButton(integrationbutton);
            ConfigureGradientButton(btnOptimization);

            MainPanel.ShadowDecoration.Enabled = true;
            MainPanel.ShadowDecoration.Depth = 18;
            MainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);

            ImagePanel.ShadowDecoration.Enabled = true;
            ImagePanel.ShadowDecoration.Depth = 12;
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

        private void ServicesForm_Load(object sender, EventArgs e)
        {
        }

        private void btnOptimization_Click(object sender, EventArgs e)
        {
            AutomatizationForm optimizationForm = new AutomatizationForm();
            optimizationForm.Show();
            this.Close();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            NavigationMenu navigationMenu = new NavigationMenu();
            navigationMenu.Show();
            this.Hide();
        }

        private void btnSale_Click(object sender, EventArgs e)
        {
            SaleForm saleForm = new SaleForm();
            saleForm.Show();
            this.Close();
        }

        private void btnAccompaniment_Click(object sender, EventArgs e)
        {
            AccompanimentForm accompanimentForm = new AccompanimentForm();
            accompanimentForm.ShowDialog();
            this.Close();
        }

        private void integrationbutton_Click(object sender, EventArgs e)
        {
            IntegrationForm integrationForm = new IntegrationForm();
            integrationForm.ShowDialog();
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