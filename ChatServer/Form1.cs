using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatServer
{
    public partial class Form1 : Form
    {
        TcpListener listener;
        List<ClientInfo> clients = new List<ClientInfo>();
        bool isRunning = false;

        Label lblPort = new Label();
        TextBox txtPort = new TextBox();
        Button btnStart = new Button();
        Button btnStop = new Button();
        Label lblStatus = new Label();
        Label lblClients = new Label();
        ListBox lstClients = new ListBox();
        Label lblLog = new Label();
        ListBox lstLog = new ListBox();

        public Form1()
        {
            InitializeComponent();

            this.Text = "YMH219 - Chat Sunucusu";
            this.ClientSize = new Size(700, 470);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            CreateControls();
            this.FormClosing += Form1_FormClosing;
            UpdateStatus();
            UpdateClientList();
        }

        private void CreateControls()
        {
            lblPort.Text = "Port:";
            lblPort.Location = new Point(20, 20);
            lblPort.Size = new Size(40, 25);
            this.Controls.Add(lblPort);

            txtPort.Text = "5000";
            txtPort.Location = new Point(65, 17);
            txtPort.Size = new Size(80, 25);
            this.Controls.Add(txtPort);

            btnStart.Text = "Sunucuyu Başlat";
            btnStart.Location = new Point(160, 15);
            btnStart.Size = new Size(130, 32);
            btnStart.Click += btnStart_Click;
            this.Controls.Add(btnStart);

            btnStop.Text = "Sunucuyu Durdur";
            btnStop.Location = new Point(300, 15);
            btnStop.Size = new Size(130, 32);
            btnStop.Click += btnStop_Click;
            this.Controls.Add(btnStop);

            lblStatus.Location = new Point(445, 15);
            lblStatus.Size = new Size(235, 32);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(lblStatus);

            lblClients.Location = new Point(20, 65);
            lblClients.Size = new Size(300, 22);
            this.Controls.Add(lblClients);

            lstClients.Location = new Point(20, 90);
            lstClients.Size = new Size(300, 360);
            this.Controls.Add(lstClients);

            lblLog.Text = "Sunucu Kayıtları:";
            lblLog.Location = new Point(340, 65);
            lblLog.Size = new Size(300, 22);
            this.Controls.Add(lblLog);

            lstLog.Location = new Point(340, 90);
            lstLog.Size = new Size(340, 360);
            this.Controls.Add(lstLog);
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            int port;
            if (!int.TryParse(txtPort.Text, out port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Geçerli bir port girin (1-65535).", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                listener = new TcpListener(IPAddress.Any, port);
                listener.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucu başlatılamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            isRunning = true;
            UpdateStatus();
            AddLog("Sunucu başlatıldı. Port: " + port);

            await AcceptClientsAsync();
        }

        // Yeni bağlanan istemcileri sürekli bekler
        private async Task AcceptClientsAsync()
        {
            while (isRunning)
            {
                TcpClient tcpClient;
                try
                {
                    tcpClient = await listener.AcceptTcpClientAsync();
                }
                catch (Exception)
                {
                    break; // Sunucu durdurulduğunda buraya düşer
                }

                // Beklemeden başlatılır; her istemci kendi döngüsünde dinlenir
                _ = HandleClientAsync(tcpClient);
            }
        }

        // Bir istemciden gelen mesajları okur
        private async Task HandleClientAsync(TcpClient tcpClient)
        {
            ClientInfo client = null;

            try
            {
                client = new ClientInfo(tcpClient);

                // İlk satır kullanıcı adıdır
                string userName = await client.Reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(userName))
                {
                    tcpClient.Close();
                    return;
                }

                client.UserName = userName.Trim();
                clients.Add(client);
                UpdateClientList();
                AddLog(client.UserName + " bağlandı (" + client.Address + ")");
                Broadcast("SUNUCU", client.UserName + " sohbete katıldı.");

                while (true)
                {
                    string message = await client.Reader.ReadLineAsync();
                    if (message == null)
                    {
                        break; // İstemci bağlantıyı kapattı
                    }

                    AddLog(client.UserName + ": " + message);
                    Broadcast(client.UserName, message);
                }
            }
            catch (Exception)
            {
                // Bağlantı beklenmedik şekilde koptu
            }

            if (client != null && clients.Contains(client))
            {
                clients.Remove(client);
                UpdateClientList();
                AddLog(client.UserName + " ayrıldı.");
                Broadcast("SUNUCU", client.UserName + " sohbetten ayrıldı.");
            }

            tcpClient.Close();
        }

        // Mesajı bağlı tüm istemcilere gönderir
        private void Broadcast(string sender, string message)
        {
            string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + sender + ": " + message;

            foreach (ClientInfo c in clients.ToArray())
            {
                try
                {
                    c.Writer.WriteLine(line);
                }
                catch (Exception)
                {
                    // Hatalı istemci kendi döngüsünde temizlenir
                }
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            StopServer();
        }

        private void StopServer()
        {
            if (isRunning == false)
            {
                return;
            }

            isRunning = false;
            listener.Stop();

            foreach (ClientInfo c in clients.ToArray())
            {
                c.Close();
            }
            clients.Clear();

            UpdateClientList();
            AddLog("Sunucu durduruldu.");
            UpdateStatus();
        }

        private void AddLog(string text)
        {
            lstLog.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text);
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private void UpdateClientList()
        {
            lstClients.Items.Clear();
            foreach (ClientInfo c in clients)
            {
                lstClients.Items.Add(c.ToString());
            }
            lblClients.Text = "Bağlı İstemciler (" + clients.Count + "):";
        }

        private void UpdateStatus()
        {
            if (isRunning)
            {
                lblStatus.Text = "● Sunucu Çalışıyor";
                lblStatus.BackColor = Color.LightGreen;
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                txtPort.Enabled = false;
            }
            else
            {
                lblStatus.Text = "● Sunucu Kapalı";
                lblStatus.BackColor = Color.LightCoral;
                btnStart.Enabled = true;
                btnStop.Enabled = false;
                txtPort.Enabled = true;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopServer();
        }
    }
}