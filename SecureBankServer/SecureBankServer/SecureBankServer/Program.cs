using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SecureBankServer
{
    class Program
    {
        private static readonly object logLock = new object();
        private static string logFilePath = "server_log.txt";

        static void Main(string[] args)
        {
            Console.Title = "SecureBank Server";
            Console.WriteLine("===========================================");
            Console.WriteLine("   SecureBank Server Starting...");
            Console.WriteLine("===========================================");

            LogToFile("=== SERVER STARTED ===");

            Thread udpThread = new Thread(StartUdpListener);
            udpThread.IsBackground = true;
            udpThread.Start();

            StartTcpListener();
        }

        static void LogToFile(string message)
        {
            lock (logLock)
            {
                try
                {
                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string logEntry = $"[{timestamp}] {message}";
                    File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
                    Console.WriteLine($"[LOG] {message}");
                }
                catch { }
            }
        }

        static void StartTcpListener()
        {
            Socket tcpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, 8000);
            tcpSocket.Bind(endPoint);
            tcpSocket.Listen(100);
            Console.WriteLine("TCP Server listening on port 8000...");
            LogToFile("TCP Server started on port 8000");

            while (true)
            {
                try
                {
                    Socket clientSocket = tcpSocket.Accept();
                    string clientInfo = clientSocket.RemoteEndPoint.ToString();
                    Console.WriteLine($"[+] New client connected: {clientInfo}");
                    LogToFile($"Client connected: {clientInfo}");

                    Thread clientThread = new Thread(() => HandleTcpClient(clientSocket, clientInfo));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[!] Error: {ex.Message}");
                }
            }
        }

        static void HandleTcpClient(Socket clientSocket, string clientInfo)
        {
            try
            {
                // ===== AUTHENTICATION =====
                SendMessage(clientSocket, "LOGIN_REQUEST");
                string credentials = ReceiveMessage(clientSocket);
                if (credentials == null) return;

                string[] creds = credentials.Split(':');
                if (creds.Length != 2 || creds[0] != "admin" || creds[1] != "1234")
                {
                    SendMessage(clientSocket, "AUTH_FAIL");
                    LogToFile($"[{clientInfo}] Failed login attempt");
                    return;
                }
                SendMessage(clientSocket, "AUTH_OK");
                LogToFile($"[{clientInfo}] Login successful");
                // ==========================
                string welcome = "Welcome to SecureBank! Choose a service:\n" +
                                 "Type BANKING for transactions\n" +
                                 "Type CHAT for support\n" +
                                 "Type EXIT to disconnect";
                SendMessage(clientSocket, welcome);

                string choice = ReceiveMessage(clientSocket);
                if (choice == null) return;

                LogToFile($"[{clientInfo}] Selected: {choice}");

                switch (choice.ToUpper())
                {
                    case "BANKING":
                        HandleBanking(clientSocket, clientInfo);
                        break;
                    case "CHAT":
                        HandleChat(clientSocket, clientInfo);
                        break;
                    default:
                        SendMessage(clientSocket, "Invalid choice. Disconnecting.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Error: {ex.Message}");
            }
            finally
            {
                try { clientSocket.Shutdown(SocketShutdown.Both); clientSocket.Close(); } catch { }
                Console.WriteLine($"[-] Client disconnected: {clientInfo}");
                LogToFile($"Client disconnected: {clientInfo}");
            }
        }

        // ===== BALANCE PERSISTENCE HELPERS =====
        private static string balanceFilePath = "balances/admin.txt";

        static decimal LoadBalance()
        {
            try
            {
                Directory.CreateDirectory("balances");
                if (File.Exists(balanceFilePath))
                {
                    string text = File.ReadAllText(balanceFilePath).Trim();
                    if (decimal.TryParse(text, out decimal saved))
                    {
                        LogToFile($"Loaded saved balance: ${saved:F2}");
                        return saved;
                    }
                }
            }
            catch (Exception ex) { LogToFile($"Could not load balance: {ex.Message}"); }
            // Default starting balance if no file exists yet
            return 1000m;
        }

        static void SaveBalance(decimal balance)
        {
            try
            {
                Directory.CreateDirectory("balances");
                File.WriteAllText(balanceFilePath, balance.ToString("F2"));
                LogToFile($"Balance saved: ${balance:F2}");
            }
            catch (Exception ex) { LogToFile($"Could not save balance: {ex.Message}"); }
        }
        // ========================================

        static void HandleBanking(Socket clientSocket, string clientInfo)
        {
            decimal balance = LoadBalance();
            SendMessage(clientSocket, $"BANKING MODE: Your balance is ${balance:F2}");
            SendMessage(clientSocket, "Commands: DEPOSIT:amount, WITHDRAW:amount, BALANCE, EXIT");

            LogToFile($"[{clientInfo}] Banking started. Balance: ${balance:F2}");

            while (true)
            {
                string message = ReceiveMessage(clientSocket);
                if (message == null || message.ToUpper() == "EXIT")
                {
                    SaveBalance(balance);
                    SendMessage(clientSocket, "Thank you for banking with SecureBank!");
                    LogToFile($"[{clientInfo}] Banking ended. Final: ${balance:F2}");
                    break;
                }

                string response = "";
                string[] parts = message.Split(':');

                try
                {
                    switch (parts[0].ToUpper())
                    {
                        case "DEPOSIT":
                            if (parts.Length >= 2 && decimal.TryParse(parts[1], out decimal d) && d > 0)
                            {
                                balance += d;
                                SaveBalance(balance);
                                response = $"SUCCESS: Deposited ${d:F2}. New balance: ${balance:F2}";
                                LogToFile($"[{clientInfo}] DEPOSIT: +${d:F2} | Balance: ${balance:F2}");
                            }
                            else response = "ERROR: Invalid deposit amount";
                            break;

                        case "WITHDRAW":
                            if (parts.Length >= 2 && decimal.TryParse(parts[1], out decimal w) && w > 0)
                            {
                                if (w <= balance)
                                {
                                    balance -= w;
                                    SaveBalance(balance);
                                    response = $"SUCCESS: Withdrew ${w:F2}. New balance: ${balance:F2}";
                                    LogToFile($"[{clientInfo}] WITHDRAW: -${w:F2} | Balance: ${balance:F2}");
                                }
                                else response = "ERROR: Insufficient funds";
                            }
                            else response = "ERROR: Invalid withdrawal amount";
                            break;

                        case "BALANCE":
                            response = $"Your current balance: ${balance:F2}";
                            LogToFile($"[{clientInfo}] BALANCE CHECK: ${balance:F2}");
                            break;

                        default:
                            response = "ERROR: Unknown command.";
                            break;
                    }
                }
                catch (Exception ex) { response = $"ERROR: {ex.Message}"; }

                SendMessage(clientSocket, response);
            }
        }

        static void HandleChat(Socket clientSocket, string clientInfo)
        {
            SendMessage(clientSocket, "SUPPORT CHAT: How can we help you?");
            SendMessage(clientSocket, "Try asking about: help, hours, loan, contact, or type EXIT");

            LogToFile($"[{clientInfo}] Chat started");

            while (true)
            {
                string message = ReceiveMessage(clientSocket);
                if (message == null || message.ToUpper() == "EXIT")
                {
                    SendMessage(clientSocket, "Thank you for contacting SecureBank support!");
                    LogToFile($"[{clientInfo}] Chat ended");
                    break;
                }

                string response = GetChatbotResponse(message.ToLower());
                SendMessage(clientSocket, response);
                LogToFile($"[{clientInfo}] CHAT: \"{message}\" → \"{response}\"");
            }
        }

        static string GetChatbotResponse(string message)
        {
            if (message.Contains("help")) return "Available topics: hours, loan, contact, balance";
            else if (message.Contains("hours") || message.Contains("open")) return "Our branches are open Monday to Friday, 9 AM to 5 PM.";
            else if (message.Contains("loan")) return "SecureBank offers loans up to $50,000.";
            else if (message.Contains("contact")) return "Contact us: 1-800-SECURE | support@securebank.com";
            else if (message.Contains("balance")) return "Use our Banking service to check your balance.";
            else return "I'm not sure. Type 'help' for available topics.";
        }

        static void StartUdpListener()
        {
            try
            {
                Socket udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                udpSocket.Bind(new IPEndPoint(IPAddress.Any, 8001));
                Console.WriteLine("UDP Server listening on port 8001...");

                byte[] buffer = new byte[1024];
                while (true)
                {
                    EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
                    int len = udpSocket.ReceiveFrom(buffer, ref remoteEP);
                    string request = Encoding.ASCII.GetString(buffer, 0, len);

                    if (request.Trim().ToUpper() == "GET_RATES")
                    {
                        Random rand = new Random();
                        string rates = $"USD:1.00|EUR:{0.90 + rand.NextDouble() * 0.05:F2}|" +
                                       $"GBP:{0.78 + rand.NextDouble() * 0.05:F2}|" +
                                       $"JPY:{148 + rand.Next(3):F2}|" +
                                       $"EGP:{30.80 + rand.NextDouble() * 0.2:F2}";
                        udpSocket.SendTo(Encoding.ASCII.GetBytes(rates), remoteEP);
                        LogToFile($"[UDP] Rates sent to {remoteEP}");
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"UDP Error: {ex.Message}"); }
        }

        static void SendMessage(Socket socket, string message) => socket.Send(Encoding.ASCII.GetBytes(message));
        static string ReceiveMessage(Socket socket)
        {
            try { byte[] b = new byte[1024]; int len = socket.Receive(b); return len == 0 ? null : Encoding.ASCII.GetString(b, 0, len); }
            catch { return null; }
        }
    }
}