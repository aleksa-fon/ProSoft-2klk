namespace Common.Domain
{
    public class RezultatPoteza
    {
        public char Znak { get; set; }
        public List<Slovo> Pogodjena { get; set; }   // gde se slovo nalazi u reči (prazna lista ako ga nema)
        public int PreostaloPokusaja { get; set; }
        public bool PogodioRec { get; set; }         // sva slova otkrivena
        public bool Zavrsio { get; set; }            // pogodio reč ili potrošio pokušaje
    }
}
