using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace ChatClient
{
    // Sunucuyla olan bağlantıyı yönetir
    public class ChatConnection
    {
        private TcpClient client;
        private StreamReader reader;
        private StreamWriter writer;

        public string UserName { get; set; }
        public bool IsConnected { get; set; }

        public async Task ConnectAsync(string ip, int port, string userName)
        {
            client = new TcpClient();
            await client.ConnectAsync(ip, port);

            NetworkStream stream = client.GetStream();
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream);
            writer.AutoFlush = true;

            UserName = userName;
            writer.WriteLine(userName); // İlk satır olarak kullanıcı adı gönderilir
            IsConnected = true;
        }

        public void SendMessage(string message)
        {
            writer.WriteLine(message);
        }

        public async Task<string> ReceiveMessageAsync()
        {
            return await reader.ReadLineAsync();
        }

        public void Disconnect()
        {
            IsConnected = false;
            if (client != null)
            {
                client.Close();
            }
        }
    }
}