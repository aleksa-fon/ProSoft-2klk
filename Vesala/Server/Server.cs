using Common.Communication;
using System.Net;
using System.Net.Sockets;

namespace Server
{
    public class Server
    {
        private static readonly string[] RECI = { "PETAO", "LAMPA", "KORPA", "MOTOR", "TORBA" };

        private Socket listener;
        private FrmServer forma;
        private List<ClientHandler> igraci = new List<ClientHandler>();
        private bool krajPoslat = false;

        public string Rec { get; private set; }

        public Server(FrmServer forma)
        {
            this.forma = forma;
        }

        public void Start()
        {
            Rec = RECI[new Random().Next(RECI.Length)];

            listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Loopback, 9991));
            listener.Listen(10);
            new Thread(PrihvatajKlijente) { IsBackground = true }.Start();
        }

        private void PrihvatajKlijente()
        {
            try
            {
                while (true)
                {
                    ClientHandler h = new ClientHandler(listener.Accept(), this);
                    new Thread(h.Obradi) { IsBackground = true }.Start();
                }
            }
            catch { }
        }

        public void Stop() => listener.Close();

        // vraća null ako je povezivanje uspelo, inače tekst greške
        public string Povezi(ClientHandler h)
        {
            lock (igraci)
            {
                if (igraci.Count >= 2)
                    return "Već su povezana dva igrača.";

                igraci.Add(h);
                h.RedniBroj = igraci.Count;
            }

            forma.PrikaziStanje(h.RedniBroj, 0, 0);
            return null;
        }

        public void OsveziPrikaz(ClientHandler h)
        {
            forma.PrikaziStanje(h.RedniBroj, h.Pokusaji, h.Pogodjeni);
        }

        public void ProveriKraj()
        {
            List<ClientHandler> kopija;
            lock (igraci)
            {
                if (krajPoslat || igraci.Count < 2 || !igraci.All(i => i.Zavrsio))
                    return;

                krajPoslat = true;
                kopija = igraci.ToList();
            }

            string poruka = OdrediPobednika(kopija[0], kopija[1]);

            Response response = new Response { Operation = Operation.Kraj, Uspeh = true, Rezultat = poruka };
            foreach (ClientHandler i in kopija)
                i.Posalji(response);

            forma.PrikaziKraj(poruka);
        }

        private string OdrediPobednika(ClientHandler prvi, ClientHandler drugi)
        {
            if (!prvi.PogodioRec && !drugi.PogodioRec)
                return $"Niko nije pogodio reč {Rec}. Pobedio je kompjuter.";

            if (prvi.PogodioRec && !drugi.PogodioRec)
                return $"Pobedio je igrač {prvi.RedniBroj} ({prvi.Pokusaji} pokušaja).";

            if (!prvi.PogodioRec && drugi.PogodioRec)
                return $"Pobedio je igrač {drugi.RedniBroj} ({drugi.Pokusaji} pokušaja).";

            if (prvi.Pokusaji < drugi.Pokusaji)
                return $"Pobedio je igrač {prvi.RedniBroj} ({prvi.Pokusaji} pokušaja, protivnik {drugi.Pokusaji}).";

            if (drugi.Pokusaji < prvi.Pokusaji)
                return $"Pobedio je igrač {drugi.RedniBroj} ({drugi.Pokusaji} pokušaja, protivnik {prvi.Pokusaji}).";

            return $"Nerešeno: oba igrača su pogodila reč iz {prvi.Pokusaji} pokušaja.";
        }
    }
}
