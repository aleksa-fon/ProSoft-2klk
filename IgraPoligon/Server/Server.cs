using System.Net;
using System.Net.Sockets;

namespace Server
{
    public class Server
    {
        private Socket listener;
        private List<ClientHandler> prijavljeni = new List<ClientHandler>();

        public void Start()
        {
            listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Loopback, 9993));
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

        public void Stop()
        {
            listener.Close();

            List<ClientHandler> kopija;
            lock (prijavljeni)
            {
                kopija = prijavljeni.ToList();
                prijavljeni.Clear();
            }
            foreach (ClientHandler h in kopija)
                h.Zatvori();
        }

        // vraća null ako je prijava uspela, inače tekst greške
        public string Prijavi(ClientHandler h, string email)
        {
            lock (prijavljeni)
            {
                if (prijavljeni.Any(p => p.Email == email))
                    return "Korisnik sa tim emailom je već prijavljen.";

                h.Email = email;
                prijavljeni.Add(h);
                return null;
            }
        }

        public void Ukloni(ClientHandler h)
        {
            bool uklonjen;
            lock (prijavljeni)
            {
                uklonjen = prijavljeni.Remove(h);
            }

            if (uklonjen)
                Console.WriteLine($"Odjavljen: {h.Email}");
        }
    }
}