using Common.Communication;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ServerAppKolokvijum
{
    public class ClientHandler
    {
        private Socket socket;
        private Server server;

        private Sender sender;
        private Reciever reciever;

        public ClientHandler(Socket socket, Server server)
        {
            this.socket = socket;
            this.server = server;
            sender = new Sender(socket);
            reciever = new Reciever(socket);
        }

        public void Obradi()
        {
            try
            {
                while (true)
                {
                    Request request = reciever.Receive<Request>();

                    switch (request.Operation)
                    {
                        case Operation.ObrisiBroj:
                            int? broj = Controller.Instance.ObrisiPrvi(out bool sadaPrazna);

                            if (broj == null)
                                Posalji(new Response { Operation = Operation.ObrisiBroj, Uspeh = false, Greska = "Nema više brojeva za brisanje." });
                            else
                                Posalji(new Response { Operation = Operation.ObrisiBroj, Uspeh = true, Rezultat = broj.Value });

                            server.OsveziPrikaz();
                            if (sadaPrazna)
                                server.SviIzbrisani();
                            break;
                    }
                }
            }
            catch { }
            finally
            {
                server.Ukloni(this);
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

        public void Zatvori()
        {
            try { socket.Close(); }
            catch { }
        }
    }
}
