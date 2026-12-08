namespace Common.Domain
{
    public class RezultatPoteza
    {
        public int Cifra { get; set; }                 
        public int PreostaloPokusaja { get; set; }
        public bool Kraj { get; set; }
        public bool Pobeda { get; set; }
        public int Sifra { get; set; }                 
        public List<Polje> SkriveneCifre { get; set; }
    }
}
