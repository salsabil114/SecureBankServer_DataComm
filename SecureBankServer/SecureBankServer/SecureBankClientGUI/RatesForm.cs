using System;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows.Forms;

namespace SecureBankClientGUI
{
    public class RatesForm : Form
    {
        private Label lblRates;

        public RatesForm()
        {
            this.Text = "Live Exchange Rates";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(255, 245, 248);

            Panel headerPanel = new Panel
            {
                Size = new Size(500, 60),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(255, 170, 185)
            };

            Label lblTitle = new Label
            {
                Text = "📊  Live Exchange Rates",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 12),
                Size = new Size(350, 35)
            };
            headerPanel.Controls.Add(lblTitle);

            lblRates = new Label
            {
                Text = "Fetching rates...",
                Font = new Font("Consolas", 11),
                ForeColor = Color.FromArgb(255, 105, 135),
                Location = new Point(30, 80),
                Size = new Size(440, 250),
                AutoSize = false,
                BackColor = Color.White
            };

            Button btnRefresh = new Button
            {
                Text = "🔄 Refresh Rates",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(255, 170, 185),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(120, 350),
                Size = new Size(140, 40),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => FetchRates();

            Button btnClose = new Button
            {
                Text = "❌ Close",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(200, 100, 130),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(280, 350),
                Size = new Size(100, 40),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(headerPanel);
            this.Controls.Add(lblRates);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnClose);

            this.Load += (s, e) => FetchRates();
        }

        private void FetchRates()
        {
            try
            {
                using (Socket sock = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
                {
                    sock.SendTo(Encoding.ASCII.GetBytes("GET_RATES"), new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8001));
                    byte[] buf = new byte[1024];
                    EndPoint ep = new IPEndPoint(IPAddress.Any, 0);
                    int len = sock.ReceiveFrom(buf, ref ep);
                    string resp = Encoding.ASCII.GetString(buf, 0, len);

                    string[] rates = resp.Split('|');
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("═══════════════════════════");
                    sb.AppendLine("  LIVE EXCHANGE RATES");
                    sb.AppendLine("  (1 USD equals...)");
                    sb.AppendLine("═══════════════════════════\n");
                    foreach (string r in rates)
                    {
                        string[] p = r.Split(':');
                        if (p.Length == 2)
                            sb.AppendLine($"  {p[0],-4} : {p[1],10}");
                    }
                    sb.AppendLine("\n═══════════════════════════");
                    sb.AppendLine($"  Updated: {DateTime.Now:HH:mm:ss}");
                    lblRates.Text = sb.ToString();
                }
            }
            catch { lblRates.Text = "Error fetching rates.\nMake sure server is running."; }
        }
    }
}