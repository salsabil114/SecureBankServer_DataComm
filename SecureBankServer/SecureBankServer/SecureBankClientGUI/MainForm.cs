using System;
using System.Drawing;
using System.Windows.Forms;

namespace SecureBankClientGUI
{
    public class MainForm : Form
    {
        public MainForm()
        {
            this.Text = "SecureBank Client";
            this.Size = new Size(650, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(255, 245, 248);
            this.Font = new Font("Segoe UI", 10);

            // ===== HEADER PANEL =====
            Panel headerPanel = new Panel
            {
                Size = new Size(650, 150),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(255, 105, 135)
            };

            Label lblHeart = new Label
            {
                Text = "♡",
                Font = new Font("Segoe UI", 36, FontStyle.Regular),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(650, 35),
                Location = new Point(0, 15)
            };

            Label lblTitle = new Label
            {
                Text = "SECUREBANK",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(650, 45),
                Location = new Point(0, 50)
            };

            Label lblSubtitle = new Label
            {
                Text = "Your Trusted Financial Partner",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 225, 230),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(650, 25),
                Location = new Point(0, 100)
            };

            headerPanel.Controls.Add(lblHeart);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSubtitle);

            // ===== WELCOME TEXT =====
            Label lblWelcome = new Label
            {
                Text = "What would you like to do today?",
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(150, 80, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(650, 30),
                Location = new Point(0, 165)
            };

            // ===== BUTTONS =====
            int buttonWidth = 420;
            int buttonHeight = 70;
            int centerX = (650 - buttonWidth) / 2;
            int startY = 205;
            int spacing = 12;

            Button btnBanking = CreatePinkButton(
                "Banking Transactions",
                "Deposit, withdraw & check your balance",
                Color.FromArgb(255, 105, 135),
                new Point(centerX, startY),
                new Size(buttonWidth, buttonHeight)
            );
            btnBanking.Click += (s, e) => { new BankingForm().ShowDialog(); };

            Button btnChat = CreatePinkButton(
                "Support Chat",
                "Get help from our virtual assistant",
                Color.FromArgb(255, 130, 155),
                new Point(centerX, startY + buttonHeight + spacing),
                new Size(buttonWidth, buttonHeight)
            );
            btnChat.Click += (s, e) => { new ChatForm().ShowDialog(); };

            Button btnRates = CreatePinkButton(
                "Live Exchange Rates",
                "View real-time currency rates",
                Color.FromArgb(255, 155, 175),
                new Point(centerX, startY + (buttonHeight + spacing) * 2),
                new Size(buttonWidth, buttonHeight)
            );
            btnRates.Click += (s, e) => { new RatesForm().ShowDialog(); };

            Button btnExit = new Button
            {
                Text = "Exit",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(180, 80, 100),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(centerX, startY + (buttonHeight + spacing) * 3 + 15),
                Size = new Size(buttonWidth, 45),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => Application.Exit();

            // ===== STATUS =====
            Label lblStatus = new Label
            {
                Text = "♡  Ready",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(180, 100, 120),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(650, 25),
                Location = new Point(0, 550)
            };

            // ===== ADD ALL TO FORM =====
            this.Controls.Add(headerPanel);
            this.Controls.Add(lblWelcome);
            this.Controls.Add(btnBanking);
            this.Controls.Add(btnChat);
            this.Controls.Add(btnRates);
            this.Controls.Add(btnExit);
            this.Controls.Add(lblStatus);
        }

        private Button CreatePinkButton(string title, string subtitle, Color color, Point location, Size size)
        {
            Button btn = new Button
            {
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Location = location,
                Size = size,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;

            btn.Paint += (s, e) =>
            {
                using (SolidBrush brush = new SolidBrush(btn.BackColor))
                {
                    e.Graphics.FillRectangle(brush, btn.ClientRectangle);
                }

                using (Font heartFont = new Font("Segoe UI", 18, FontStyle.Regular))
                using (SolidBrush heartBrush = new SolidBrush(Color.FromArgb(255, 255, 255, 230)))
                {
                    e.Graphics.DrawString("♥", heartFont, heartBrush, new PointF(20, (btn.Height - 25) / 2));
                }

                using (Font titleFont = new Font("Segoe UI", 12, FontStyle.Bold))
                using (SolidBrush titleBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.DrawString(title, titleFont, titleBrush, new PointF(55, 10));
                }

                using (Font subFont = new Font("Segoe UI", 8, FontStyle.Regular))
                using (SolidBrush subBrush = new SolidBrush(Color.FromArgb(255, 255, 255, 200)))
                {
                    e.Graphics.DrawString(subtitle, subFont, subBrush, new PointF(55, 38));
                }
            };

            Color originalColor = color;
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(
                    Math.Min(originalColor.R + 25, 255),
                    Math.Min(originalColor.G + 20, 255),
                    Math.Min(originalColor.B + 25, 255)
                );
            };
            btn.MouseLeave += (s, e) => btn.BackColor = originalColor;

            return btn;
        }
    }
}