using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Client
{
    public partial class Form1 : Form
    {
        private Socket socket;
        public Form1()
        {
            InitializeComponent();
        }

        public void btnCon_Click(object sender, EventArgs e)
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            socket.Connect(IPAddress.Loopback, 1984);

            if (socket.Connected)
            {
                lblConnect.Text = "Connected";
            }
        }

        public void btnSee_Click(object sender, EventArgs e)
        {
            byte[] data = System.Text.Encoding.UTF8.GetBytes(txtWrite.Text);

            socket.Send(data);

            try
            {
                if (socket.Connected)
                {
                    byte[] buffer = new byte[1024];
                    while (true)
                    {
                        int recievedBytes = socket.Receive(buffer);

                        if (recievedBytes == 0) break;

                        string anwer = Encoding.UTF8.GetString(buffer, 0, recievedBytes);
                        txtRead.Text = anwer;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                socket.Close();
            }
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            byte[] path = System.Text.Encoding.UTF8.GetBytes(txtWrite.Text + "@");
            byte[] content = System.Text.Encoding.UTF8.GetBytes(txtRead.Text);

            socket.Send(path);
            socket.Send(content);

            try
            {
                if (socket.Connected)
                {
                    byte[] buffer = new byte[1024];
                    while (true)
                    {
                        int recievedBytes = socket.Receive(buffer);

                        if (recievedBytes == 0) break;

                        string anwer = Encoding.UTF8.GetString(buffer, 0, recievedBytes);
                        txtRead.Text = anwer;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                socket.Close();
            }
        }
    }
}
