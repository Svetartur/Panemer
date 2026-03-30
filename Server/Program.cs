using System.Net;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Text;

namespace Server
{
    internal class Program
    {
        private const int port = 1984;
        static void Main(string[] args)
        {
            Console.WriteLine($"Starting server on {port}...");

            //1.Create
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            //2.Bind
            socket.Bind(new IPEndPoint(IPAddress.Any, port));

            //3.Listen
            socket.Listen(1);

            //4.Accept
            Socket clientSocket = socket.Accept();

            if (clientSocket != null)
            {
                //коннект
                Console.WriteLine($"Client connected! {clientSocket.LocalEndPoint.ToString()}");
                string message = "hello from server!";

                byte[] buffer = new byte[1024];

                int BytesCount = clientSocket.Receive(buffer);
                string Message = Encoding.UTF8.GetString(buffer, 0, BytesCount);

                char sobaka = '@';

                if (message.Contains(sobaka))
                {
                    string[] parts = message.Split(sobaka);

                    File.WriteAllText(parts[0], parts[1]);

                    clientSocket.Send(Encoding.UTF8.GetBytes("File changed successfully"));
                }
                else
                {
                    ref string path = ref message;
                    if (File.Exists(path))
                    {
                        string readText = File.ReadAllText(path);
                        clientSocket.Send(Encoding.UTF8.GetBytes(readText));
                    }
                    else
                    {
                        clientSocket.Send(Encoding.UTF8.GetBytes("File not found"));
                    }
                }



                //6.Close connection
                clientSocket.Close();
            }
            else
            {
                Console.WriteLine("Failed to accept client connection.");
            }
            socket.Close();
        }
    }
}
