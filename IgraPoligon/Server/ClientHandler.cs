using Common.Communication;
using Common.Domain;
using Common.Domain.Common.Domain;
using System.Net.Sockets;

namespace Server
{
    public class ClientHandler
    {
        private Socket socket;
        private Sender sender;
        private Receiver receiver;
        private Server server;

        private List<Polje> zvezde;
        private bool[,] otvoreno;
        private int pokusaji;
        private int pronadjeno;

        public string Email { get; set; }
        public int Velicina { get; private set; }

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
                    Request request = receiver.Recieve<Request>();

                    switch (request.Operation)
                    {
                        case Operation.Login:
                            Login(request);
                            break;

                        case Operation.Pogodi:
                            bool kraj = Pogodi(request);
                            if (kraj)
                                return;     // finally isključuje klijenta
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

        private void Login(Request request)
        {
            PodaciZaPrijavu podaci = Receiver.Convert<PodaciZaPrijavu>(request.Argument);

            if (podaci.Velicina < 3 || podaci.Velicina > 5)
            {
                Posalji(new Response { Operation = Operation.Login, Uspeh = false, Greska = "Nepostojeća kategorija poligona." });
                return;
            }

            string greska = server.Prijavi(this, podaci.Email);
            if (greska != null)
            {
                Posalji(new Response { Operation = Operation.Login, Uspeh = false, Greska = greska });
                return;
            }

            Velicina = podaci.Velicina;
            Console.WriteLine($"Prijavljen: {Email} (poligon {Velicina}x{Velicina})");
            PostaviZvezde();

            Posalji(new Response { Operation = Operation.Login, Uspeh = true, Rezultat = MaxPokusaja(Velicina) });
        }

        private void PostaviZvezde()
        {
            zvezde = new List<Polje>();
            while (zvezde.Count < 3)
            {
                int r = Random.Shared.Next(Velicina);
                int k = Random.Shared.Next(Velicina);

                if (!zvezde.Any(z => z.Red == r && z.Kolona == k))
                    zvezde.Add(new Polje { Red = r, Kolona = k });
            }

            otvoreno = new bool[Velicina, Velicina];
            pokusaji = 0;
            pronadjeno = 0;

            Console.WriteLine($"Zvezdice za {Email}: " + string.Join("; ", zvezde.Select(z => $"{z.Red},{z.Kolona}")));
        }

        // vraća true ako je igra završena
        private bool Pogodi(Request request)
        {
            Polje polje = Receiver.Convert<Polje>(request.Argument);

            if (Email == null)
            {
                PosaljiGresku("Niste prijavljeni.");
                return false;
            }
            if (polje.Red < 0 || polje.Red >= Velicina || polje.Kolona < 0 || polje.Kolona >= Velicina)
            {
                PosaljiGresku("To polje ne postoji.");
                return false;
            }
            if (otvoreno[polje.Red, polje.Kolona])
            {
                PosaljiGresku("To polje je već otvoreno.");
                return false;
            }

            otvoreno[polje.Red, polje.Kolona] = true;
            pokusaji++;

            bool pogodak = zvezde.Any(z => z.Red == polje.Red && z.Kolona == polje.Kolona);
            if (pogodak)
                pronadjeno++;

            int max = MaxPokusaja(Velicina);
            RezultatPoteza r = new RezultatPoteza
            {
                Pogodak = pogodak,
                PreostaloPokusaja = max - pokusaji
            };

            if (pronadjeno == 3)
            {
                r.Kraj = true;
                r.Pobeda = true;
                r.Poruka = $"Čestitamo! Pronašli ste sve zvezdice iz {pokusaji} pokušaja.";
            }
            else if (pokusaji == max)
            {
                r.Kraj = true;
                r.Pobeda = false;
                r.Poruka = $"Niste pronašli sve zvezdice (pronađeno {pronadjeno} od 3).";
            }

            if (r.Kraj)
            {
                r.Zvezde = zvezde;
                Console.WriteLine($"Kraj igre za {Email}: {(r.Pobeda ? "POBEDA" : "PORAZ")}");
            }

            Posalji(new Response { Operation = Operation.Pogodi, Uspeh = true, Rezultat = r });
            return r.Kraj;
        }

        private void PosaljiGresku(string tekst)
        {
            Posalji(new Response { Operation = Operation.Pogodi, Uspeh = false, Greska = tekst });
        }

        public static int MaxPokusaja(int velicina)
        {
            return velicina switch
            {
                3 => 5,
                4 => 9,
                5 => 13,
                _ => 0
            };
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