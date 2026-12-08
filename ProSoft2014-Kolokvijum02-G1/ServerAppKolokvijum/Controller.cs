using System;
using System.Collections.Generic;
using System.Text;

namespace ServerAppKolokvijum
{
    public class Controller
    {
        public static Controller Instance { get; } = new Controller();
        private List<int> brojevi = new List<int>();

        private Controller() { }

        public int BrojBrojeva
        {
            get
            {
                lock(brojevi)
                    return brojevi.Count;
            }
        }

        public string DodajBroj(int broj)
        {
            lock (brojevi)
            {
                if (brojevi.Count > 4)
                    return "Već ste uneli 4 broja.";
                if (brojevi.Count(b => b == broj) >= 2)
                    return $"Broj {broj} se već pojavljuje dva puta.";
                brojevi.Insert(0, broj);
                return null;
            }
        }
        
        public int? ObrisiPrvi(out bool sadaPrazna)
        {
            lock (brojevi)
            {
                if (brojevi.Count == 0)
                {
                    sadaPrazna = false;
                    return null;
                }

                int broj = brojevi[0];
                brojevi.RemoveAt(0);
                sadaPrazna = brojevi.Count == 0;
                return broj;
            }
        }
        public string Prikaz()
        {
            lock (brojevi)
            {
                return string.Join(" ", brojevi);
            }
        }
    }
}
