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
            if (socket != null)
                return;

            Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            s.Connect("127.0.0.1", 9993);

            socket = s;
            sender = new Sender(socket);
            receiver = new Receiver(socket);
        }

        public Response Login(PodaciZaPrijavu podaci)
        {
            sender.Send(new Request { Operation = Operation.Login, Argument = podaci });
            return receiver.Recieve<Response>();
        }

        public Response Pogodi(Polje polje)
        {
            sender.Send(new Request { Operation = Operation.Pogodi, Argument = polje });
            return receiver.Recieve<Response>();
        }

        public void Zatvori()
        {
            socket?.Close();
            socket = null;
        }
    }
}