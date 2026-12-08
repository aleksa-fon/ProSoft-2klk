using Common.Communication;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace KlijentAppSolution
{
    public class Communication
    {
        public static Communication Instance { get; set; } = new Communication();

        private Socket socket;
        private Sender sender;
        private Reciever reciever;
        
        private Communication() { }

        public void Connect()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Connect("127.0.0.1", 9992);
            sender = new Sender(socket);
            reciever = new Reciever(socket);
        }

        public void ObrisiBroj()
        {
            sender.Send(new Request { Operation = Operation.ObrisiBroj });
        }

        public Response Primi()
        {
            return reciever.Receive<Response>();
        }

        public void Zatvori() => socket?.Close();
    }
}
