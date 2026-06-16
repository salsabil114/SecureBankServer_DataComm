using System;
using System.Drawing;
using System.Windows.Forms;

namespace SecureBankClientGUI
{
    public class SplashScreen : Form
    {
        public SplashScreen()
        {
            this.Text = "SecureBank - Welcome";
            this.Size = new Size(550, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(255, 240, 245);

            // ===== HEADER PANEL =====
            Panel headerPanel = new Panel
            {
                Size = new Size(550, 100),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(255, 130, 150)
            };

            Label lblSparkles = new Label
            {
                Text = "‧₊˚ ♡ ✧ ˚₊‧",
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 220, 230),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(550, 25),
                Location = new Point(0, 10)
            };

            Label lblTitle = new Label
            {
                Text = "SECUREBANK",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(550, 40),
                Location = new Point(0, 35)
            };

            Label lblSubtitle = new Label
            {
                Text = "Banking Transaction & Support System",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 220, 230),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(550, 20),
                Location = new Point(0, 75)
            };

            headerPanel.Controls.Add(lblSparkles);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);

            // ===== TEAM INFO PANEL =====
            Panel infoPanel = new Panel
            {
                Size = new Size(480, 240),
                Location = new Point(35, 120),
                BackColor = Color.White
            };

            infoPanel.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, infoPanel.ClientRectangle,
                    Color.FromArgb(255, 200, 210), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(255, 200, 210), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(255, 200, 210), 2, ButtonBorderStyle.Solid,
                    Color.FromArgb(255, 200, 210), 2, ButtonBorderStyle.Solid);
            };

            Label lblTeam = new Label
            {
                Text = "♡  Team Members  ♡",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 130, 150),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(480, 35),
                Location = new Point(0, 15)
            };

            Label lblDivider1 = new Label
            {
                Text = "━━━━━━━━━━━━━━━━━━━━━━━━",
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 200, 210),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(480, 15),
                Location = new Point(0, 48)
            };

            Label lblMember1 = new Label
            {
                Text = "♡  Salsabil Ahmed",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 60, 70),
                Size = new Size(230, 25),
                Location = new Point(30, 70)
            };

            Label lblID1 = new Label
            {
                Text = "2022170573",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 140, 155),
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(200, 25),
                Location = new Point(250, 70)
            };

            Label lblMember2 = new Label
            {
                Text = "♡  Sarah Maged",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 60, 70),
                Size = new Size(230, 25),
                Location = new Point(30, 105)
            };

            Label lblID2 = new Label
            {
                Text = "2021170227",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 140, 155),
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(200, 25),
                Location = new Point(250, 105)
            };

            Label lblMember3 = new Label
            {
                Text = "♡  Hazem Ibrahim",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 60, 70),
                Size = new Size(230, 25),
                Location = new Point(30, 140)
            };

            Label lblID3 = new Label
            {
                Text = "2022170123",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 140, 155),
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(200, 25),
                Location = new Point(250, 140)
            };

            Label lblDivider2 = new Label
            {
                Text = "━━━━━━━━━━━━━━━━━━━━━━━━",
                Font = new Font("Segoe UI", 8, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 200, 210),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(480, 15),
                Location = new Point(0, 175)
            };

            Label lblSection = new Label
            {
                Text = "Section: 2  |  Department: Csys",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 140, 155),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(480, 25),
                Location = new Point(0, 195)
            };

            infoPanel.Controls.Add(lblTeam);
            infoPanel.Controls.Add(lblDivider1);
            infoPanel.Controls.Add(lblMember1);
            infoPanel.Controls.Add(lblID1);
            infoPanel.Controls.Add(lblMember2);
            infoPanel.Controls.Add(lblID2);
            infoPanel.Controls.Add(lblMember3);
            infoPanel.Controls.Add(lblID3);
            infoPanel.Controls.Add(lblDivider2);
            infoPanel.Controls.Add(lblSection);

            // ===== ENTER BUTTON =====
            Button btnEnter = new Button
            {
                Text = "♡  Enter System  ♡",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 130, 150),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(150, 380),
                Size = new Size(250, 45),
                Cursor = Cursors.Hand
            };
            btnEnter.FlatAppearance.BorderSize = 0;
            btnEnter.Click += (s, e) =>
            {
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.ShowDialog();
                this.Close();
            };

            // ===== ADD ALL TO FORM =====
            this.Controls.Add(headerPanel);
            this.Controls.Add(infoPanel);
            this.Controls.Add(btnEnter);
        }
    }
}