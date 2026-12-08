using Common.Communication;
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
            socket.Connect("127.0.0.1", 9991);
            sender = new Sender(socket);
            receiver = new Receiver(socket);
        }

        // Jedini zahtev gde odmah čekamo odgovor (nit za slušanje još ne radi)
        public Response Povezi()
        {
            sender.Send(new Request { Operation = Operation.Povezi });
            return receiver.Receive<Response>();
        }

        // Odgovor na ovo čita nit za slušanje u FrmKlijent
        public void PosaljiSlovo(char znak)
        {
            sender.Send(new Request { Operation = Operation.Pogodi, Argument = znak });
        }

        // Poziva je samo nit za slušanje
        public Response Primi()
        {
            return receiver.Receive<Response>();
        }

        public void Zatvori() => socket?.Close();
    }
}
