using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FINDEXALLINONETOOL
{
    public partial class SplashForm : Form
    {
        private Timer animTimer = new Timer();
        private Timer closeTimer = new Timer();

        public SplashForm()
        {
            InitializeComponent();

            // Form style (Windows 11 clean look)
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.Opacity = 0;

            // Smooth fade-in
            Timer fadeIn = new Timer();
            fadeIn.Interval = 20;
            fadeIn.Tick += (s, e) =>
            {
                if (this.Opacity < 1)
                    this.Opacity += 0.05;
                else
                    fadeIn.Stop();
            };
            fadeIn.Start();

            // Circle loader animation
            guna2CircleProgressBar1.Value = 0;
            guna2CircleProgressBar1.Minimum = 0;
            guna2CircleProgressBar1.Maximum = 100;
            guna2CircleProgressBar1.ProgressColor = Color.Orange;
            guna2CircleProgressBar1.FillColor = Color.FromArgb(25, 25, 25);
            guna2CircleProgressBar1.InnerColor = Color.Black;
            guna2CircleProgressBar1.ShadowDecoration.Enabled = true;

            animTimer.Interval = 15;
            animTimer.Tick += AnimateCircle;
            animTimer.Start();

            // Auto close after animation + 2 sec hold
            closeTimer.Interval = 2500;
            closeTimer.Tick += CloseSplash;
        }

        private void AnimateCircle(object sender, EventArgs e)
        {
            guna2CircleProgressBar1.Value += 2;

            if (guna2CircleProgressBar1.Value >= 100)
            {
                animTimer.Stop();
                closeTimer.Start();
            }
        }

        private void CloseSplash(object sender, EventArgs e)
        {
            closeTimer.Stop();

            // fade out
            Timer fadeOut = new Timer();
            fadeOut.Interval = 15;
            fadeOut.Tick += (s, ev) =>
            {
                if (this.Opacity > 0)
                    this.Opacity -= 0.05;
                else
                {
                    fadeOut.Stop();
                    this.Hide();

                    Form1 main = new Form1();
                    main.Show();
                }
            };
            fadeOut.Start();
        }
    }
}