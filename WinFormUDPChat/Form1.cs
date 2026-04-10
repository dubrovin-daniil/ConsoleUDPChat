using System.Net;
using System.Net.Sockets;
using System.Text;

namespace WinFormUDPChat
{
    public partial class Form1 : Form
    {
        UdpClient _client = null!; 
        int _remotePort;
        IPAddress _remoteIp = null!;
        int _localPort;
        ColorId _color = ColorId.Blue;

        Dictionary<string, string> _chats = new Dictionary<string, string>();
        string _currentChat = null!;

        public Form1()
        {
            InitializeComponent();
        }

        private void rbBlue_CheckedChanged(object sender, EventArgs e)
        {
            _color = ColorId.Blue;
        }

        private void rbRed_CheckedChanged(object sender, EventArgs e)
        {
            _color = ColorId.Red;
        }

        private void rbYellow_CheckedChanged(object sender, EventArgs e)
        {
            _color = ColorId.Yellow;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtMsg.Text))
            {
                MessageBox.Show("Please fill fields: Username and Message!!!");
                return;
            }

            SendData();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_localPort == 0)
            {
                MessageBox.Show("Please enter local port!!!");
                return;
            }

            if (string.IsNullOrEmpty(txtIP.Text) || string.IsNullOrEmpty(txtRemPort.Text))
            {
                MessageBox.Show("Please fill fields: Remote IP and Remote Port!");
                return;
            }

            _remoteIp = IPAddress.Parse(txtIP.Text);
            _remotePort = int.Parse(txtRemPort.Text);

            _currentChat = $"{_remoteIp}:{_remotePort}";

            if (!lbChats.Items.Contains(_currentChat))
            {
                lbChats.Items.Add(_currentChat);
                _chats.Add(_currentChat, "");
            }
            lbChats.SelectedItem = _currentChat;
        }

        private void lbChats_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentChat = lbChats.SelectedItem!.ToString()!;

            var parts = _currentChat!.Split(':');
            _remoteIp = IPAddress.Parse(parts[0]);
            _remotePort = int.Parse(parts[1]);

            txtIP.Text = _remoteIp.ToString();
            txtRemPort.Text = _remotePort.ToString();

            rtbChat.Clear();
            if (_chats.ContainsKey(_currentChat))
            {
                rtbChat.Text = _chats[_currentChat];
            }
        }

        private void btnEnterLP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtLocPort.Text))
            {
                MessageBox.Show("Please fill field: local port!!!");
                return;
            }

            _localPort = int.Parse(txtLocPort.Text);

            _client = new UdpClient(_localPort);

            rtbChat.ForeColor = Color.Blue;
            txtLocPort.Enabled = false;
            btnEnterLP.Enabled = false;

            _ = Task.Run(ReceiveData);
        }

        private void SendData()
        {
            try
            {
                string msg = $"{txtUsername.Text}: {txtMsg.Text}\n";
                byte[] buffer = Encoding.UTF8.GetBytes(msg);

                _client.Send(buffer, buffer.Length, new IPEndPoint(_remoteIp, _remotePort));

                if (!_chats.ContainsKey(_currentChat))
                {
                    _chats.Add(_currentChat, "");
                    lbChats.Items.Add(_currentChat);
                }

                _chats[_currentChat] += msg;

                switch (_color)
                {
                    case ColorId.Blue:
                        rtbChat.SelectionColor = Color.Blue;
                        break;
                    case ColorId.Red:
                        rtbChat.SelectionColor = Color.Red;
                        break;
                    case ColorId.Yellow:
                        rtbChat.SelectionColor = Color.Yellow;
                        break;
                }

                rtbChat.AppendText(msg);
                txtMsg.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void ReceiveData()
        {
            IPEndPoint ipEnd = new IPEndPoint(IPAddress.Any, 0);
            try
            {
                while (true)
                {
                    byte[] buffer = _client.Receive(ref ipEnd);
                    string msg = Encoding.UTF8.GetString(buffer);

                    string remoteChat = $"{ipEnd.Address}:{ipEnd.Port}";

                    if (!_chats.ContainsKey(remoteChat))
                    {
                        _chats.Add(remoteChat, "");
                        lbChats.Items.Add(remoteChat);
                    }

                    _chats[remoteChat] += msg;

                    if (_currentChat == remoteChat)
                    {
                        switch (_color)
                        {
                            case ColorId.Blue:
                                rtbChat.SelectionColor = Color.Blue;
                                break;
                            case ColorId.Red:
                                rtbChat.SelectionColor = Color.Red;
                                break;
                            case ColorId.Yellow:
                                rtbChat.SelectionColor = Color.Yellow;
                                break;
                        }

                        rtbChat.AppendText(msg);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        enum ColorId
        {
            Blue = 1,
            Red = 2,
            Yellow = 3
        }
    }
}
