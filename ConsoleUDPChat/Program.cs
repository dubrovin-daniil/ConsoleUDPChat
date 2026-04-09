using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleUDPChat
{
    public class Program
    {
        static int _remotePort;
        static IPAddress _remoteIp = null!;
        static int _localPort;
        static string colorId = Console.ReadLine() ?? "1";

        static object lockObj = new object();

        static void Main(string[] args)
        {
            Console.Title = "Chat";

            Console.Write("Enter remote IP: ");
            _remoteIp = IPAddress.Parse(Console.ReadLine() ?? "127.0.0.1");

            Console.Write("Enter remote port: ");
            _remotePort = int.Parse(Console.ReadLine());

            Console.Write("Enter local port: ");
            _localPort = int.Parse(Console.ReadLine());

            _ = Task.Run(ReceiveData);

            Console.ForegroundColor = ChangeColor();
            while(true)
            {
                SendData();
            }
        }

        private static void SendData()
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine() ?? "user";
            Console.Write("Choose a color\n" +
                          "1 - blue\n" +
                          "2 - red\n" +
                          "3 - yellow\n" +
                          ">> ");
            colorId = Console.ReadLine() ?? "1";

            Console.ForegroundColor = ChangeColor();

            Console.Write("Enter Message: ");
            string data = Console.ReadLine() ?? "Hello, World!";

            if (string.IsNullOrEmpty(data))
            {
                return;
            }

            using UdpClient client = new UdpClient();

            IPEndPoint ep = new IPEndPoint(_remoteIp, _remotePort);

            try
            {
                byte[] buffer = Encoding.UTF8.GetBytes($"{username}: {data}.\n");
                client.Send(buffer, buffer.Length, ep);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        private static void ReceiveData()
        {
            using UdpClient client = new UdpClient(_localPort);
            try
            {
                while(true)
                {
                    IPEndPoint ipEnd = null!;

                    byte[] buffer = client.Receive(ref ipEnd);

                    string msg = Encoding.UTF8.GetString(buffer);

                    lock(lockObj)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine(msg);
                        Console.ForegroundColor = ChangeColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static ConsoleColor ChangeColor()
        {
            switch (colorId)
            {
                case "1":
                    return ConsoleColor.Blue;
                case "2":
                    return ConsoleColor.Red;
                case "3":
                    return ConsoleColor.Yellow;
            }
            return ConsoleColor.Blue;
        }
    }
}
