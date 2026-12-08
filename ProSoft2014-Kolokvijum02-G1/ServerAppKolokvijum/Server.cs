using Common.Communication;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ServerAppKolokvijum
{
    public class Server
    {
        private Socket listener;
        private FrmServer forma;

        private List<ClientHandler> klijenti = new List<ClientHandler>();

        public Server(FrmServer forma)
        {
            this.forma = forma;
        }

        public void Start()
        {
            listener = new Socket(AddressFamily.InterNetwork,SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Loopback, 9992));
            listener.Listen(10);
            new Thread(PrihvatajKlijenta) { IsBackground = true}.Start();
        }

        private void PrihvatajKlijenta()
        {
            try
            {
                while (true)
                {
                    ClientHandler h = new ClientHandler(listener.Accept(), this);
                    lock (klijenti)
                    {
                        klijenti.Add(h);
                    }
                    new Thread(h.Obradi) { IsBackground = true }.Start();
                }
            }
            catch { }
            
        }

        public void Stop()
        {
            listener.Close();
            List<ClientHandler> kopija;
            lock (klijenti)
            {
                kopija = klijenti.ToList();
                klijenti.Clear();
            }
            foreach(ClientHandler h in kopija)
            {
                h.Zatvori();
            }
        }

        public void Ukloni(ClientHandler h)        
        {
            lock (klijenti)
            {
                klijenti.Remove(h);
            }
        }

        internal void OsveziPrikaz()
        {
            forma.OsveziListu(Controller.Instance.Prikaz());
        }

        internal void SviIzbrisani()
        {
            forma.PrikaziSviIzbrisani();
            PosaljiSvima(new Response { Operation = Operation.SviIzbrisani, Uspeh = true });
        }

        private void PosaljiSvima(Response response)
        {
            List<ClientHandler> kopija;
            lock (klijenti)
            {
                kopija = klijenti.ToList();
            }

            foreach (ClientHandler h in kopija)
                h.Posalji(response);
        }
    }
}
