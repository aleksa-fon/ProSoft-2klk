using Common.Communication;
using Common.Domain;
using System.Net.Sockets;

namespace Server
{
    public class ClientHandler
    {
        private const int MAX_POKUSAJA = 10;

        private Socket socket;
        private Sender sender;
        private Receiver receiver;
        private Server server;

        private List<char> iskoriscena = new List<char>();
        private bool[] otkriveno = new bool[5];

        public int RedniBroj { get; set; }
        public int Pokusaji { get; private set; }
        public int Pogodjeni { get; private set; }
        public bool PogodioRec { get; private set; }
        public bool Zavrsio { get; private set; }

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
                        case Operation.Povezi:
                            string greska = server.Povezi(this);
                            Posalji(new Response
                            {
                                Operation = Operation.Povezi,
                                Uspeh = greska == null,
                                Greska = greska,
                                Rezultat = RedniBroj
                            });
                            break;

                        case Operation.Pogodi:
                            Pogodi(request);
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

        private void Pogodi(Request request)
        {
            char znak = char.ToUpper(Receiver.Convert<char>(request.Argument));

            if (RedniBroj == 0)
            {
                PosaljiGresku("Niste povezani na igru.");
                return;
            }
            if (Zavrsio)
            {
                PosaljiGresku("Vaša igra je završena.");
                return;
            }
            if (!char.IsLetter(znak))
            {
                PosaljiGresku("Morate uneti slovo.");
                return;
            }
            if (iskoriscena.Contains(znak))
            {
                PosaljiGresku($"Slovo {znak} je već korišćeno.");
                return;
            }

            iskoriscena.Add(znak);
            Pokusaji++;

            List<Slovo> pogodjena = new List<Slovo>();
            for (int i = 0; i < 5; i++)
            {
                if (server.Rec[i] == znak)
                {
                    pogodjena.Add(new Slovo { Znak = znak, Pozicija = i });
                    otkriveno[i] = true;
                }
            }

            Pogodjeni = otkriveno.Count(o => o);
            PogodioRec = Pogodjeni == 5;
            Zavrsio = PogodioRec || Pokusaji == MAX_POKUSAJA;

            Posalji(new Response
            {
                Operation = Operation.Pogodi,
                Uspeh = true,
                Rezultat = new RezultatPoteza
                {
                    Znak = znak,
                    Pogodjena = pogodjena,
                    PreostaloPokusaja = MAX_POKUSAJA - Pokusaji,
                    PogodioRec = PogodioRec,
                    Zavrsio = Zavrsio
                }
            });

            server.OsveziPrikaz(this);
            if (Zavrsio)
                server.ProveriKraj();
        }

        private void PosaljiGresku(string tekst)
        {
            Posalji(new Response { Operation = Operation.Pogodi, Uspeh = false, Greska = tekst });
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
