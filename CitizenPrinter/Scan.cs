using Common.Communication;
using Common.Core;
using System.Net;

namespace CitizenPrinter
{
    public class Scan
    {
        public string? Ip;

        public int Port;

        public string? Name;

        public bool IsConnected;

        private AsyncTcpClient? _scan;

        public event EventHandler<string>? SendCodeEvent;

        public event EventHandler<bool>? ConnectStatuChangedEvent;

        public Scan(string ip, int port)
        {
            Ip = ip;
            Port = port;
        }

        public void Open()
        {
            _scan = new AsyncTcpClient(new IPEndPoint(IPAddress.Parse(Ip!), Port));
            _scan.PlaintextReceived += _scan_PlaintextReceived;
            _scan.ServerConnected += _scan_ServerConnected;
            _scan.ServerDisconnected += _scan_ServerDisconnected;
            _scan.Connect();
        }

        private void _scan_ServerDisconnected(object? sender, TcpServerDisconnectedEventArgs e)
        {
            IsConnected = false;
            if (ConnectStatuChangedEvent != null)
            {
                ConnectStatuChangedEvent.Invoke(this, IsConnected);
            }
            LogHelper.Info($"扫码枪{Name}断开连接");
        }

        private void _scan_ServerConnected(object? sender, TcpServerConnectedEventArgs e)
        {
            IsConnected = true;
            if (ConnectStatuChangedEvent != null)
            {
                ConnectStatuChangedEvent.Invoke(this, IsConnected);
            }
            LogHelper.Info($"扫码枪{Name}已连接");
        }

        private void _scan_PlaintextReceived(object? sender, TcpDatagramReceivedEventArgs<string> e)
        {
            if (e.Datagram == null)
                return;

            var cleanCode = e.Datagram.Replace("\r", "").Replace("\n", "");
            SendCodeEvent?.Invoke(this, cleanCode);
        }
    }
}
