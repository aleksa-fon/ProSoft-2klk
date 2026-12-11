namespace Common.Domain
{

    namespace Common.Domain
    {
        public class RezultatPoteza
        {
            public bool Pogodak { get; set; }
            public int PreostaloPokusaja { get; set; }
            public bool Kraj { get; set; }
            public bool Pobeda { get; set; }
            public string Poruka { get; set; }          // samo na kraju igre
            public List<Polje> Zvezde { get; set; }     // samo na kraju igre
        }
    }
}
