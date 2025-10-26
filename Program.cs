using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace tcp_hw_server
{
    internal class Program
    {
        static List<string> quotes = new List<string>
    {
        "Секрет успіху — у постійності мети. — Бенджамін Дізраелі",
        "Майбутнє належить тим, хто вірить у красу своєї мрії. — Елеонора Рузвельт",
        "Ніколи не здавайся, бо саме в ту мить, коли здаєшся, може статися диво. — Гаррієт Бічер-Стоу",
        "Єдиний шлях робити велику справу — любити те, що ти робиш. — Стів Джобс",
        "Хто хоче — шукає можливості, хто не хоче — шукає причини. — Сократ"
    };

        static TcpListener server;
        static readonly object logLock = new object();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            int port = 5000;
            server = new TcpListener(IPAddress.Any, port);
            server.Start();

            Console.WriteLine($"Сервер запущено на порту {port}. Очікування клієнтів");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                Thread clientThread = new Thread(HandleClient);
                clientThread.Start(client);
            }
        }

        static void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = client.GetStream();
            string clientEndPoint = client.Client.RemoteEndPoint.ToString();
            DateTime connectedTime = DateTime.Now;

            LogConnection($"Клієнт {clientEndPoint} підключився о {connectedTime}");

            try
            {
                byte[] buffer = new byte[1024];
                int bytesRead;

                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    string request = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                    if (request.ToLower() == "exit")
                        break;

                    string quote = GetRandomQuote();
                    byte[] response = Encoding.UTF8.GetBytes(quote + "\n");
                    stream.Write(response, 0, response.Length);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            finally
            {
                DateTime disconnectedTime = DateTime.Now;
                LogConnection($"Клієнт {clientEndPoint} відключився о {disconnectedTime}\n");
                client.Close();
            }
        }

        static string GetRandomQuote()
        {
            Random rand = new Random();
            int index = rand.Next(quotes.Count);
            return quotes[index];
        }

        static void LogConnection(string message)
        {
            lock (logLock)
            {
                File.AppendAllText("connections.log", message + Environment.NewLine);
                Console.WriteLine(message);
            }
        }
    }
}
