using Common.Domain;
using System.Net;
using System.Net.Sockets;

namespace Server
{
    internal class Server
    {
        private const int MAX_POKUSAJA = 5;

        private FrmServer forma;
        private Socket listener;
        private List<Polje> tajna;
        private bool igraAktivna = false;
        private int pokusaji;
        private int pronadjeno;
        private bool[,] otvoreno;

        public Server(FrmServer forma)
        {
            this.forma = forma;
        }

        public void Start()
        {
            listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Loopback, 9990));
            listener.Listen(10);
            new Thread(PrihvatajKlijenta) { IsBackground = true }.Start();
        }

        private void PrihvatajKlijenta()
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

        public void NovaIgra(List<Polje> tajna)
        {
            lock (this)
            {
                this.tajna = tajna;
                pokusaji = 0;
                pronadjeno = 0;
                otvoreno = new bool[3, 3];
                igraAktivna = true;
            }
        }

        public RezultatPoteza Proveri(Polje polje, out string greska)
        {
            RezultatPoteza r;

            lock (this)
            {
                if (!igraAktivna)
                {
                    greska = "Igra nije pokrenuta.";
                    return null;
                }
                if (otvoreno[polje.Red, polje.Kolona])
                {
                    greska = "To polje je već otvoreno.";
                    return null;
                }

                otvoreno[polje.Red, polje.Kolona] = true;
                pokusaji++;

                Polje pogodak = tajna.FirstOrDefault(t => t.Red == polje.Red && t.Kolona == polje.Kolona);
                if (pogodak != null)
                    pronadjeno++;

                r = new RezultatPoteza
                {
                    Cifra = pogodak != null ? pogodak.Cifra : -1,
                    PreostaloPokusaja = MAX_POKUSAJA - pokusaji
                };

                if (pronadjeno == 3)
                {
                    r.Kraj = true;
                    r.Pobeda = true;
                    r.Sifra = IzracunajSifru();
                }
                else if (pokusaji == MAX_POKUSAJA)
                {
                    r.Kraj = true;
                    r.Pobeda = false;
                    r.SkriveneCifre = tajna;
                }

                if (r.Kraj)
                    igraAktivna = false;
            }

            if (r.Kraj)
                forma.IgraZavrsena();

            greska = null;
            return r;
        }

        private int IzracunajSifru()
        {
            List<int> c = tajna.Select(t => t.Cifra).OrderBy(x => x).ToList();
            // c[0] = najmanja, c[1] = srednja, c[2] = najveća
            return c[1] * 100 + c[2] * 10 + c[0];
        }
    }
}