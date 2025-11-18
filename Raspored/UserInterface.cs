using System;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics.CodeAnalysis;

namespace Raspored
{
    [ExcludeFromCodeCoverage]
    internal class UserInterface
    {
        private Raspored raspored;

        public UserInterface(Raspored raspored)
        {
            this.raspored = raspored;
        }

        public void Pokreni()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("======================================");
                Console.WriteLine("          PLANER UČENJA MENI          ");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Dodaj predmet");
                Console.WriteLine("2. Dodaj termin učenja");
                Console.WriteLine("3. Dodaj ispit");
                Console.WriteLine("4. Prikaži raspored (dan)");
                Console.WriteLine("5. Prikaži raspored (sedmica)");
                Console.WriteLine("6. Prikaži raspored (mjesec)");
                Console.WriteLine("7. Prikaži sve predmete");
                Console.WriteLine("8. Prikaži sve ispite");
                Console.WriteLine("0. Izlaz");
                Console.WriteLine("======================================");
                Console.Write("Odabir: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        DodajPredmet();
                        break;
                    case "2":
                        DodajTermin();
                        break;
                    case "3":
                        DodajIspit();
                        break;
                    case "4":
                        PrikaziRaspored('d');
                        break;
                    case "5":
                        PrikaziRaspored('w');
                        break;
                    case "6":
                        PrikaziRaspored('m');
                        break;
                    case "7":
                        PrikaziSvePredmete();
                        break;
                    case "8":
                        PrikaziSveIspite();
                        break;
                    case "0":
                        Console.WriteLine("\nZatvaranje aplikacije...");
                        Thread.Sleep(1200);
                        return;
                    default:
                        Console.WriteLine("\n[X] Nepoznata opcija! Pokušajte ponovo.");
                        Thread.Sleep(2000);
                        break;
                }
            }
        }


        // ───────────────────────────────────────────────
        private void DodajPredmet()
        {
            Console.Clear();
            Console.WriteLine("=== Dodavanje predmeta ===");

            Console.Write("Naziv predmeta: ");
            string naziv = Console.ReadLine() ?? "";

            // Provjera postojanja predmeta sa istim imenom
            for (int i=0; i<raspored.Predmeti.Count; i++) 
            {
                var p = raspored.Predmeti[i];
                if (p.Naziv.Equals(naziv, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"[X] Predmet s nazivom '{naziv}' već postoji!");
                    Thread.Sleep(2000);
                    return;
                }
            }

            Console.Write("ECTS bodovi (broj): ");
            if (!int.TryParse(Console.ReadLine(), out int ects))
            {
                Console.WriteLine("[X] Neispravan unos ECTS bodova!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Šifra predmeta (npr. MAT101): ");
            string kod = Console.ReadLine() ?? "";

            // Provjera postojanja predmeta sa istim kodom
            for (int i = 0; i < raspored.Predmeti.Count; i++)
            {
                var p = raspored.Predmeti[i];
                if (p.Kod.Equals(kod, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"[X] Predmet s kodom '{kod}' već postoji!");
                    Thread.Sleep(2000);
                    return;
                }
            }

            Console.Write("Broj predavanja (broj): ");
            if (!int.TryParse(Console.ReadLine(), out int brojPredavanja))
            {
                Console.WriteLine("[X] Neispravan unos broja predavanja!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Broj labova/tutova (broj): ");
            if (!int.TryParse(Console.ReadLine(), out int brojLabova))
            {
                Console.WriteLine("[X] Neispravan unos broja labova!");
                Thread.Sleep(2000);
                return;
            }
            try
            {
                Predmet predmet = new Predmet(naziv, ects, kod, brojPredavanja, brojLabova);
                raspored.DodajPredmet(predmet);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n[OK] Predmet '{naziv}' uspješno dodan!");
                Console.ResetColor();

            } catch (Exception ex) 
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[X] Došlo je do greške prilikom dodavanja predmeta:");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("\nVraćanje na glavni meni...");
            Thread.Sleep(3000);
            Console.Clear();
        }

        // ───────────────────────────────────────────────
        private void DodajTermin()
        {
            Console.Clear();
            Console.WriteLine("=== Dodavanje termina učenja ===");

            Console.Write("Naziv ili kod predmeta: ");
            string predmet = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(predmet))
            {
                Console.WriteLine("[X] Naziv predmeta ne može biti prazan.");
                Thread.Sleep(2000);
                return;
            }
            bool pronadjen_predmet = false;
            for (int i = 0; i < raspored.Predmeti.Count; i++) {
                var p = raspored.Predmeti[i];
                if (p.Naziv == predmet || p.Kod == predmet)
                    pronadjen_predmet = true;
            }
            if (!pronadjen_predmet) {
                Console.WriteLine($"[X] Ne postoji (nije dodan) predmet sa nazivom ili kodom {predmet}.");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Datum (YYYY-MM-DD): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly datum))
            {
                Console.WriteLine("[X] Neispravan format datuma!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Vrijeme početka (HH:MM): ");
            if (!TimeOnly.TryParse(Console.ReadLine(), out TimeOnly pocetak))
            {
                Console.WriteLine("[X] Neispravan format vremena!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Trajanje u minutama: ");
            if (!int.TryParse(Console.ReadLine(), out int trajanje))
            {
                Console.WriteLine("[X] Neispravan unos trajanja!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Tema ucenja: ");
            string tema = Console.ReadLine() ?? "";

            try
            {
                TerminUcenja noviTermin = new TerminUcenja(
                    predmetNaziv: predmet,
                    datum: datum,
                    pocetak: pocetak,
                    trajanjeMin: trajanje,
                    tema: tema,
                    metodaRaspodjele: "Rucno",
                    blokovi: new List<(int, string)>()
                );

                // Provjera za preklapajuće termine
                for (int i=0; i<raspored.Termini.Count; i++) 
                {
                    var t = raspored.Termini[i];
                    if (t.ProvjeriPreklapanje(noviTermin))
                    {
                        Console.WriteLine("[X] Termin se preklapa s već postojećim terminom!");
                        Thread.Sleep(3000);
                        return;
                    }
                }

                raspored.DodajTermin(noviTermin);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[OK] Termin uspješno dodan!");
                Console.ResetColor();
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[X] Došlo je do greške prilikom dodavanja termina ucenja:");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("\nVraćanje na glavni meni...");
            Thread.Sleep(3000);
            Console.Clear();
        }

        // ───────────────────────────────────────────────
        private void DodajIspit()
        {
            Console.Clear();
            Console.WriteLine("=== Dodavanje ispita ===");

            Console.Write("Predmet: ");
            string predmet = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(predmet))
            {
                Console.WriteLine("[X] Naziv predmeta ne može biti prazan.");
                Thread.Sleep(2000);
                return;
            }
            bool pronadjen_predmet = false;
            for (int i = 0; i < raspored.Predmeti.Count; i++)
            {
                var p = raspored.Predmeti[i];
                if (p.Naziv == predmet || p.Kod == predmet)
                    pronadjen_predmet = true;
            }
            if (!pronadjen_predmet)
            {
                Console.WriteLine($"[X] Ne postoji (nije dodan) predmet sa nazivom ili kodom {predmet}.");
                Thread.Sleep(2000);
                return;
            }
            Console.Write("Datum (YYYY-MM-DD): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly datum))
            {
                Console.WriteLine("[X] Neispravan format datuma!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Vrijeme početka (HH:MM): ");
            if (!TimeOnly.TryParse(Console.ReadLine(), out TimeOnly pocetak))
            {
                Console.WriteLine("[X] Neispravan format vremena!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Trajanje u minutama: ");
            if (!int.TryParse(Console.ReadLine(), out int trajanje))
            {
                Console.WriteLine("[X] Neispravan unos trajanja!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Bodovi ispita: ");
            if (!int.TryParse(Console.ReadLine(), out int bodovi))
            {
                Console.WriteLine("[X] Neispravan unos bodova!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Tehnika provjere (npr. pismeno, usmeno): ");
            string tehnika = Console.ReadLine() ?? "";

            try
            {
                Ispit noviIspit = new Ispit(predmet, datum, pocetak, trajanje, bodovi, tehnika);

                // ima li preklapanja sa postojećim ispitima
                for (int j=0; j<raspored.Ispiti.Count; j++)
                {
                    var i = raspored.Ispiti[j];
                    if (i.ProvjeriPreklapanje(noviIspit))
                    {
                        Console.WriteLine($"[X] Ispit se preklapa s već postojećim ispitom iz {i.PredmetNaziv} dana {i.Datum}!");
                        Thread.Sleep(3000);
                        return;
                    }
                }

                raspored.DodajIspit(noviIspit);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n[OK] Ispit uspješno dodan!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n[X] Došlo je do greške prilikom dodavanja ispita:");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine("\nVraćanje na glavni meni...");
            Thread.Sleep(3000);
            Console.Clear();
        }


        // ───────────────────────────────────────────────
        private void PrikaziRaspored(char mode)
        {
            Console.Clear();
            Console.WriteLine(raspored.PrikaziRaspored(mode));
            Console.WriteLine("\nPritisnite bilo koju tipku za povratak na meni...");
            Console.ReadKey();
        }

        // ───────────────────────────────────────────────
        private void PrikaziSvePredmete()
        {
            Console.Clear();
            Console.WriteLine("=== Lista predmeta ===");

            var predmeti = raspored.Predmeti;
            if (predmeti == null || predmeti.Count == 0)
            {
                Console.WriteLine("Nema dodatih predmeta.");
            }
            else
            {
                for (int i = 0; i < predmeti.Count; i++)
                {
                    var p = predmeti[i];
                    Console.WriteLine($"° {p.Naziv} ({p.Kod})  |  ECTS: {p.Ects}  ");
                }
            }

            Console.WriteLine("\nPritisnite bilo koju tipku za povratak na meni...");
            Console.ReadKey();
        }

        // ───────────────────────────────────────────────
        private void PrikaziSveIspite()
        {
            Console.Clear();
            Console.WriteLine("=== Lista ispita ===");

            var ispiti = raspored.Ispiti;
            if (ispiti == null || ispiti.Count == 0)
            {
                Console.WriteLine("Nema zakazanih ispita.");
            }
            else
            {
                for (int j=0; j< ispiti.Count; j++)
                {
                    var i = ispiti[j];
                    Console.WriteLine($"° Ispit iz {i.PredmetNaziv} dana {i.Datum} u {i.Pocetak} sati.");
                }
            }

            Console.WriteLine("\nPritisnite bilo koju tipku za povratak na meni...");
            Console.ReadKey();
        }
    }
}