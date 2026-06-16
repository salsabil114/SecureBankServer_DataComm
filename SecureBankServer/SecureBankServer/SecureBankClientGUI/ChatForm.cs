using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace SecureBankClientGUI
{
    public class ChatForm : Form
    {
        private Socket clientSocket;
        private RichTextBox rtbChat;
        private TextBox txtMessage;

        public ChatForm()
        {
            this.Text = "Support Chat  💬";
            this.Size = new Size(750, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(255, 240, 245);

            Panel headerPanel = new Panel
            {
                Size = new Size(750, 75),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(255, 150, 170)
            };

            Label lblTitle = new Label
            {
                Text = "♡  Customer Support Chat",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(25, 16),
                Size = new Size(500, 45)
            };
            headerPanel.Controls.Add(lblTitle);

            rtbChat = new RichTextBox
            {
                Location = new Point(25, 100),
                Size = new Size(700, 370),
                BackColor = Color.FromArgb(60, 25, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                ReadOnly = true,
                BorderStyle = BorderStyle.None
            };

            txtMessage = new TextBox
            {
                Location = new Point(25, 490),
                Size = new Size(550, 40),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtMessage.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SendChat(); };

            Button btnSend = new Button
            {
                Text = "Send ♡",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 150, 170),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(590, 490),
                Size = new Size(135, 40),
                Cursor = Cursors.Hand
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += (s, e) => SendChat();

            Button btnExit = new Button
            {
                Text = "Exit Chat",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 140, 155),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                Location = new Point(590, 540),
                Size = new Size(135, 35),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => { Disconnect(); this.Close(); };

            this.Controls.Add(headerPanel);
            this.Controls.Add(rtbChat);
            this.Controls.Add(txtMessage);
            this.Controls.Add(btnSend);
            this.Controls.Add(btnExit);

            this.FormClosing += (s, e) => Disconnect();
            this.Load += (s, e) => Connect();
        }

private void Connect()
{
    try
    {
        clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        clientSocket.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000));

        // Handle authentication
        ReceiveMsg(); // LOGIN_REQUEST
        SendMsg("admin:1234");
        string result = ReceiveMsg(); // AUTH_OK or AUTH_FAIL
        if (result != "AUTH_OK") { AddMsg("System", "✗ Authentication failed.", Color.Red); return; }

        ReceiveMsg(); // consume welcome/menu message silently
        SendMsg("CHAT"); // tell server we want chat
        AddMsg("Bot ♡", ReceiveMsg(), Color.FromArgb(255, 180, 200)); // "SUPPORT CHAT: How can we help?"
        AddMsg("Bot ♡", ReceiveMsg(), Color.FromArgb(255, 180, 200)); // "Try asking about..."
    }
    catch { AddMsg("System", "✗  Cannot connect to server!", Color.Red); }
}

        private void AddMsg(string sender, string msg, Color c)
        {
            if (rtbChat.InvokeRequired) { rtbChat.Invoke(new Action<string, string, Color>(AddMsg), sender, msg, c); return; }
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionColor = c;
            rtbChat.AppendText($"{sender}: {msg}\n");
            rtbChat.ScrollToCaret();
        }

        private void SendChat()
        {
            string msg = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(msg)) return;
            AddMsg("You", msg, Color.White);
            txtMessage.Clear();
            if (clientSocket == null || !clientSocket.Connected) { AddMsg("System", "✗  Not connected.", Color.Red); return; }
            try
            {
                SendMsg(msg);
                if (msg.ToUpper() == "EXIT") { AddMsg("Bot ♡", ReceiveMsg(), Color.FromArgb(255, 180, 200)); Disconnect(); return; }
                AddMsg("Bot ♡", ReceiveMsg(), Color.FromArgb(255, 180, 200));
            }
            catch { AddMsg("System", "✗  Connection lost.", Color.Red); }
        }

        private void Disconnect() { if (clientSocket != null && clientSocket.Connected) { try { SendMsg("EXIT"); ReceiveMsg(); clientSocket.Close(); } catch { } } }
        private void SendMsg(string m) => clientSocket.Send(Encoding.ASCII.GetBytes(m));
        private string ReceiveMsg() { byte[] b = new byte[1024]; return Encoding.ASCII.GetString(b, 0, clientSocket.Receive(b)); }
    }
}