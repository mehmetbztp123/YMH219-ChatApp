using System;
using System.IO;
using System.Net.Sockets;

namespace ChatServer
{
    // Sunucuya bağlı bir istemcinin bilgilerini tutar
    public class ClientInfo
    {
        public TcpClient Client { get; set; }
        public StreamReader Reader { get; set; }
        public StreamWriter Writer { get; set; }
        public string UserName { get; set; }
        public string Address { get; set; }
        public DateTime ConnectedAt { get; set; }

        public ClientInfo(TcpClient client)
        {
            Client = client;
            NetworkStream stream = client.GetStream();
            Reader = new StreamReader(stream);
            Writer = new StreamWriter(stream);
            Writer.AutoFlush = true; // Yazılan mesaj hemen gönderilsin
            Address = client.Client.RemoteEndPoint.ToString();
            ConnectedAt = DateTime.Now;
            UserName = "?";
        }

        public void Close()
        {
            try
            {
                Client.Close();
            }
            catch (Exception)
            {
                // Zaten kapalıysa sorun yok
            }
        }

        public override string ToString()
        {
            return UserName + "   -   " + Address + "   -   " + ConnectedAt.ToString("HH:mm:ss");
        }
    }
}