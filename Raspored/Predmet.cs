using Raspored.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raspored
{
    public class Predmet : IPredmet
    {
        private String naziv;
        private int ects;
        private String kod;
        private int brojPredavanja;
        private int brojLabova;
        private List<ITerminUcenja> termini;
        private List<IIspit> ispiti;

        #region Getteri
        public string Naziv { get => naziv; }
        public int Ects { get => ects; }
        public string Kod { get => kod; }
        public int BrojPredavanja { get => brojPredavanja; }
        public int BrojLabova { get => brojLabova; }
        public List<ITerminUcenja> Termini { get => termini; }
        public List<IIspit> Ispiti { get => ispiti; }
        #endregion

        #region Konstruktor
        public Predmet(string naziv, int ects, string kod, int brojPredavanja, int brojLabova)
        {
            // Provjeri da naziv nije prazan string
            if (string.IsNullOrWhiteSpace(naziv))
            {
                throw new ArgumentException("Naziv predmeta ne može biti prazan string.");
            }
            // Provjeri da kod nije prazan string
            if (string.IsNullOrWhiteSpace(kod))
            {
                throw new ArgumentException("Kod predmeta ne može biti prazan string.");
            }
            // Provjeri da ects, brojPredavanja i brojLabova nisu negativni brojevi
            if (ects < 0 || brojPredavanja < 0 || brojLabova < 0)
            {
                throw new ArgumentException("ECTS, broj predavanja i broj labova ne mogu biti negativni brojevi.");
            }
            this.naziv = naziv;
            this.ects = ects;
            this.kod = kod;
            this.brojPredavanja = brojPredavanja;
            this.brojLabova = brojLabova;
            termini = new List<ITerminUcenja>();
            ispiti = new List<IIspit>();
        }
        #endregion

        public String Prikazi()
        {
            String osnovniInfo = $"Predmet: {naziv}, ECTS: {ects}, Kod: {kod}, Broj predavanja: {brojPredavanja}, Broj labova: {brojLabova}\n";
            
            String terminiInfo = "Termini učenja:\n";
            foreach (var termin in termini)
            {
                terminiInfo += $"  - {termin.Prikazi()}\n";
            }
            
            String ispitiInfo = "Ispiti:\n";
            foreach (var ispit in ispiti)
            {
                ispitiInfo += $"  - {ispit.Prikazi()}\n";
            }
            return osnovniInfo + terminiInfo + ispitiInfo;
        }


        public Tuple<float, float, float> PreporuciBrojTermina(String tezinaPredmeta) 
        {
            // tezinaPredmeta može biti lagan, srednji ili tezak/težak
            // Lokalni atribut faktorTezine odrediti na osnovu tezinaPredmeta
            int faktorTezine = 0;
            if (tezinaPredmeta.ToLower() == "lagan")
            {
                faktorTezine = 0;
            } 
            else if (tezinaPredmeta.ToLower() == "srednji")
            {
                faktorTezine = 2;
            } 
            else if (tezinaPredmeta.ToLower() == "tezak" || tezinaPredmeta.ToLower() == "težak")
            {
                faktorTezine = 5;
            } 
            else
            {
                throw new ArgumentException("Nepoznata tezinaPredmeta. Koristite 'lagan', 'srednji' ili 'tezak/težak'.");
            }

            // Na osnovu faktora težine i broja ects izračunati preporučeni broj termina učenja u sedmici, mjesecu i semestru
            float satiSamostalnogRadaSemestralno = ects * (25 + faktorTezine) - brojPredavanja - brojLabova;
            float satiSamostalnogRadaMjesecno = satiSamostalnogRadaSemestralno / 4;
            float satiSamostalnogRadaSedmicno = satiSamostalnogRadaSemestralno / 15;
            return Tuple.Create(satiSamostalnogRadaSedmicno, satiSamostalnogRadaMjesecno, satiSamostalnogRadaSemestralno);
        }


        public void Sortiraj()
        {
            // Sortiraj termine po polju datum i pocetak koristeći insertion sort
            for (int i = 1; i < termini.Count; i++)
            {
                // Ukoliko se pronađe termin čiji naziv predmeta ne odgovara trenutnom predmetu, prijavi grešku i ispiši u konzolu
                if (termini[i].PredmetNaziv != this.naziv)
                {
                    Console.WriteLine($"Greška: Termin učenja '{termini[i].Prikazi()}' ne pripada predmetu '{this.naziv}'.");
                }
                var key = termini[i];
                int j = i - 1;

                while (j >= 0 && (termini[j].Datum > key.Datum ||
                                                    (termini[j].Datum == key.Datum && termini[j].Pocetak > key.Pocetak)))
                {
                    termini[j + 1] = termini[j];
                    j--;
                }
                termini[j + 1] = key;
            }

            // Sortiraj ispite po polju datum i pocetak koristeći bubble sort
            for (int i = 0; i < ispiti.Count - 1; i++)
            {
                // Ukoliko se pronađe ispit čiji naziv predmeta ne odgovara trenutnom predmetu, prijavi grešku i ispiši u konzolu
                if (ispiti[i].PredmetNaziv != this.naziv)
                {
                    Console.WriteLine($"Greška: Ispit '{ispiti[i].Prikazi()}' ne pripada predmetu '{this.naziv}'.");
                }
                for (int j = 0; j < ispiti.Count - i - 1; j++)
                {
                    if (ispiti[j].Datum > ispiti[j + 1].Datum ||
                                               (ispiti[j].Datum == ispiti[j + 1].Datum && ispiti[j].Pocetak > ispiti[j + 1].Pocetak))
                    {
                        // Zamijeni
                        var temp = ispiti[j];
                        ispiti[j] = ispiti[j + 1];
                        ispiti[j + 1] = temp;
                    }
                }
            }
        }


        public void DodajTermin(ITerminUcenja termin)
        {
            if (termin != null && termin.PredmetNaziv == this.naziv)
            {
                termini.Add(termin);
            }
            else
            {
                Console.WriteLine($"Greška: Termin učenja ne pripada predmetu '{this.naziv}' ili je null.");
            }
        }

        public void DodajIspit(IIspit ispit)
        {
            if (ispit != null && ispit.PredmetNaziv == this.naziv)
            {
                ispiti.Add(ispit);
            }
            else
            {
                Console.WriteLine($"Greška: Ispit ne pripada predmetu '{this.naziv}' ili je null.");
            }
        }


        public void IzbrisiTermin(int terminId)
        {
            var termin = termini.FirstOrDefault(t => t.Id == terminId);
            if (termin != null)
            {
                termini.Remove(termin);
                Console.WriteLine($"Termin učenja sa ID {terminId} je izbrisan iz predmeta '{this.naziv}'.");
            }
            else
            {
                Console.WriteLine($"Greška: Termin učenja sa ID {terminId} nije pronađen u predmetu '{this.naziv}'.");
            }
        }

        public void IzbrisiIspit(int ispitId)
        {
            var ispit = ispiti.FirstOrDefault(i => i.Id == ispitId);
            if (ispit != null)
            {
                ispiti.Remove(ispit);
                Console.WriteLine($"Ispit sa ID {ispitId} je izbrisan iz predmeta '{this.naziv}'.");
            }
            else
            {
                Console.WriteLine($"Greška: Ispit sa ID {ispitId} nije pronađen u predmetu '{this.naziv}'.");
            }
        }

        //Implementacija PostotakKompletiranostiTerminaUcenjaiIspita TDD

        public double IzracunajPostotakKompletiranosti(DateOnly today, List<ITerminUcenja> terminiUcenja, List<IIspit> ispiti)
        {
            if (terminiUcenja == null || ispiti == null)
                throw new ArgumentNullException("Termini učenja i ispiti ne smiju biti null.");

            int ukupnoTermina = terminiUcenja.Count;
            int ukupnoIspita = ispiti.Count;

            if (ukupnoTermina == 0 && ukupnoIspita == 0)
                return 0; // No data to calculate completion percentage

            int completedTermini = 0;
            int completedIspiti = 0;

            foreach (var termin in terminiUcenja)
            {
                if (today > termin.Datum)
                    completedTermini++;
            }

            foreach (var ispit in ispiti)
            {
                if (today > ispit.Datum)
                    completedIspiti++;
            }

            double totalItems = ukupnoTermina + ukupnoIspita;
            double completedItems = completedTermini + completedIspiti;

            return (completedItems / totalItems) * 100;
        }
    }
}
