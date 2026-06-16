using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SecureBankClient
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "SecureBank Client";
            Console.WriteLine("===========================================");
            Console.WriteLine("   Welcome to SecureBank Client");
            Console.WriteLine("===========================================");
            Console.WriteLine();

            while (true)
            {
                ShowMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        StartBankingClient();
                        break;
                    case "2":
                        StartChatClient();
                        break;
                    case "3":
                        StartRatesClient();
                        break;
                    case "4":
                        Console.WriteLine("Thank you for using SecureBank. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Press any key to return to main menu...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void ShowMainMenu()
        {
            Console.WriteLine("Select a service:");
            Console.WriteLine("  1. Banking Transactions (TCP)");
            Console.WriteLine("  2. Support Chat (TCP)");
            Console.WriteLine("  3. Live Exchange Rates (UDP)");
            Console.WriteLine("  4. Exit");
            Console.WriteLine();
            Console.Write("Enter your choice (1-4): ");
        }

        // ==================== AUTHENTICATION ====================
        static Socket ConnectWithAuth()
        {
            try
            {
                Socket clientSocket = new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp
                );

                IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8000);

                Console.WriteLine("Connecting to server...");
                clientSocket.Connect(serverEndPoint);

                // Receive LOGIN_REQUEST
                string request = ReceiveMessage(clientSocket);
                if (request != "LOGIN_REQUEST")
                {
                    Console.WriteLine("Unexpected server response.");
                    clientSocket.Close();
                    return null;
                }

                // Prompt for credentials
                Console.Write("Username: ");
                string username = Console.ReadLine();
                Console.Write("Password: ");
                string password = ReadPassword();

                // Send credentials
                SendMessage(clientSocket, $"{username}:{password}");

                // Receive result
                string result = ReceiveMessage(clientSocket);
                if (result == "AUTH_OK")
                {
                    Console.WriteLine("Login successful! Welcome, " + username + ".");
                    Console.WriteLine();
                    return clientSocket;
                }
                else
                {
                    Console.WriteLine("Login failed. Invalid username or password.");
                    clientSocket.Close();
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Connection failed: {ex.Message}");
                Console.WriteLine("Make sure the server is running!");
                return null;
            }
        }

        // Reads password hiding input with *
        static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Enter && key.Key != ConsoleKey.Backspace)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return password;
        }

        static string ReceiveMessage(Socket socket)
        {
            try
            {
                byte[] buffer = new byte[1024];
                int receivedBytes = socket.Receive(buffer);
                if (receivedBytes == 0) return null;
                return Encoding.ASCII.GetString(buffer, 0, receivedBytes);
            }
            catch { return null; }
        }

        static void SendMessage(Socket socket, string message)
        {
            byte[] data = Encoding.ASCII.GetBytes(message);
            socket.Send(data);
        }

        static void CloseTcpConnection(Socket socket)
        {
            try
            {
                socket.Shutdown(SocketShutdown.Both);
                socket.Close();
                Console.WriteLine("Disconnected from server.");
            }
            catch { }
        }

        // ==================== MODULE A: BANKING CLIENT ====================
        static void StartBankingClient()
        {
            Console.Clear();
            Console.WriteLine("=== SecureBank - Banking Transactions ===");
            Console.WriteLine();

            Socket clientSocket = ConnectWithAuth();
            if (clientSocket == null) return;

            try
            {
                // Receive welcome message
                string welcome = ReceiveMessage(clientSocket);
                Console.WriteLine("Server says:");
                Console.WriteLine(welcome);
                Console.WriteLine();

                // Tell server we want banking
                SendMessage(clientSocket, "BANKING");

                // Receive banking mode confirmation
                string response = ReceiveMessage(clientSocket);
                Console.WriteLine(response);
                response = ReceiveMessage(clientSocket);
                Console.WriteLine(response);
                Console.WriteLine();

                while (true)
                {
                    Console.WriteLine();
                    Console.WriteLine("Commands: DEPOSIT:amount, WITHDRAW:amount, BALANCE, EXIT");
                    Console.Write("Enter command: ");
                    string command = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(command)) continue;

                    SendMessage(clientSocket, command);

                    if (command.ToUpper() == "EXIT")
                    {
                        response = ReceiveMessage(clientSocket);
                        Console.WriteLine($"Server: {response}");
                        break;
                    }

                    response = ReceiveMessage(clientSocket);
                    Console.WriteLine($"Server: {response}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                CloseTcpConnection(clientSocket);
            }
        }

        // ==================== MODULE B: CHAT CLIENT ====================
        static void StartChatClient()
        {
            Console.Clear();
            Console.WriteLine("=== SecureBank - Support Chat ===");
            Console.WriteLine();

            Socket clientSocket = ConnectWithAuth();
            if (clientSocket == null) return;

            try
            {
                string welcome = ReceiveMessage(clientSocket);
                Console.WriteLine("Server says:");
                Console.WriteLine(welcome);
                Console.WriteLine();

                SendMessage(clientSocket, "CHAT");

                string response = ReceiveMessage(clientSocket);
                Console.WriteLine(response);
                response = ReceiveMessage(clientSocket);
                Console.WriteLine(response);
                Console.WriteLine();

                while (true)
                {
                    Console.Write("You: ");
                    string message = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(message)) continue;

                    SendMessage(clientSocket, message);

                    if (message.ToUpper() == "EXIT")
                    {
                        response = ReceiveMessage(clientSocket);
                        Console.WriteLine($"Bot: {response}");
                        break;
                    }

                    response = ReceiveMessage(clientSocket);
                    Console.WriteLine($"Bot: {response}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                CloseTcpConnection(clientSocket);
            }
        }

        // ==================== MODULE C: LIVE RATES CLIENT ====================
        static void StartRatesClient()
        {
            Console.Clear();
            Console.WriteLine("=== SecureBank - Live Exchange Rates ===");
            Console.WriteLine();

            Socket udpSocket = null;

            try
            {
                udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

                IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8001);

                string request = "GET_RATES";
                byte[] requestData = Encoding.ASCII.GetBytes(request);
                udpSocket.SendTo(requestData, serverEndPoint);
                Console.WriteLine($"Sent: {request}");

                byte[] responseBuffer = new byte[1024];
                EndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
                int receivedBytes = udpSocket.ReceiveFrom(responseBuffer, ref remoteEndPoint);
                string response = Encoding.ASCII.GetString(responseBuffer, 0, receivedBytes);

                Console.WriteLine();
                Console.WriteLine("Current Exchange Rates (1 USD equals):");
                Console.WriteLine("----------------------------------------");

                string[] rates = response.Split('|');
                foreach (string rate in rates)
                {
                    string[] parts = rate.Split(':');
                    if (parts.Length == 2)
                        Console.WriteLine($"  {parts[0]} : {parts[1]}");
                }
                Console.WriteLine("----------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("Make sure the server is running!");
            }
            finally
            {
                if (udpSocket != null)
                    try { udpSocket.Close(); } catch { }
            }
        }
    }
}