using System.Net;
using System.Net.Sockets;

namespace udp_server
{
    public class UdpServer
    {
        private const int port = 8888;
        private UdpClient _udpClient { get; set; }

        public UdpServer()
        {
            _udpClient = new UdpClient(port);

            if (OperatingSystem.IsWindows())
                _udpClient.Client.IOControl(-1744830452, new byte[] { 0 }, null);
        }

        public async Task Start()
        {
            Console.WriteLine($"UDP Server started on port {port}...");

            var clients = new List<IPEndPoint>();

            while (true)
            {
                var result = await _udpClient.ReceiveAsync();
                byte[] buffer = result.Buffer;
                if (buffer.Length == 0) continue;

                if (!clients.Contains(result.RemoteEndPoint))
                {
                    clients.Add(result.RemoteEndPoint);
                    Console.WriteLine($"New client: {result.RemoteEndPoint}");
                }

                if (buffer[0] == 3) continue;

                foreach (var client in clients)
                {
                    if (!client.Equals(result.RemoteEndPoint))
                        await _udpClient.SendAsync(buffer, buffer.Length, client);
                }
            }
        }
    }

    public class Program
    {
        static async Task Main(string[] args)
        {
            UdpServer udpServer = new UdpServer();
            await udpServer.Start();
        }
    }
}