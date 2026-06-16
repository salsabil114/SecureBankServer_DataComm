using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace SecureBankClientGUI
{
    public class BankingForm : Form
    {
        private Socket clientSocket;
        private decimal balance = 1000m;
        private RichTextBox rtbHistory;
        private Label lblBalance;
        private TextBox txtAmount;
        private Label lblStatus;

        public BankingForm()
        {
            this.Text = "Banking Transactions  💰";
            this.Size = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(255, 240, 245);

            // Header
            Panel headerPanel = new Panel
            {
                Size = new Size(850, 85),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(255, 130, 150)
            };

            Label lblTitle = new Label
            {
                Text = "♡  Banking Transactions",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 18),
                Size = new Size(450, 50)
            };

            lblBalance = new Label
            {
                Text = "Balance: $1,000.00",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 220, 230),
                Location = new Point(500, 22),
                Size = new Size(320, 40),
                TextAlign = ContentAlignment.MiddleRight
            };

            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblBalance);

            // History box
            rtbHistory = new RichTextBox
            {
                Location = new Point(30, 115),
                Size = new Size(790, 350),
                BackColor = Color.FromArgb(60, 25, 40),
                ForeColor = Color.FromArgb(255, 200, 215),
                Font = new Font("Consolas", 11),
                ReadOnly = true,
                BorderStyle = BorderStyle.None
            };
            rtbHistory.AppendText("♡  Welcome to SecureBank Banking!\n");
            rtbHistory.AppendText("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n");

            // Amount input
            Label lblAmount = new Label
            {
                Text = "Amount: $",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 130, 150),
                Location = new Point(30, 485),
                Size = new Size(90, 30)
            };

            txtAmount = new TextBox
            {
                Location = new Point(120, 483),
                Size = new Size(150, 35),
                Font = new Font("Segoe UI", 14),
                Text = "50",
                BorderStyle = BorderStyle.FixedSingle
            };

            // Buttons
            Button btnDeposit = CreateBtn("♡ Deposit", Color.FromArgb(255, 130, 150), new Point(290, 480), new Size(160, 40));
            btnDeposit.Click += (s, e) => DoTransaction("DEPOSIT");

            Button btnWithdraw = CreateBtn("♡ Withdraw", Color.FromArgb(255, 155, 170), new Point(465, 480), new Size(160, 40));
            btnWithdraw.Click += (s, e) => DoTransaction("WITHDRAW");

            Button btnBalance = CreateBtn("♡ Check Balance", Color.FromArgb(255, 175, 188), new Point(640, 480), new Size(180, 40));
            btnBalance.Click += (s, e) => DoTransaction("BALANCE");

            Button btnExit = CreateBtn("Exit", Color.FromArgb(220, 140, 155), new Point(350, 540), new Size(150, 45));
            btnExit.Click += (s, e) => { Disconnect(); this.Close(); };

            lblStatus = new Label
            {
                Text = "♡  connecting...",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 150, 165),
                Location = new Point(30, 590),
                Size = new Size(790, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            this.Controls.Add(headerPanel);
            this.Controls.Add(rtbHistory);
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(btnDeposit);
            this.Controls.Add(btnWithdraw);
            this.Controls.Add(btnBalance);
            this.Controls.Add(btnExit);
            this.Controls.Add(lblStatus);

            this.FormClosing += (s, e) => Disconnect();
            this.Load += (s, e) => ConnectToServer();
        }

        private Button CreateBtn(string text, Color color, Point loc, Size size)
        {
            Button btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = loc,
                Size = size,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ConnectToServer()
    {
        try
        {
            clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            clientSocket.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000));

         // Handle authentication
             ReceiveMsg(); // LOGIN_REQUEST
             SendMsg("admin:1234");
             string result = ReceiveMsg(); // AUTH_OK or AUTH_FAIL
            if (result != "AUTH_OK") { AddToHistory("✗ Authentication failed."); return; }

         AddToHistory("Server: " + ReceiveMsg()); // welcome message
         SendMsg("BANKING");
         AddToHistory("Server: " + ReceiveMsg());
         AddToHistory("Server: " + ReceiveMsg());
             lblStatus.Text = "♡  connected!";
         lblStatus.ForeColor = Color.FromArgb(255, 130, 150);
        }
         catch { AddToHistory("✗  Connection failed. Is server running?"); lblStatus.Text = "✗  disconnected"; lblStatus.ForeColor = Color.Red; }
     }

        private void AddToHistory(string msg)
        {
            if (rtbHistory.InvokeRequired) rtbHistory.Invoke(new Action<string>(AddToHistory), msg);
            else { rtbHistory.AppendText(msg + "\n"); rtbHistory.ScrollToCaret(); }
        }

        private void DoTransaction(string cmd)
        {
            if (clientSocket == null || !clientSocket.Connected) { AddToHistory("✗  Not connected."); return; }
            string msg = cmd;
            if (cmd == "DEPOSIT" || cmd == "WITHDRAW")
            {
                if (!decimal.TryParse(txtAmount.Text, out decimal amt) || amt <= 0) { AddToHistory("✗  Invalid amount."); return; }
                msg = $"{cmd}:{amt}";
            }
            SendMsg(msg);
            string resp = ReceiveMsg();
            AddToHistory("Server: " + resp);
            if (resp.Contains("balance: $"))
            {
                int idx = resp.IndexOf("balance: $") + 10;
                if (decimal.TryParse(resp.Substring(idx).Trim(), out decimal newBal))
                { balance = newBal; lblBalance.Text = $"Balance: ${balance:F2}"; }
            }
            txtAmount.Clear();
        }

        private void Disconnect() { if (clientSocket != null && clientSocket.Connected) { try { SendMsg("EXIT"); ReceiveMsg(); clientSocket.Close(); } catch { } } }
        private void SendMsg(string m) => clientSocket.Send(Encoding.ASCII.GetBytes(m));
        private string ReceiveMsg() { byte[] b = new byte[1024]; return Encoding.ASCII.GetString(b, 0, clientSocket.Receive(b)); }
    }
}