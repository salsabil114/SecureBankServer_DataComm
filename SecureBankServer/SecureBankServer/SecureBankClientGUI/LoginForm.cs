using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace SecureBankClientGUI
{
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Label lblStatus;

        public LoginForm()
        {
            this.Text = "SecureBank - Login";
            this.Size = new Size(450, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(255, 240, 245);

            // ===== HEADER =====
            Panel headerPanel = new Panel
            {
                Size = new Size(450, 100),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(255, 130, 150)
            };

            Label lblTitle = new Label
            {
                Text = "♡  SecureBank Login",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(450, 45),
                Location = new Point(0, 15)
            };

            Label lblSub = new Label
            {
                Text = "Please sign in to continue",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(255, 220, 230),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(450, 25),
                Location = new Point(0, 65)
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblSub);

            // ===== USERNAME =====
            Label lblUser = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 130, 150),
                Location = new Point(60, 125),
                Size = new Size(330, 22)
            };

            txtUsername = new TextBox
            {
                Location = new Point(60, 150),
                Size = new Size(330, 35),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle,
                Text = "admin"
            };

            // ===== PASSWORD =====
            Label lblPass = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 130, 150),
                Location = new Point(60, 200),
                Size = new Size(330, 22)
            };

            txtPassword = new TextBox
            {
                Location = new Point(60, 225),
                Size = new Size(330, 35),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '♡',
                Text = "1234"
            };
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };

            // ===== STATUS =====
            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Red,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(60, 270),
                Size = new Size(330, 22)
            };

            // ===== LOGIN BUTTON =====
            Button btnLogin = new Button
            {
                Text = "♡  Login",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 130, 150),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(60, 300),
                Size = new Size(330, 45),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => DoLogin();

            // ===== HINT =====
            Label lblHint = new Label
            {
                Text = "Default: admin / 1234",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(200, 160, 175),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(60, 355),
                Size = new Size(330, 20)
            };

            this.Controls.Add(headerPanel);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUsername);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPassword);
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblHint);
        }

        private void DoLogin()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "✗  Please enter username and password.";
                return;
            }

            lblStatus.ForeColor = Color.FromArgb(255, 130, 150);
            lblStatus.Text = "Connecting...";
            this.Update();

            try
            {
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000));

                // Receive LOGIN_REQUEST
                byte[] buf = new byte[1024];
                int len = socket.Receive(buf);
                string request = Encoding.ASCII.GetString(buf, 0, len);

                if (request == "LOGIN_REQUEST")
                {
                    // Send credentials
                    socket.Send(Encoding.ASCII.GetBytes($"{username}:{password}"));

                    // Receive AUTH_OK or AUTH_FAIL
                    len = socket.Receive(buf);
                    string result = Encoding.ASCII.GetString(buf, 0, len);

                    if (result == "AUTH_OK")
                    {
                        socket.Close();
                        lblStatus.ForeColor = Color.Green;
                        lblStatus.Text = "✓  Login successful!";
                        this.Hide();
                        MainForm mainForm = new MainForm();
                        mainForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        socket.Close();
                        lblStatus.ForeColor = Color.Red;
                        lblStatus.Text = "✗  Invalid username or password.";
                    }
                }
            }
            catch
            {
                lblStatus.ForeColor = Color.Red;
                lblStatus.Text = "✗  Cannot connect. Is server running?";
            }
        }
    }
}