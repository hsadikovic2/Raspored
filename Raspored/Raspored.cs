using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raspored
{
    internal class Raspored
    {
        private List<TerminUcenja> termini;
        private List<Ispit> ispiti;
        private List<Predmet> predmeti;

        public void DodajPredmet(Predmet predmet)
        {
            if (!predmeti.Contains(predmet) && predmet != null)
            {
                predmeti.Add(predmet);
            }
        }
        
        public void DodajTermin(TerminUcenja termin)
        {
            Console.WriteLine(termin.PredmetNaziv);
        }

        public void DodajIspit(Ispit ispit)
        {
            if (!ispiti.Contains(ispit) && ispit != null)
            {
                ispiti.Add(ispit);
            }
        }

        public String PrikaziRaspored() { return ""; }
    }
}