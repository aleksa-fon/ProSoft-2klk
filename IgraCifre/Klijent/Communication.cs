using Common.Communication;
using Common.Domain;
using System.Net.Sockets;

namespace Klijent
{
    public class Communication
    {
        public static Communication Instance { get; } = new Communication();

        private Socket socket;
        private Sender sender;
        private Receiver receiver;

        private Communication() { }

        public void Connect()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Connect("127.0.0.1", 9990);
            sender = new Sender(socket);
            receiver = new Receiver(socket);
        }

        public Response Proveri(Polje polje)
        {
            sender.Send(new Request { Operation = Operation.Proveri, Argument = polje });
            return receiver.Receive<Response>();
        }

        public void Zatvori() => socket?.Close();
    }
}