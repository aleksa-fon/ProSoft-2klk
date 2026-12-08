using Common.Communication;
using Common.Domain;
using System.Net.Sockets;

namespace Server
{
    internal class ClientHandler
    {
        private Socket socket;
        private Sender sender;
        private Receiver receiver;
        private Server server;

        public ClientHandler(Socket socket, Server server)
        {
            this.socket = socket;
            this.server = server;
            sender = new Sender(socket);
            receiver = new Receiver(socket);
        }

        public void Obradi()
        {
            try
            {
                while (true)
                {
                    Request request = receiver.Receive<Request>();

                    switch (request.Operation)
                    {
                        case Operation.Proveri:
                            Polje polje = Receiver.Convert<Polje>(request.Argument);
                            RezultatPoteza rezultat = server.Proveri(polje, out string greska);

                            Posalji(new Response
                            {
                                Operation = Operation.Proveri,
                                Uspeh = greska == null,
                                Greska = greska,
                                Rezultat = rezultat
                            });
                            break;
                    }
                }
            }
            catch { }
            finally
            {
                socket.Close();
            }
        }

        public void Posalji(Response response)
        {
            lock (sender)
            {
                try { sender.Send(response); }
                catch { }
            }
        }
    }
}