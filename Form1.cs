using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace _1С_Спутник
{
    public partial class InitialForm : Form
    {
        private Timer fadeTimer;

        public InitialForm()
        {
            InitializeComponent();
            ApplyStyle();
            InitializeFadeAnimation();
        }

        private void ApplyStyle()
        {
            btnStart.BorderRadius = 16;
            btnStart.FillColor = Color.FromArgb(255, 140, 40);
            btnStart.FillColor2 = Color.FromArgb(220, 53, 69);
            btnStart.ForeColor = Color.White;
            btnStart.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            btnStart.Animated = true;
            btnStart.HoverState.FillColor = Color.FromArgb(255, 115, 20);
            btnStart.HoverState.FillColor2 = Color.FromArgb(200, 35, 55);
            btnStart.ShadowDecoration.Enabled = true;
            btnStart.ShadowDecoration.Depth = 12;

            mainPanel.ShadowDecoration.Enabled = true;
            mainPanel.ShadowDecoration.Depth = 18;
            mainPanel.ShadowDecoration.Shadow = new Padding(0, 0, 8, 8);

            
        }

        private void InitializeFadeAnimation()
        {
            this.Opacity = 0;
            fadeTimer = new Timer();
            fadeTimer.Interval = 25;
            fadeTimer.Tick += FadeTimer_Tick;
        }

        private void FadeTimer_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
            {
                this.Opacity += 0.05;
            }
            else
            {
                this.Opacity = 1;
                fadeTimer.Stop();
            }
        }

        private void InitialForm_Load(object sender, EventArgs e)
        {
            fadeTimer.Start();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.Show();
            this.Hide();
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

        private void topPanel_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(Handle, 0x112, 0xf012, 0);
        }

        private void topPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}