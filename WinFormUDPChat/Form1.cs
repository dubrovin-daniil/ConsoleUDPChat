using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace WinFormUDPChat
{
    public partial class Form1 : Form
    {
        int _remotePort;
        IPAddress _remoteIp = null!;
        int _localPort;

        public Form1()
        {
            InitializeComponent();
        }

        private void rbBlue_CheckedChanged(object sender, EventArgs e)
        {
            rtbChat.ForeColor = Color.Blue;
        }

        private void rbRed_CheckedChanged(object sender, EventArgs e)
        {
            rtbChat.ForeColor = Color.Red;
        }

        private void rbYellow_CheckedChanged(object sender, EventArgs e)
        {
            rtbChat.ForeColor = Color.Yellow;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIP.Text) || string.IsNullOrEmpty(txtRemPort.Text) || string.IsNullOrEmpty(txtLocPort.Text))
            {
                MessageBox.Show("Please fill in all the fields!");
                return;
            }

            _remoteIp = IPAddress.Parse(txtIP.Text);
            _remotePort = int.Parse(txtRemPort.Text);
            _localPort = int.Parse(txtLocPort.Text);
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
                while (true)
                {
                    IPEndPoint ipEnd = null!;

                    byte[] buffer = client.Receive(ref ipEnd);

                    string msg = Encoding.UTF8.GetString(buffer);

                    lock (lockObj)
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

    }
}
