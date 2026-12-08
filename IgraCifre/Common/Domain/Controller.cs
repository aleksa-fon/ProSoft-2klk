using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Domain
{
    public class Controller
    {
        public static Controller Instance { get; } = new Controller();

        private List<Administrator> administratori = new List<Administrator>
        {
            new Administrator { Email = "dule@fon.bg.ac.yu", Lozinka = "dule", Ime = "Dušan S.", Prezime = "Savić" },
            new Administrator { Email = "tatjana@fon.bg.ac.yu", Lozinka = "tanja", Ime = "Tatjana D.", Prezime = "Stojanović" }
            new Administrator { Email = "sinisa@fon.bg.ac.yu", Lozinka = "sinisa", Ime = "Siniša S.", Prezime = "Vlajić" }
        };

        private Controller() { }

        public Administrator PrijaviAdmina(string email, string lozinka)
        {
            return administratori.FirstOrDefault(a => a.Email == email && a.Lozinka == lozinka);
        }
    }
}
