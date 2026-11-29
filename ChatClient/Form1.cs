using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class Form1 : Form
    {
        ChatConnection chat = new ChatConnection();

        Label lblIp = new Label();
        TextBox txtIp = new TextBox();
        Label lblPort = new Label();
        TextBox txtPort = new TextBox();
        Label lblName = new Label();
        TextBox txtUserName = new TextBox();
        Button btnConnect = new Button();
        Button btnDisconnect = new Button();
        Label lblStatus = new Label();
        ListBox lstMessages = new ListBox();
        TextBox txtMessage = new TextBox();
        Button btnSend = new Button();

        public Form1()
        {
            InitializeComponent();

            this.Text = "YMH219 - Chat İstemcisi";
            this.ClientSize = new Size(600, 485);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            CreateControls();
            this.FormClosing += Form1_FormClosing;
            UpdateStatus();
        }

        private void CreateControls()
        {
            lblIp.Text = "Sunucu IP:";
            lblIp.Location = new Point(20, 20);
            lblIp.Size = new Size(75, 25);
            this.Controls.Add(lblIp);

            txtIp.Text = "127.0.0.1";
            txtIp.Location = new Point(100, 17);
            txtIp.Size = new Size(120, 25);
            this.Controls.Add(txtIp);

            lblPort.Text = "Port:";
            lblPort.Location = new Point(235, 20);
            lblPort.Size = new Size(40, 25);
            this.Controls.Add(lblPort);

            txtPort.Text = "5000";
            txtPort.Location = new Point(280, 17);
            txtPort.Size = new Size(60, 25);
            this.Controls.Add(txtPort);

            lblName.Text = "Kullanıcı adı:";
            lblName.Location = new Point(20, 55);
            lblName.Size = new Size(95, 25);
            this.Controls.Add(lblName);

            txtUserName.Location = new Point(120, 52);
            txtUserName.Size = new Size(220, 25);
            this.Controls.Add(txtUserName);

            btnConnect.Text = "Bağlan";
            btnConnect.Location = new Point(360, 15);
            btnConnect.Size = new Size(100, 32);
            btnConnect.Click += btnConnect_Click;
            this.Controls.Add(btnConnect);

            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.Location = new Point(470, 15);
            btnDisconnect.Size = new Size(110, 32);
            btnDisconnect.Click += btnDisconnect_Click;
            this.Controls.Add(btnDisconnect);

            lblStatus.Location = new Point(360, 52);
            lblStatus.Size = new Size(220, 28);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(lblStatus);

            lstMessages.Location = new Point(20, 95);
            lstMessages.Size = new Size(560, 330);
            this.Controls.Add(lstMessages);

            txtMessage.Location = new Point(20, 440);
            txtMessage.Size = new Size(450, 25);
            txtMessage.KeyDown += txtMessage_KeyDown;
            this.Controls.Add(txtMessage);

            btnSend.Text = "Gönder";
            btnSend.Location = new Point(480, 437);
            btnSend.Size = new Size(100, 32);
            btnSend.Click += btnSend_Click;
            this.Controls.Add(btnSend);
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            if (userName == "")
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int port;
            if (!int.TryParse(txtPort.Text, out port))
            {
                MessageBox.Show("Geçerli bir port girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConnect.Enabled = false;
            lblStatus.Text = "Bağlanıyor...";

            try
            {
                await chat.ConnectAsync(txtIp.Text.Trim(), port, userName);
            }
            catch (Exception ex)
            {
                chat.Disconnect();
                UpdateStatus();
                MessageBox.Show("Sunucuya bağlanılamadı:\n" + ex.Message, "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UpdateStatus();
            AddMessage("--- Sunucuya bağlanıldı ---");
            txtMessage.Focus();

            await ListenAsync();
        }

        // Sunucudan gelen mesajları sürekli dinler
        private async Task ListenAsync()
        {
            try
            {
                while (chat.IsConnected)
                {
                    string message = await chat.ReceiveMessageAsync();
                    if (message == null)
                    {
                        break; // Sunucu bağlantıyı kapattı
                    }
                    AddMessage(message);
                }
            }
            catch (Exception)
            {
                // Bağlantı koptu veya biz kestik
            }

            // Bağlantıyı biz kesmediysek kullanıcıya bildir
            if (chat.IsConnected)
            {
                chat.Disconnect();
                MessageBox.Show("Sunucu ile bağlantı koptu.", "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            AddMessage("--- Bağlantı kesildi ---");
            UpdateStatus();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendMessage();
                e.SuppressKeyPress = true; // "Bip" sesini engeller
            }
        }

        private void SendMessage()
        {
            string text = txtMessage.Text.Trim();
            if (text == "")
            {
                return;
            }

            if (chat.IsConnected == false)
            {
                MessageBox.Show("Önce sunucuya bağlanın.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                chat.SendMessage(text);
                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            chat.Disconnect();
            UpdateStatus();
        }

        private void AddMessage(string text)
        {
            lstMessages.Items.Add(text);
            lstMessages.TopIndex = lstMessages.Items.Count - 1;
        }

        private void UpdateStatus()
        {
            bool connected = chat.IsConnected;

            if (connected)
            {
                lblStatus.Text = "● Bağlı: " + chat.UserName;
                lblStatus.BackColor = Color.LightGreen;
            }
            else
            {
                lblStatus.Text = "● Bağlı Değil";
                lblStatus.BackColor = Color.LightCoral;
            }

            btnConnect.Enabled = !connected;
            txtIp.Enabled = !connected;
            txtPort.Enabled = !connected;
            txtUserName.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            btnSend.Enabled = connected;
            txtMessage.Enabled = connected;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
             chat.Disconnect();
        }
    }
}